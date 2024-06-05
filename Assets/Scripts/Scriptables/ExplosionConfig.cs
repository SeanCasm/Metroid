using UnityEngine;
namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new Explosion config", menuName = "ScriptableObjects/Effects/BeamExplosion")]
    public class ExplosionConfig : ScriptableObject
    {
        public int scale = 1;
        public int damage = 0;
        public string[] interactionTags;
    }
}