using UnityEngine;
namespace MetroidDX.Game.Config
{
    public abstract class Settings : MonoBehaviour
    {
        protected abstract void Start();
        public abstract void Reset();
        protected abstract void Load();
    }
}