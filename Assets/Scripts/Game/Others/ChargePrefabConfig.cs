using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Game
{
    public class ChargePrefabConfig : MonoBehaviour
    {
        [SerializeField] SpriteRenderer[] renderers;
        public void Init(ChargeConfig c)
        {
            transform.localScale = Vector2.one * c.scale;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].material = c.material;
        }
    }
}