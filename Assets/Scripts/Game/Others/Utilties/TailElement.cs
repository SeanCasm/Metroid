using System.Collections;
using UnityEngine;


namespace MetroidDX.Enemies.AI
{
    public class TailElement : MonoBehaviour
    {
        public float lifeTime;
        public void Disable()
        {
            Invoke(nameof(DisableAfterTime), lifeTime);
        }
        void DisableAfterTime()
        {
            gameObject.SetActive(false);
        }
    }
}