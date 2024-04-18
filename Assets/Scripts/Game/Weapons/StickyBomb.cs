using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
public class StickyBomb : Bomb, IEnemyStunner
{
    [SerializeField] float speed;
    private bool poolRemoved, isExploding;
    Collider2D bombCollider;
    private float currentSpeed;
    new void Start()
    {
        base.Start();
        bombCollider = GetComponent<Collider2D>();
        rigid = GetComponent<Rigidbody2D>();
    }
    new void OnEnable()
    {
        base.OnEnable();
        Pool.OnPoolChanged += PoolChanged;
        currentSpeed = speed;
        OnExplosion += BackToGun;
        Invoke(nameof(Explode), timeToExplode);
        Direction = parent.right;
        transform.eulerAngles = parent.eulerAngles;
    }
    private void OnDisable()
    {
        Pool.OnPoolChanged -= PoolChanged;
        OnExplosion -= BackToGun;
    }
    void FixedUpdate()
    {
        rigid.velocity = Direction.normalized * currentSpeed;
    }
    new void OnTriggerEnter2D(Collider2D collision)
    {
        if (isExploding) base.OnTriggerEnter2D(collision);
        if (collision.CompareTag(Utilities.groundTag) || collision.CompareTag("Crumble"))
        {
            Stop();
            transform.position = collision.ClosestPoint(transform.position);
        }
        else if (collision.CompareTag(Utilities.enemyTag))
        {
            Stop();
            transform.parent = collision.transform;
        }
        void Stop()
        {
            rigid.velocity = Vector2.zero;
            bombCollider.enabled = false;
            currentSpeed = 0;
        }
    }
    void Explode()
    {
        animator.SetTrigger("Explode");
        isExploding = true;
        bombCollider.enabled = true;
        currentSpeed = 0;
    }
    private void PoolChanged() => poolRemoved = true;
    private void BackToGun()
    {
        if (!pooleable || poolRemoved) Destroy(gameObject);
        else audioPlayer.clip = null;

        isExploding = false;
    }
    public int Stun()
    {
        return 1;
    }
}