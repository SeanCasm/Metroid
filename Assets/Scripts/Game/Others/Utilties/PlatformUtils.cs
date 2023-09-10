using UnityEngine;
namespace MetroidDX.Game.Utils
{
    public class PlatformUtils
    {
        public PlatformUtils()
        {

        }
        public Vector2 SetOriginPoint(Transform transform, Vector3 direction, float offsetFromCenter = .09f)
        => transform.position + (offsetFromCenter * direction);
    }
}