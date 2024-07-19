using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemies;
using UnityEngine;

public class LegsAnimEvent : MonoBehaviour
{
    [SerializeField] Claw claw;
    [SerializeField] PlayerDetector playerDetector;
    [SerializeField] Transform shootpointFront1, shootpointFront2;
    [SerializeField] Transform shootpointBehind1, shootpointBehind2;

    public void ShootClawFront()
    {
        var playerDirection = playerDetector.PlayerDirection(shootpointFront1.position);
        InstantiateClaw(shootpointFront1.position, playerDirection);

        float y = Random.Range(-.5f, .5f);
        Vector2 newDirection = new(-1, y);
        InstantiateClaw(shootpointFront2.position, newDirection);
    }
    public void ShootClawBehind()
    {
        bool shoot = Random.Range(0, 4) == 3;
        if (shoot)
            ShootClawFront();
    }
    void InstantiateClaw(Vector2 origin, Vector2 direction)
    {
        var clawInstance1 = Instantiate(claw, origin, Quaternion.identity);
        clawInstance1.SetRotationAndApplyDirection(direction);
    }
}
