using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle
{
    public sealed class GameplayBoard : MonoBehaviour
    {
        [SerializeField] private Camera boardCamera;
        [SerializeField] private RectTransform boardArea;
        [SerializeField] private Sprite arrowSprite;

        private readonly Dictionary<Vector2Int, ArrowBehaviour> arrows = new Dictionary<Vector2Int, ArrowBehaviour>();
        private readonly Vector3[] corners = new Vector3[4];
        private EventBus events;
        private Transform pieces;
        private LevelLayout layout;
        private Vector2Int screenSize;

        public void Bind(EventBus eventBus)
        {
            events = eventBus;
            events.Subscribe<BoardOpened>(Open);
            events.Subscribe<BoardClosed>(Close);
            events.Subscribe<ArrowResolved>(Resolve);
        }

        public Vector2Int CellAt(Vector2 screenPosition)
        {
            var local = pieces.InverseTransformPoint(ToWorld(screenPosition));
            return new Vector2Int(Mathf.FloorToInt(local.x + 0.5f), Mathf.FloorToInt(local.y + 0.5f));
        }

        public bool IsOpen => pieces != null;

        private void Open(BoardOpened message)
        {
            Close(default);
            layout = message.Layout;
            pieces = new GameObject("Board Pieces").transform;
            pieces.SetParent(transform, false);
            foreach (var arrow in layout.Arrows)
            {
                var piece = new GameObject($"Arrow {arrow.Cell.x}, {arrow.Cell.y}", typeof(SpriteRenderer));
                piece.transform.SetParent(pieces, false);
                var behaviour = piece.AddComponent<ArrowBehaviour>();
                behaviour.Initialize(arrow, arrowSprite);
                arrows.Add(arrow.Cell, behaviour);
            }
            Canvas.ForceUpdateCanvases();
            FitBoard();
        }

        private void LateUpdate()
        {
            if (IsOpen && boardArea.gameObject.activeInHierarchy &&
                (screenSize.x != Screen.width || screenSize.y != Screen.height))
                FitBoard();
        }

        private void FitBoard()
        {
            boardArea.GetWorldCorners(corners);
            var bottomLeft = ToWorld(RectTransformUtility.WorldToScreenPoint(null, corners[0]));
            var topRight = ToWorld(RectTransformUtility.WorldToScreenPoint(null, corners[2]));
            var size = topRight - bottomLeft;
            float scale = Mathf.Min(size.x / Mathf.Max(7, layout.Width), size.y / Mathf.Max(7, layout.Height)) * 0.95f;
            var center = (bottomLeft + topRight) / 2f;
            pieces.localScale = Vector3.one * scale;
            pieces.position = center - new Vector3(layout.Width - 1, layout.Height - 1) * (scale * 0.5f);
            screenSize = new Vector2Int(Screen.width, Screen.height);
        }

        private Vector3 ToWorld(Vector2 screenPosition) => boardCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, transform.position.z - boardCamera.transform.position.z));

        private void Resolve(ArrowResolved message)
        {
            if (!arrows.TryGetValue(message.Cell, out var arrow)) return;
            if (message.Escaped) arrows.Remove(message.Cell);
            arrow.Resolve(message.Escaped, Mathf.Max(layout.Width, layout.Height) + 2f);
        }

        private void Close(BoardClosed message)
        {
            arrows.Clear();
            if (pieces == null) return;
            pieces.gameObject.SetActive(false);
            Destroy(pieces.gameObject);
            pieces = null;
        }

        private void OnDestroy()
        {
            if (events == null) return;
            events.Unsubscribe<BoardOpened>(Open);
            events.Unsubscribe<BoardClosed>(Close);
            events.Unsubscribe<ArrowResolved>(Resolve);
        }
    }
}
