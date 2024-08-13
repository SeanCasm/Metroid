using System.Collections;
using MetroidDX.Data;
using MetroidDX.Game.Scenes;
using MetroidDX.Game.UI;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Events
{
    public class FinalCinematicTrigger : TaskCompleted
    {
        private void OnEnable()
        {
            if (RuntimeData.instance.IsFinalMissionCompleted)
            {
                GetComponent<Collider2D>().enabled = true;
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                base.UpdateTaskUI();
                FindObjectOfType<Pause>().PauseInputs();
                var i = other.GetComponentInParent<PlayerInventory>();
                var h = other.GetComponentInParent<HandCannon>();
                int count = i.GetCollectedItemsCount() + i.Reserves.Count - h.InitialAmmunitionsSelected;
                if (count <= 0)
                    count = 0;
                RuntimeData.instance.TotalItemsCollected = count;
                RuntimeData.instance.GameTime = TimeCounter.TimeArrayIntToString();
                StartCoroutine(WaitForPlayerLanding(i.GetComponent<GroundChecker>()));
            }
        }
        IEnumerator WaitForPlayerLanding(GroundChecker p)
        {
            yield return new WaitUntil(() => p.IsGrounded);
            FindObjectOfType<GameScene>().LoadFinalCinematic();
        }
    }
}