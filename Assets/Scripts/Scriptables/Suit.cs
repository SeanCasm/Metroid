using UnityEngine;
[CreateAssetMenu(fileName = "new Suit", menuName = "ScriptableObjects/Player/Suit")]
public class Suit : ScriptableObject
{
    public string suitName = "";
    public bool equipped;
    public Sprite portait;
    public Sprite[] suitLeft, suitRight;
    public Sprite[] deathSprites;
    public int priority;
    [Range(0, 1)]
    public float stuntProb = 1, defense = 0;
}
