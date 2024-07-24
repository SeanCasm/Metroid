using MetroidDX.Events;
using MetroidDX.Player;
using MetroidDX.Player.Weapon;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    [RequireComponent(typeof(LinearInterpolation))]
    public class Liquid : GroundElement, Ix, IVisibleObject
    {
        [SerializeField] bool waves;
        [SerializeField, Range(0, .16f)] float distance = .03f;
        [SerializeField, Range(0, 10)] float time = .5f;
        [SerializeField] GameObject liquidSplash;
        [SerializeField] AudioSource splashAudioSource, liquidAudioSource;
        private LinearInterpolation linearInerpolation;
        protected bool playerInside;

        public bool IsVisible { get; set; }

        protected void Start()
        {
            if (waves)
            {
                linearInerpolation = GetComponent<LinearInterpolation>();
                StartWaves();
            }
        }
        protected void OnEnable()
        {
            PlayerEvents.current.OnGravitySelected += PlayerUsingGravity;
        }
        protected void OnDisable()
        {
            PlayerEvents.current.OnGravitySelected -= PlayerUsingGravity;
        }
        private void StartWaves()
        {
            Vector2 initial = transform.position;
            Vector2 target = transform.position + Vector3.down * distance;
            linearInerpolation.StartTransformInterpolation(initial, target, time, InterpolationCompleted);
        }
        protected void OnTriggerEnter2D(Collider2D col)
        {
            if (col.TryGetComponent(out Projectil weapon))
            {
                ApplySlow(col.GetComponents<ISlowable>());
                if (Time.timeScale > 0)
                {
                    CreateSplashIn(col);
                }
            }
            else if (col.CompareTag(Utilities.playerTag))
            {
                playerInside = true;
                var playerSkin = col.GetComponentInParent<SkinSwapper>();
                if (Time.timeScale > 0)
                {
                    CreateSplashIn(col);
                }

                var playerBubbles = col.GetComponent<UnderwaterBubbles>();
                playerBubbles.StartBreathe();

                if (playerSkin.IsUsingGravity)
                    return;

                ApplySlow(col.GetComponentsInParent<ISlowable>());
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
                ApplySlow(col.GetComponentsInParent<ISlowable>());
                CreateSplashIn(col);
            }
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.TryGetComponent(out Projectil weapon))
            {
                var slowableComponents = col.GetComponents<ISlowable>();
                RevokeSlow(slowableComponents);
                if (weapon.gameObject.activeSelf)
                    CreateSplashOut(col);
            }
            if (col.CompareTag(Utilities.playerTag))
            {
                var slowableComponents = col.GetComponentsInParent<ISlowable>();
                var playerBubbles = col.GetComponent<UnderwaterBubbles>();
                playerBubbles.StopBreathe();
                RevokeSlow(slowableComponents);
                playerInside = false;
                if (Time.timeScale > 0)
                {
                    CreateSplashOut(col);
                }
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
                var slowableComponents = col.GetComponentsInParent<ISlowable>();
                RevokeSlow(slowableComponents);
                CreateSplashOut(col);
            }
        }
        void CreateSplashOut(Collider2D collider2D)
        {
            if (!IsVisible)
                return;
            float y = liquidSplash.transform.position.y;
            splashAudioSource.Play();
            InstantiateSplash(collider2D.transform.position.x, y);
        }
        void CreateSplashIn(Collider2D collider2D)
        {
            if (!IsVisible)
                return;
            float yVelocity = collider2D.attachedRigidbody.velocity.y;
            if (yVelocity <= -1f)
            {
                splashAudioSource.Play();
                InstantiateSplash(collider2D.transform.position.x, liquidSplash.transform.position.y);
            }
        }
        void InstantiateSplash(float xPosition, float yPosition)
        {
            Vector2 position = new(xPosition, yPosition);
            var splash = Instantiate(liquidSplash, position, Quaternion.identity, null);
            splash.SetActive(true);
        }
        private void PlayerUsingGravity(bool isUsing, ISlowable[] coll)
        {
            if (playerInside)
                if (isUsing)
                    RevokeSlow(coll);
                else
                    ApplySlow(coll);
        }
        protected void RevokeSlow(ISlowable[] col)
        {
            slowData.RevokeSlow(col);
        }
        protected void ApplySlow(ISlowable[] col)
        {
            slowData.ApplySlow(col);
        }

        public void InterpolationCompleted()
        {
            Vector2 initial = transform.position;
            Vector2 target = transform.position + Vector3.up * distance;
            linearInerpolation.StartTransformInterpolation(initial, target, time, StartWaves);
        }
        protected void OnBecameVisible()
        {
            IsVisible = true;
            liquidAudioSource.mute = false;
        }
        protected void OnBecameInvisible()
        {
            IsVisible = false;
            liquidAudioSource.mute = true;
        }
    }
}
