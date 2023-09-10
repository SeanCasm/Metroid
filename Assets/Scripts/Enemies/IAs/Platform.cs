using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Platform : MonoBehaviour
    {
        [SerializeField] protected float speed;
        private PlatformComplement platform;
        private Rigidbody2D rb;
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            platform = GetComponent<PlatformComplement>();
            platform.Init(speed);
        }

        void Update()
        {
            platform.CheckUpdate();
        }
        private void FixedUpdate()
        {
            rb.velocity = platform.GetVelocity;
        }
    }
}
