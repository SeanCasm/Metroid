using System;
using MetroidDX.Scriptables;

namespace MetroidDX.Player
{
    [Serializable]
    public class TaskStatus
    {
        public bool IsCompleted { get; private set; }
        public bool IsCurrentTask { get; private set; }
        public bool IsFinalMission { get; private set; }
        public string TaskName { get; private set; }
        /// <summary>
        /// To refer item information data from his respective scriptable object, to avoid data modification.
        /// </summary>
        [NonSerialized]
        public readonly Task scriptableObjectRef;
        public TaskStatus(Task scriptableObjectRef)
        {
            this.scriptableObjectRef = scriptableObjectRef;
            TaskName = scriptableObjectRef.missionName;
            IsFinalMission = scriptableObjectRef.isFinalMission;
        }
        public void CompleteTask()
        {
            IsCompleted = true;
            IsCurrentTask = false;
        }
        public void SetCurrentTask()
        {
            IsCurrentTask = true;
            IsCompleted = false;
        }
    }
}