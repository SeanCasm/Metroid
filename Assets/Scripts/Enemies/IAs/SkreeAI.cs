using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.AI
{
    public class SkreeAI : EnemyBase<PlayerTriggerDetector>
    {
        [SerializeField] UnityEvent<bool> onAttack;
        [SerializeField] float hideSpeed = -.25f;
        SpriteRenderer spriteRenderer;
        bool isLookingForGround;
        private State currentState = State.Idle;
        private Vector3 target, firstPlayerPosition;
        private float spriteHeight;
        // Start is called before the first frame update
        new void Awake()
        {
            target = transform.position;
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteHeight = spriteRenderer.size.y / 2;
            base.Awake();
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += PlayerDetected;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= PlayerDetected;
        }
        private void PlayerDetected()
        {
            isLookingForGround = true;
            firstPlayerPosition = pDetect.GetPlayerTransformCenter();
            onAttack?.Invoke(false);
            currentState = State.Attack;
            myHealth.collideDamage *= 2;
            base.PlayAttackClip();
        }
        private void Update()
        {
            switch (currentState)
            {
                case State.Idle:
                    CurrentSpeed = 0;
                    break;
                case State.Attack:
                    if (isLookingForGround)
                    {
                        var rayHit = Physics2D.Raycast(firstPlayerPosition, Vector2.down, 2, Utilities.GetGroundLayerIndex());
                        if (rayHit.collider != null)
                        {
                            isLookingForGround = false;
                            target = new(firstPlayerPosition.x, rayHit.point.y);
                        }
                    }
                    CurrentSpeed = speed;
                    transform.position = Vector2.MoveTowards(transform.position, target, CurrentSpeed * Time.deltaTime);
                    if (Vector2.Distance(transform.position, target) <= .04f)
                    {
                        CurrentSpeed = 0;
                        currentState = State.Hide;
                        Invoke(nameof(Hide), .5f);
                    }
                    break;
                case State.Hide:
                    if (CurrentSpeed != 0)
                        transform.position = Vector2.MoveTowards(transform.position, target, CurrentSpeed * Time.deltaTime);
                    if (Vector2.Distance(transform.position, target) <= .01f)
                        Destroy(gameObject);
                    break;
            }
        }
        private void Hide()
        {
            CurrentSpeed = hideSpeed;
            target += Vector3.down * spriteHeight;
        }
        private void LateUpdate()
        {
            Anim.SetBool("EnemyDetected", currentState == State.Attack);
        }
        public enum State
        {
            Idle, Attack, Hide
        }
    }
}
