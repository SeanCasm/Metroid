using UnityEngine;
namespace MetroidDX.Game.Weapon
{
    public class CreateDangerImpact : MonoBehaviour
    {
        [SerializeField] GameObject impactPrefab;

        public void InstantiateOnImpactPoint(Vector2 impactPoint)
        {
            var impact = Instantiate(impactPrefab, impactPoint, Quaternion.identity);
            impact.SetActive(true);
        }
        public void InstantiateOnTransformPivot()
        {
            var impact = Instantiate(impactPrefab, transform.position, Quaternion.identity);
            impact.SetActive(true);
        }
    }
}