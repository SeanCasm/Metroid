using UnityEngine;

namespace PathCreation.Examples
{
    // Moves along a path at constant speed.
    // Depending on the end of path instruction, will either loop, reverse, or stop at the end of the path.
    public class PathFollower : MonoBehaviour
    {
        public PathCreator pathCreator;
        public EndOfPathInstruction endOfPathInstruction;
        public float speed = 5;
        [SerializeField] bool rotateAroundPath;
        private Vector3 currentPosition;
        private Vector3 lastPosition;
        private Vector3 nextPosition;
        public float anglenextpos { get; private set; }
        public bool Pause { get; set; }
        public float DistanceTravelled { get; private set; }
        public void Stop()
        {
            DistanceTravelled = 0;
            Pause = true;
        }
        public void Continue()
        {
            Pause = false;
        }
        void Update()
        {
            if (pathCreator != null && !Pause)
            {
                DistanceTravelled += speed * Time.deltaTime;
                transform.position = pathCreator.path.GetPointAtDistance(DistanceTravelled, endOfPathInstruction);
                if (rotateAroundPath)//transform.rotation = pathCreator.path.GetRotationAtDistance(distanceTravelled, endOfPathInstruction);
                {
                    //transform.rotation = pathCreator.path.GetRotationAtDistance(distanceTravelled, endOfPathInstruction);
                    currentPosition = transform.position;
                    if (currentPosition != lastPosition)
                    {
                        nextPosition.x = (currentPosition.x * 2) - lastPosition.x;
                        nextPosition.y = (currentPosition.y * 2) - lastPosition.y;
                        Vector3 direction = nextPosition - transform.position;
                        anglenextpos = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                        transform.rotation = Quaternion.Euler(0f, 0f, anglenextpos + 90 + 70);
                    }
                    lastPosition = currentPosition;
                }
            }
        }
    }
}