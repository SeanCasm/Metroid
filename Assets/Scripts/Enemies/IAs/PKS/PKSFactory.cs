using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class PKSFactory : MonoBehaviour
    {
        [SerializeField] PKSUnit02AI unit, iceUnit;
        [SerializeField] Transform spawnPoint;
        [SerializeField] AnimationCurve animationCurve;
        public void Create(int amount)
        {
            PKSUnit02AI[] units = new PKSUnit02AI[amount];
            for (int i = 0; i < amount - 1; i++)
            {
                var pks = Instantiate(unit, spawnPoint.position, Quaternion.identity, spawnPoint);
                units[i] = pks;
            }
            units[amount - 1] = Instantiate(iceUnit, spawnPoint.position, Quaternion.identity, spawnPoint);
            StartCoroutine(StartUnitMovement(units));
        }
        Vector2[] CreateTargets()
        {
            Vector2[] targets = new Vector2[3];
            for (int i = 0; i < 3; i++)
            {
                targets[i] = spawnPoint.position + (.8f + i * .32f) * -Vector3.up;
            }
            return targets;
        }
        IEnumerator StartUnitMovement(PKSUnitAI[] pksUnit)
        {
            float elapsedTime = 0;
            Vector2 initialPosition = spawnPoint.position;
            Vector2[] targets = CreateTargets();
            PlayerDetector[] detectors = new PlayerDetector[pksUnit.Length];
            for (int i = 0; i < pksUnit.Length; i++)
            {
                var detector = pksUnit[i].gameObject.GetComponentInChildren<PlayerDetector>();
                detectors[i] = detector;
            }
            while (elapsedTime < .25f)
            {
                for (int i = 0; i < pksUnit.Length; i++)
                {
                    Vector2 newPosition = Vector2.Lerp(initialPosition, targets[i], animationCurve.Evaluate(elapsedTime / 1));
                    pksUnit[i].transform.position = newPosition;
                }
                yield return null;
                elapsedTime += Time.deltaTime;
            }
            for (int i = 0; i < pksUnit.Length; i++)
            {
                pksUnit[i].transform.SetParent(null);
                detectors[i].enabled = true;
                pksUnit[i].enabled = true;
                yield return new WaitForSeconds(.4f);
            }
        }
    }
}