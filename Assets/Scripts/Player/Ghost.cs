using UnityEngine;

public class Ghost : MonoBehaviour
{
    [SerializeField] int frameRate = 5;
    [SerializeField] SpriteRenderer sRen;

    public void Init(int frameRate, bool enable = false)
    {
        this.frameRate = frameRate;
        gameObject.SetActive(enable);
    }
    public void Enable()
    {
        gameObject.SetActive(true);
    }
    public void Disable()
    {
        if (IsActive)
            gameObject.SetActive(false);
    }
    public bool IsActive => gameObject.activeSelf;
    public void UpdatePositionImmediately(Sprite sprite, bool flipX, Transform playerTransform)
    {
        sRen.sprite = sprite;
        sRen.flipX = flipX;
        transform.position = playerTransform.position;
        transform.eulerAngles = playerTransform.eulerAngles;

        Enable();
    }
    public void UpdatePosition(Sprite sprite, bool flipX, Transform playerTransform)
    {
        if (Time.frameCount % frameRate != 0)
            return;
        sRen.sprite = sprite;
        sRen.flipX = flipX;
        transform.position = playerTransform.position;
        transform.eulerAngles = playerTransform.eulerAngles;
    }
}
