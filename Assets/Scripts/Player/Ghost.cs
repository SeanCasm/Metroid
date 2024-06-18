using UnityEngine;

public class Ghost : MonoBehaviour
{
    [SerializeField] SpriteRenderer sRen;
    public void Init()
    {
        gameObject.SetActive(false);
    }
    public void Enable()
    {
        gameObject.SetActive(true);
    }
    public void Disable()
    {
        gameObject.SetActive(false);
    }
    public void UpdatePosition(Sprite sprite, bool flipX, Transform playerTransform)
    {
        sRen.sprite = sprite;
        sRen.flipX = flipX;
        transform.position = playerTransform.position;
        transform.eulerAngles = playerTransform.eulerAngles;
    }
}
