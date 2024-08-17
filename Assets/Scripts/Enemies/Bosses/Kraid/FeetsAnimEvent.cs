using UnityEngine;
public class FeetsAnimEvent : MonoBehaviour
{
    [SerializeField] Transform kraidRoot;
    public void Animation_Move()
    {
        kraidRoot.position += Vector3.left * .16f;
    }
    public void Animation_MoveBackwards()
    {
        kraidRoot.position += Vector3.right * .16f;
    }
}