using UnityEngine;

public interface ISpawnable
{
    Vector2 PlayerPosition { get; set; }
    void Enable(Vector2 playerPosition, Vector2 spawn);
    void Destroy();
}