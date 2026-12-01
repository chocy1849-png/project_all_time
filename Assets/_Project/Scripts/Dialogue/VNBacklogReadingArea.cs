using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Dialogue
{
    public class VNBacklogReadingArea : Selectable
    {
        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir is MoveDirection.Up or MoveDirection.Down)
                eventData.Use();
            else
                base.OnMove(eventData);
        }
    }
}
