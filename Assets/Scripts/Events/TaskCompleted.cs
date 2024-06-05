using MetroidDX.Data;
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
            TaskMenu.instance.UpdateTask(relatedTask);
            MessageHandler.instance.SetMessage($"Mission {relatedTask.missionName} completed", sprite: relatedTask.icon, showInfoInput: false);
            RuntimeData.instance.AddTask(relatedTask.id);
        }
    }
}