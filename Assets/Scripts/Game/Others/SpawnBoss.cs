using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemy;
using UnityEngine;
using MetroidDX.Data;
using MetroidDX.Game.Interactable;

public class SpawnBoss : MonoBehaviour
{
    [SerializeField] GameObject bossToSpawn;
    [SerializeField] List<Sensor> doors;
    [SerializeField] PathCreation.PathCreator ridleyPath;
    void Awake()
    {
        int id = bossToSpawn.GetComponent<Boss>().id;
        print(id);
        if (!GameSessionData.instance.CheckBossExistence(id))
        {

            GameObject boss = Instantiate(bossToSpawn, transform.position, Quaternion.identity);
            Boss bossComponent = boss.GetComponent<Boss>();

            foreach (Sensor s in doors)
            {
                bossComponent.roomDoors.Add(s);
            }
            if (id == 1 || id == 2)
            {
                PathCreation.Examples.PathFollower ridleyPathFollower = boss.GetComponent<PathCreation.Examples.PathFollower>();
                ridleyPathFollower.pathCreator = ridleyPath;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

}
