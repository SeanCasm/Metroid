using MetroidDX.Data;
using UnityEngine;

namespace MetroidDX.Game.UI
{
    public class FinalStats : MonoBehaviour
    {
        [SerializeField] TMPro.TextMeshProUGUI items;
        [SerializeField] int totalItems = 51;
        private void Start()
        {
            float p = (float)RuntimeData.instance.TotalItemsCollected / totalItems * 100;
            items.text = $"Item collection: {Mathf.RoundToInt(p)}%\n Game time: {RuntimeData.instance.GameTime}";
        }

    }
}