using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using MetroidDX.Game.Health;
using MetroidDX.Enemies;

public class SuperBomb : Bomb
{
    #region Unity methods
    private Collider2D coll2D;
    private Queue<EnemyHealth> enemies = new Queue<EnemyHealth>();
    new void Start()
    {
        base.Start();
        coll2D = GetComponent<Collider2D>();
    }
    new private void OnEnable()
    {
        base.OnEnable();
        InvokeRepeating("RepeatingDamage", .25f, .25f);
    }
    new void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            EnemyHealth health = col.GetComponent<EnemyHealth>();
            if (health != null)
                enemies.Enqueue(health);
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Enemy") && enemies.Count > 0)
        {
            var enemy = enemies.Dequeue();
            TryDoDamage(damage, enemy, beamType);
        }
    }
    #endregion
    private void Explode()
    {
        animator.SetTrigger("Explode");
    }
    #region Public methods
    public new void PlayExplosion()
    {
        base.PlayExplosion();
    }
    public void Destroy()
    {
        Destroy(gameObject);
    }
    #endregion
    private void RepeatingDamage()
    {
        coll2D.enabled = !coll2D.enabled;
    }
}
