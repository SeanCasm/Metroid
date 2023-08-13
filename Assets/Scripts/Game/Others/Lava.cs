using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemies;
using MetroidDX.Player;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Lava : Fluid
    {
        [SerializeField] float damageRate;
        [SerializeField] int damage;
        private AudioSource audioPlayer;
        private void Awake()
        {
            audioPlayer = GetComponent<AudioSource>();
        }
        new void OnTriggerEnter2D(Collider2D col)
        {
            base.OnTriggerEnter2D(col);
            if (col.CompareTag("Player"))
            {
                if (playerH == null)
                    playerH = col.GetComponentInParent<PlayerHealth>();

                if (skinSwapper == null)
                    skinSwapper = col.GetComponentInParent<SkinSwapper>();

                skinSwapper.OnVariaSelected += PlayerUsingVaria;
                StartCoroutine(nameof(StartDamage));

            }
            else if (col.CompareTag("Enemy"))
            {
            }
        }
        new void OnTriggerExit2D(Collider2D col)
        {
            base.OnTriggerExit2D(col);
            if (col.CompareTag("Player"))
            {
                audioPlayer.Stop();
                skinSwapper.OnVariaSelected -= PlayerUsingVaria;
                StopCoroutine(nameof(StartDamage));
            }
        }
        private new void OnDisable()
        {
            skinSwapper.OnVariaSelected -= PlayerUsingVaria;
        }
        private void PlayerUsingVaria(bool isUsing)
        {
            if (!isUsing)
                StartCoroutine(nameof(StartDamage));
            else
            {
                audioPlayer.Stop();
                StopCoroutine(nameof(StartDamage));
            }
        }
        private IEnumerator StartDamage()
        {
            while (!skinSwapper.isUsingVaria)
            {
                playerH.TakeByBurn(damage);
                if (!audioPlayer.isPlaying)
                    audioPlayer.Play();
                yield return new WaitForSeconds(damageRate);
            }
        }
    }
}
