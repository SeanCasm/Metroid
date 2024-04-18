using UnityEngine;

public class WeaponHint : MonoBehaviour
{
    [Header("Hint for door openning")]
    [SerializeField] Transform door;
    [SerializeField] Animator animator;
    Vector2 origin;
    private void OnEnable()
    {
        SetPosition();
    }
    public void ShowHintCanvas()
    {
        if (animator.GetBool("Enable"))
            return;
        animator.SetBool("Enable", true);
        origin = transform.position;
        Invoke(nameof(Disable), 3);
    }
    void SetPosition()
    {
        Vector2 doorPosition = door.position;
        transform.SetParent(null, false);
        transform.position = doorPosition + (Vector2)(door.transform.right * .48f);
    }
    void Disable()
    {
        animator.SetBool("Enable", false);
    }
    public void HideCanvas()
    {
        transform.SetParent(door);
        transform.position = origin;
        animator.Rebind();
    }
}
