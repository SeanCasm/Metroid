using MetroidDX.Data;
using MetroidDX.Game.Scenes;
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
                PlayerInventory i = GameEssentials.current.playerInventory;
                int count = i.GetItemStatuses().Count + i.Reserves.Count;
                RuntimeData.instance.TotalItemsCollected = count;
                RuntimeData.instance.GameTime = TimeCounter.instance.TimeArrayIntToString();
                FindObjectOfType<GameScene>().LoadFinalCinematic();
            }
        }
    }
}