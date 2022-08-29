using UnityEngine;
namespace MetroidDX.Game.UI.Animations
{
    public class FadeAnimationCanvas : FadeAnimation
    {
        public static FadeAnimationCanvas instance;
        [SerializeField] bool startInSceneLoad;
        private new void Awake()
        {
            base.Awake();
            instance = this;
            if (startInSceneLoad)
                base.StartFadeOut();
        }
    }
}