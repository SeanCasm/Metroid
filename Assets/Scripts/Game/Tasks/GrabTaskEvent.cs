using System;
using System.Collections.Generic;

namespace MetroidDX.Game
{
    public class GrabTaskEvent : TaskEvent
    {
        private void OnDisable()
        {

        }
        protected override void ActionsToComplete()
        {
            base.ActionsToComplete();
            TaskMenu.current.UpdateTask(relatedTask);
        }
    }
}