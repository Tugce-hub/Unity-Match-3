using UnityEngine;

namespace MatchThree.Core
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class Tile : MonoBehaviour
    {
        public int Row { get; private set; }
        public int Column { get; private set; }
        public TileType Type { get; private set; }

        [SerializeField] private SpriteRenderer spriteRenderer;

        public void Init(int row, int column, TileType type, Sprite sprite)
        {
            Row = row;
            Column = column;
            Type = type;

            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            spriteRenderer.sprite = sprite;
            name = $"Tile_{row}_{column}_{type}";
        }

        public void SetCoordinates(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public void MoveTo(Vector3 worldPosition, float duration)
        {
            StopAllCoroutines();
            StartCoroutine(MoveRoutine(worldPosition, duration));
        }

        private System.Collections.IEnumerator MoveRoutine(Vector3 target, float duration)
        {
            Vector3 start = transform.position;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(start, target, elapsed / duration);
                yield return null;
            }

            transform.position = target;
        }
    }
}
