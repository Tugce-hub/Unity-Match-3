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

        private void Awake()
        {
            _tile = GetComponent<Tile>();

            if (gridManager == null)
                gridManager = FindObjectOfType<GridManager>();
        }

        private void OnMouseDown()
        {
            if (gridManager == null || gridManager.IsBusy) return;
            gridManager.OnTileClicked(_tile);
        }
    }
}
