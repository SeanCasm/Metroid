using UnityEngine;
namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new Beam impact config", menuName = "ScriptableObjects/Effects/BeamImpact")]
    public class ImpactConfig : ScriptableObject
    {
        public float scale = 1;
        public Material material;
        public AudioClip impactEffect;
    }
}