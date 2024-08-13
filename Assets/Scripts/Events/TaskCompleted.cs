using MetroidDX.Game;
using MetroidDX.Game.UI;
using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Events
{
    public class TaskCompleted : MonoBehaviour
    {
        [SerializeField] Task relatedTask;
        public void UpdateTaskUI()
        {
            FindObjectOfType<TaskMenu>().UpdateTask(relatedTask.missionName);
            MessageHandler.instance.SetMessage($"Mission '{relatedTask.missionName}' completed", relatedTask.icon, showInfoInput: false);
        }
    }
}