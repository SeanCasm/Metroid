using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class LuminisAI : EnemyBase<PlayerDetector>
    {
        [SerializeField] float distance = .02f;
        [SerializeField] float movementTime = .5f;
        [SerializeField] float lightIntensity = .15f;
        [SerializeField] MovementPattern movementPattern = MovementPattern.DownTop;
        [SerializeField] AnimationCurve animationCurve;
        [SerializeField] SpriteRenderer scenarioBlackscreen;
        bool isGoingBackwards = false;
        float elapsedTime;
        Vector2 startPosition, endPosition, currentTarget, currentStarPosition;
        private void Start()
        {
            startPosition = transform.position;
            endPosition = SetTargetByMovementPattern(movementPattern);
            currentTarget = endPosition;
            currentStarPosition = startPosition;
        }
        private void Update()
        {
            Vector2 newPosition = UpdatePosition(currentStarPosition, currentTarget, elapsedTime);
            transform.position = newPosition;
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= movementTime)
            {
                isGoingBackwards = !isGoingBackwards;
                elapsedTime = 0;
                if (isGoingBackwards)
                {
                    currentTarget = startPosition;
                    currentStarPosition = endPosition;
                }
                else
                {
                    currentTarget = endPosition;
                    currentStarPosition = startPosition;
                }
            }
        }
        Vector2 SetTargetByMovementPattern(MovementPattern movementPattern)
        {
            Vector2 target = transform.position;
            switch (movementPattern)
            {
                case MovementPattern.DownTop:
                    target = startPosition + Vector2.down * distance;
                    break;
                case MovementPattern.TopDown:
                    target = startPosition + Vector2.up * distance;
                    break;
                case MovementPattern.LeftRight:
                    target = startPosition + Vector2.right * distance;
                    break;
                case MovementPattern.RightLeft:
                    target = startPosition + Vector2.left * distance;
                    break;

            }
            return target;
        }
        Vector2 UpdatePosition(Vector2 initialPosition, Vector2 currentTarget, float elapsedTime)
        {
            return Vector2.Lerp(initialPosition, currentTarget, animationCurve.Evaluate(elapsedTime / movementTime));
        }
        public void OnDeath()
        {
            if (scenarioBlackscreen != null)
            {
                float alpha = Mathf.Clamp(scenarioBlackscreen.color.a + lightIntensity, 0, .8f);
                scenarioBlackscreen.color = new Color(0, 0, 0, alpha);
            }
        }
        public enum MovementPattern
        {
            DownTop, TopDown, LeftRight, RightLeft
        }
    }
}
