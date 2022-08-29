using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
namespace MetroidDX.Game.UI.Animations
{
    public class FadeAnimationWorld : FadeAnimation
    {
        public static FadeAnimationWorld instance;
        private new void Awake()
        {
            base.Awake();
            instance = this;
        }
    }
}
