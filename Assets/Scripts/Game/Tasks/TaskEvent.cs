using System;
using System.Collections.Generic;
using MetroidDX.Game.UI;
using UnityEngine;

namespace MetroidDX.Game
{
    public class TaskEvent : MonoBehaviour
    {
        [SerializeField] protected Task relatedTask;
        protected virtual void ActionsToComplete()
        {
            MessageHandler.instance.SetMessage(
                relatedTask.missionName + "Completed"
                , 5
                , relatedTask.icon
            );
        }
    }
}