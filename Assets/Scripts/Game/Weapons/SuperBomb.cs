using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using MetroidDX.Enemies;
using MetroidDX.Player;

public class SuperBomb : Bomb
{
    #region Unity methods
    [SerializeField] float damageRate = .2f;
    private Collider2D coll2D;
    private List<EnemyHealth> enemies = new();
    public void MultiplyCurrentDamage(int multiplier) => Damage *= multiplier;
    new void Start()
    {
        base.Start();
        coll2D = GetComponent<Collider2D>();
    }
    new private void OnEnable()
    {
        base.OnEnable();
        InvokeRepeating(nameof(RepeatingDamage), damageRate, damageRate);
    }
    new void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemy"))
        {
            if (col.TryGetComponent<EnemyHealth>(out var health))
                enemies.Add(health);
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
        for (int i = 0; i < enemies.Count; i++)
        {
            var enemy = enemies[i];
            TryDoDamage(enemy);
        }
    }
    public override int Stun()
    {
        return 2;
    }
}