using UnityEngine;
using MatchThree.Core;

namespace MatchThree.Gameplay
{
    // Tile prefabına eklenir; Collider2D üzerinden mouse/touch tıklamasını
    // yakalayıp GridManager'a haber verir.
    [RequireComponent(typeof(Tile))]
    public class TileInputHandler : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        private Tile _tile;
        private Collider2D _collider;

        private void Awake()
        {
            _tile = GetComponent<Tile>();
            _collider = GetComponent<Collider2D>();

            if (gridManager == null)
                gridManager = FindFirstObjectByType<GridManager>();
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            if (gridManager == null || gridManager.IsBusy) return;
            if (Camera.main == null) return;

            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (_collider.OverlapPoint(worldPoint))
                gridManager.OnTileClicked(_tile);
        }
    }
}
