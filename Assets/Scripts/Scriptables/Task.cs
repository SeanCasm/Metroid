using UnityEngine;
namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new Task", menuName = "ScriptableObjects/Tasks/Task")]
    public class Task : ScriptableObject
    {
        public int id;
        public Task dependsOf;
        public Sprite icon;
        public bool current;
        public bool completed;
        public bool final;
        public string missionName;
        [Multiline(5)]
        public string description;
        public int listOrder;
        public void IsCurrent()
        {
            if (dependsOf != null)
                current = dependsOf.completed;
            current = false;
        }
    }
}