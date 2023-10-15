using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using MetroidDX.Enemies;
using MetroidDX.Player.Health;

public class SuperBomb : Bomb
{
    #region Unity methods
    private Collider2D coll2D;
    private List<EnemyDestroyableHealth> enemies = new();
    private PlayerHealth playerHealth;
    public void MultiplyCurrentDamage(float multiplier) => damage *= multiplier;
    new void Start()
    {
        base.Start();
        coll2D = GetComponent<Collider2D>();
    }
    new private void OnEnable()
    {
        base.OnEnable();
        InvokeRepeating(nameof(RepeatingDamage), .25f, .25f);
    }
    new void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            EnemyDestroyableHealth health = col.GetComponent<EnemyDestroyableHealth>();
            if (health != null)
                enemies.Add(health);
        }
        if (col.CompareTag("Player"))
            playerHealth = col.GetComponentInParent<PlayerHealth>();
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
        for (int i = 0; i < enemies.Count; i++)
        {
            var enemy = enemies[i];
            TryDoDamage(damage, enemy, beamType);
        }
        playerHealth?.TakeByBurn(3);
    }
}
