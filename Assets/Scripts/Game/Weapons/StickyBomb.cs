using UnityEngine;
using MetroidDX.Player.Weapon;
public class StickyBomb : Weapon, IEnemyStunner
{
    [SerializeField] Animator animator;
    private bool isExploding;
    private float currentSpeed;
    protected new void Start()
    {
        base.Start();
        rigid = GetComponent<Rigidbody2D>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        CancelLifetimeBackToGun();
        Invoke(nameof(StartExplosion), Lifetime);
        currentSpeed = Speed;
        Direction = parent.right;
        transform.eulerAngles = parent.eulerAngles;
    }

    void FixedUpdate()
    {
        rigid.velocity = Direction.normalized * currentSpeed;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        bool isEnemy = collision.CompareTag(Utilities.enemyTag);

        if (isEnemy)
        {
            if (isExploding)
                base.TryDamageEnemy(collision);
            else
            {
                transform.parent = collision.transform;
                BackToGun();
            }
            return;
        }

        CheckForCollisions(collision);
    }
    public override void FloorCollision(Vector2 impactPoint)
    {
        CancelLifetimeBackToGun();
        currentSpeed = 0;
        rigid.velocity = Vector2.zero;
        transform.position = impactPoint;
        BackToGun();
    }
    protected override void BackToGun()
    {
        Invoke(nameof(StartExplosion), .5f);
    }
    private void CancelLifetimeBackToGun()
    {
        CancelInvoke(nameof(BackToGun));
    }
    private void StartExplosion()
    {
        animator.SetTrigger("Explode");
        collider.enabled = false;
    }
    private void Explode()
    {
        isExploding = true;
        collider.enabled = true;
    }
    private void ExplosionCompleted()
    {
        animator.Rebind();
        transform.SetParent(null);
        base.BackToGun();
    }
    public int Stun()
    {
        return 1;
    }
}