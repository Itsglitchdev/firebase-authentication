using UnityEngine;
using UnityEngine.EventSystems;

namespace ArrowPuzzle
{
    public sealed class InputManager : MonoBehaviour, IPointerClickHandler
    {
        private EventBus events;
        private GameplayBoard board;

        public void Bind(EventBus eventBus, GameplayBoard gameplayBoard)
        {
            events = eventBus;
            board = gameplayBoard;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || board == null || !board.IsOpen)
                return;

            events.Publish(new CellPressed(board.CellAt(eventData.position)));
        }
    }
}
