using UnityEngine;
using MetroidDX.Data;
using System.Collections;
using MetroidDX.Game;
using MetroidDX.Enemies;
using MetroidDX.Player;
using MetroidDX.Scriptables;
using MetroidDX.Player.Weapon;

namespace MetroidDX.Events
{
    public class FinalTaskCompleted : TaskCompleted
    {
        [SerializeField] Transform core;
        [SerializeField] GameObject powerBomb, explosion;
        [SerializeField] DestroyableObjectRegister[] objectsToDestroy;
        [SerializeField] ExplosionConfig explosionConfig;
        private Collider2D playerHitbox;
        public void OnCompletedTask()
        {
            StartCoroutine(nameof(DestroyCore));
        }
        private IEnumerator DestroyCore()
        {
            float time = 0;
            while (time < 2)
            {
                for (float i = 1; i < 3; i += .1f)
                {
                    core.localScale = Vector2.one * i;
                    time += Time.deltaTime;
                    yield return null;
                }
                for (float i = 3; i >= 1; i -= .1f)
                {
                    core.localScale = Vector2.one * i;
                    time += Time.deltaTime;
                    yield return null;
                }
            }
            for (float i = 3; i >= 0; i -= .1f)
            {
                core.localScale = Vector2.one * i;
                yield return null;
            }
            core.localScale = Vector2.zero;
            DestroyRoom();
        }
        private void DestroyRoom()
        {
            RuntimeData.instance.IsFinalMissionCompleted = true;
            GameEssentials.current?.playerHealth.HugeHit();

            InstantiatePowerBomb();
            StartCoroutine(nameof(DestroyObjects));

        }
        private void InstantiatePowerBomb()
        {
            var obj = Instantiate(powerBomb, transform.position, Quaternion.identity);
            obj.GetComponent<PowerBomb>().MultiplyCurrentDamage(3);
            obj.GetComponent<Animator>().SetTrigger("Explode");
            PlayerController p = GameEssentials.current.playerController;
            PlayerKnockBack knockBack = p.GetComponentInChildren<PlayerKnockBack>();
            knockBack.PowerBombHit(obj.transform.position.x);
        }
        private IEnumerator DestroyObjects()
        {
            for (int i = 0; i < objectsToDestroy.Length; i++)
            {
                objectsToDestroy[i].OnDeathDestroyed();
                var e = Instantiate(explosion, objectsToDestroy[i].transform.position, Quaternion.identity);
                e.GetComponent<Explosion>().ConfigBeforeEnable(explosionConfig);
                if (objectsToDestroy[i] != null)
                    Destroy(objectsToDestroy[i].gameObject);
                yield return new WaitForSeconds(.1f);
            }
            base.UpdateTaskUI();
        }
    }
}