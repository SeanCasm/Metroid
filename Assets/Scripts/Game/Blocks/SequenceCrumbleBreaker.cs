using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class SequenceCrumbleBreaker : MonoBehaviour
    {
        [SerializeField] SequenceCrumbleBlock[] blocks;
        private void Start()
        {
            // Testing
            // StartCrumble();
        }
        public void StartCrumble()
        {
            StartCoroutine(Sequence());
        }
        IEnumerator Sequence()
        {
            float t = 0;
            int index = 0;
            while (t <= 1)
            {
                blocks[index].DestroyBlock();
                yield return new WaitForSeconds(.1f);
                RuntimeData.instance?.UpdateInteractableObject(blocks[index].transform.position.GetHashCode(), true);
                t += Time.deltaTime;
                index++;
            }
        }
    }
}