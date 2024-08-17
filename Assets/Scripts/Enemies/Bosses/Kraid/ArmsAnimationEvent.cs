using MetroidDX.Enemies;
using MetroidDX.Enemies.AI;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.Events;

public class ArmsAnimationEvent : MonoBehaviour
{
    [SerializeField] KraidAI kraidIA;
    [SerializeField] UnityEvent onSwordTouchedGound;
    [SerializeField] GameObject bullets, groundExplosion;
    [SerializeField] Transform swordShootPoint;
    [SerializeField] Transform handShootpoint;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip shootClip, swordClip, explosionClip;
    PlayerController playerController;
    private void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }
    public void Animation_FireCompleted()
    {
        kraidIA.UpdateAttack();
        CancelInvoke(nameof(InstantiateBullets));
    }
    public void Animation_StartGoingBackwards()
    {
        kraidIA.StartGoingBackwards();
    }
    public void Animation_HitGround()
    {
        onSwordTouchedGound?.Invoke();
        InstantiateExplosion();
        audioSource.clip = explosionClip;
        audioSource.Play();
    }
    public void Animation_Fire()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.clip = shootClip;
            audioSource.Play();
        }
        InstantiateBullets();
    }
    public void Animation_SwordSoundEffect()
    {
        audioSource.clip = swordClip;
        audioSource.Play();
    }

    void InstantiateExplosion()
    {
        Vector2 frontPoint = swordShootPoint.position + Vector3.left * .64f;
        for (int i = 0; i < 3; i++)
        {
            Instantiate(groundExplosion, frontPoint, Quaternion.identity, null);
            frontPoint += Vector2.right * .64f;
        }
    }
    void InstantiateBullets()
    {
        var bullet = Instantiate(bullets, handShootpoint.position, Quaternion.identity, null);
        var direction = (playerController.TransformCenter - swordShootPoint.position).normalized;
        bullet.GetComponent<Weapon>().SetRotationAndApplyDirection(direction);
    }
}
