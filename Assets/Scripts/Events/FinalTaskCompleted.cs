using UnityEngine;
using MetroidDX.Data;

namespace MetroidDX.Events
{
    public class FinalTaskCompleted : MonoBehaviour
    {
        public void OnCompletedTask()
        {
            RuntimeData.instance.IsFinalMission = true;
        }
    }
}