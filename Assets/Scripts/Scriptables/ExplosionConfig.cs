using UnityEngine;
[CreateAssetMenu(fileName = "new Explosion config", menuName = "ScriptableObjects/Effects")]
public class ExplosionConfig : ScriptableObject
{
    public int scale = 1;
    public int damage = 0;
    public string[] interactionTags;
}