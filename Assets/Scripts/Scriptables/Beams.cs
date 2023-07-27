using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player.Weapon;
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "new Beams", menuName = "ScriptableObjects/Beams")]
public class Beams : ScriptableObject
{
    public GameObject bomb, chargingLoad;
    public GameObject[] limitedAmmo;
    public List<GameObject> beams = new List<GameObject>();
    private Dictionary<int, GameObject> beamsDictionary = new Dictionary<int, GameObject>();
    public GameObject GetAmmoPrefab(int id)
    {
        if (beamsDictionary.Count == 0)
            beamsDictionary = beams.ToDictionary(item => item.GetComponent<Weapon>().ID, x => x);

        return beamsDictionary[id];
    }
}