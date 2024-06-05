using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Game
{
    public class ImpactPrefabConfig : MonoBehaviour
    {
        private void OnEnable()
        {
            gameObject.GetChild(0).transform.SetParent(null);
        }
        public void Init(ImpactConfig i)
        {
            if (i == null)
                return;
            transform.localScale = Vector2.one * i.scale;
            GetComponent<SpriteRenderer>().material = i.material;
            var a = GetComponent<AudioSource>();

            a.clip = i.impactEffect;
            a.Play();
        }
    }
}
