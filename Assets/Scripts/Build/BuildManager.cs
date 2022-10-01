using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    [SerializeField] GameObject gamepad;

    private void Awake()
    {
#if UNITY_ANDROID
        Instantiate(gamepad);
#endif
    }
}
