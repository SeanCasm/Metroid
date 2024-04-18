using UnityEngine;
public interface IPooleable
{
    Transform Parent { get; set; }
    void SetPooleable(bool isPooleable);
}