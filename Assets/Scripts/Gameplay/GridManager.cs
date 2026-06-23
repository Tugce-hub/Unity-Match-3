using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MatchThree.Core;

namespace MatchThree.Gameplay
{
    public class GridManager : MonoBehaviour
    {
        [Header("Board Boyutları")]
        [SerializeField] private int rows = 8;
        [SerializeField] private int columns = 8;
        [SerializeField] private float cellSize = 1f;

        [Header("Prefab & Görseller")]
        [SerializeField] private Tile tilePrefab;
        [SerializeField] private Sprite[] tileSprites; // TileType enum sırasıyla aynı sırada olmalı

        [Header("Ayarlar")]
        [SerializeField] private float swapDuration = 0.15f;
        [SerializeField] private float fillDuration = 0.2f;

        private Tile[,] _tiles;
        private bool _isBusy;
        private Tile _selectedTile;

        public bool IsBusy => _isBusy;

        private void Start()
        {
            BuildInitialBoard();
        }


        private void BuildInitialBoard()
        {
            _tiles = new Tile[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    TileType type = GetRandomTypeWithoutMatch(r, c);
                    SpawnTile(r, c, type, animateFromAbove: false);
                }
            }
        }

        private TileType GetRandomTypeWithoutMatch(int row, int col)
        {
            // Board'u doldururken baştan eşleşme oluşmasını engelliyoruz,
            // yoksa oyun ilk karede kendiliğinden patlamış oluyor.
            TileType type;
            int guard = 0;

            do
            {
                type = (TileType)Random.Range(0, tileSprites.Length);
                guard++;
            }
            while (CreatesImmediateMatch(row, col, type) && guard < 20);

            return type;
        }

        private bool CreatesImmediateMatch(int row, int col, TileType type)
        {
            if (col >= 2 &&
                _tiles[row, col - 1] != null && _tiles[row, col - 1].Type == type &&
                _tiles[row, col - 2] != null && _tiles[row, col - 2].Type == type)
                return true;

            if (row >= 2 &&
                _tiles[row - 1, col] != null && _tiles[row - 1, col].Type == type &&
                _tiles[row - 2, col] != null && _tiles[row - 2, col].Type == type)
                return true;

            return false;
        }

        private Tile SpawnTile(int row, int col, TileType type, bool animateFromAbove)
        {
            Vector3 targetPos = CellToWorld(row, col);
            Vector3 spawnPos = animateFromAbove ? CellToWorld(rows, col) : targetPos;

            Tile tile = Instantiate(tilePrefab, spawnPos, Quaternion.identity, transform);
            tile.Init(row, col, type, tileSprites[(int)type]);
            _tiles[row, col] = tile;

            if (animateFromAbove)
                tile.MoveTo(targetPos, fillDuration);

            return tile;
        }

        private Vector3 CellToWorld(int row, int col)
        {
            return transform.position + new Vector3(col * cellSize, row * cellSize, 0f);
        }

        public void OnTileClicked(Tile tile)
        {
            if (_isBusy) return;

            if (_selectedTile == null)
            {
                _selectedTile = tile;
                return;
            }

            if (_selectedTile == tile)
            {
                _selectedTile = null;
                return;
            }

            if (AreNeighbours(_selectedTile, tile))
            {
                StartCoroutine(TrySwap(_selectedTile, tile));
            }

            _selectedTile = null;
        }

        private bool AreNeighbours(Tile a, Tile b)
        {
            int rowDiff = Mathf.Abs(a.Row - b.Row);
            int colDiff = Mathf.Abs(a.Column - b.Column);
            return (rowDiff + colDiff) == 1;
        }

        private IEnumerator TrySwap(Tile a, Tile b)
        {
            _isBusy = true;

            SwapTilesInGrid(a, b);
            yield return AnimateSwap(a, b);

            var matches = MatchFinder.FindMatches(BuildTypeSnapshot());

            if (matches.Count == 0)
            {
                // Eşleşme yoksa swap'ı geri al
                SwapTilesInGrid(a, b);
                yield return AnimateSwap(a, b);
                _isBusy = false;
                yield break;
            }

            GameManager.Instance?.ConsumeMove();

            yield return ResolveMatches(matches);
            _isBusy = false;
        }

        private void SwapTilesInGrid(Tile a, Tile b)
        {
            int aRow = a.Row, aCol = a.Column;
            int bRow = b.Row, bCol = b.Column;

            _tiles[aRow, aCol] = b;
            _tiles[bRow, bCol] = a;

            a.SetCoordinates(bRow, bCol);
            b.SetCoordinates(aRow, aCol);
        }

        private IEnumerator AnimateSwap(Tile a, Tile b)
        {
            a.MoveTo(CellToWorld(a.Row, a.Column), swapDuration);
            b.MoveTo(CellToWorld(b.Row, b.Column), swapDuration);
            yield return new WaitForSeconds(swapDuration);
        }

        private TileType?[,] BuildTypeSnapshot()
        {
            var snapshot = new TileType?[rows, columns];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < columns; c++)
                    snapshot[r, c] = _tiles[r, c] != null ? _tiles[r, c].Type : (TileType?)null;

            return snapshot;
        }

        private IEnumerator ResolveMatches(HashSet<(int row, int col)> matches)
        {
            int totalCleared = matches.Count;

            foreach (var (row, col) in matches)
            {
                Destroy(_tiles[row, col].gameObject);
                _tiles[row, col] = null;
            }

            GameManager.Instance?.AddScore(totalCleared);

            yield return new WaitForSeconds(0.1f);
            yield return CollapseAndRefill();

            // Düşen taşlar yeni eşleşmeler doğurabilir, kademeli (cascade) olarak devam ediyoruz.
            var cascadeMatches = MatchFinder.FindMatches(BuildTypeSnapshot());
            if (cascadeMatches.Count > 0)
                yield return ResolveMatches(cascadeMatches);
        }

        private IEnumerator CollapseAndRefill()
        {
            for (int c = 0; c < columns; c++)
            {
                int writeRow = 0;

                for (int r = 0; r < rows; r++)
                {
                    if (_tiles[r, c] == null) continue;

                    if (writeRow != r)
                    {
                        Tile falling = _tiles[r, c];
                        _tiles[r, c] = null;
                        _tiles[writeRow, c] = falling;
                        falling.SetCoordinates(writeRow, c);
                        falling.MoveTo(CellToWorld(writeRow, c), fillDuration);
                    }

                    writeRow++;
                }

                for (int r = writeRow; r < rows; r++)
                {
                    TileType type = (TileType)Random.Range(0, tileSprites.Length);
                    SpawnTile(r, c, type, animateFromAbove: true);
                }
            }

            yield return new WaitForSeconds(fillDuration);
        }
    }
}
