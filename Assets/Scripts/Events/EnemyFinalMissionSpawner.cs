using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Events
{
    public class EnemyFinalMissionSpawner : MonoBehaviour
    {
        private void OnEnable()
        {
            GameObject enemy = gameObject.GetChild(0);
            if (RuntimeData.instance.IsFinalMissionCompleted)
            {
                enemy.transform.SetParent(null);
                enemy.SetActive(true);
            }
            else
                Destroy(gameObject);
        }
    }
}
