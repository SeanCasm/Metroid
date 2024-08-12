using System.Collections;
using UnityEngine;

namespace MetroidDX.Player
{
    public class PlayerRunningController : MonoBehaviour
    {
        [SerializeField] float timeForRunning = 1.3f;
        [SerializeField] float timeForStopRunning = .25f;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip speedStart, speedLoop, speedExecuted;
        [SerializeField] Shinespark shinespark;
        private RunningState runningState = RunningState.Default;
        public bool IsRunning => runningState == RunningState.Running;
        public bool IsSpeedBoosterActivated => runningState == RunningState.SpeedBooster;
        Coroutine speed;
        void StartSpeed()
        {
            audioSource.loop = false;
            audioSource.clip = speedStart;
            audioSource.Play();
        }
        public void StartRunning()
        {
            runningState = RunningState.Running;
        }
        public void ResetTimer()
        {
        }
        public void SetRunningState(float speed, float regularSpeed, float speedBooster, bool isSlowApplied, Animator animator)
        {
            if (audioSource.isPlaying && speed <= regularSpeed && !shinespark.IsCharged)
                Stop();

            if (speed <= regularSpeed)
            {
                shinespark.SpeedBoosterCancel();
                runningState = RunningState.Default;
                if (!isSlowApplied)
                    animator.SetFloat(AnimatorHashes.Param_AnimSpeed, 1);
            }
            else if (speed > regularSpeed && speed < speedBooster)
            {
                shinespark.SpeedBoosterCancel();
                runningState = RunningState.Running;
                if (!isSlowApplied)
                    animator.SetFloat(AnimatorHashes.Param_AnimSpeed, 1.25f);
            }
            else if (speed >= speedBooster && !isSlowApplied)
            {
                StartSpeedSecuence();
                runningState = RunningState.SpeedBooster;
                shinespark.SparkState = ShinesparkState.SpeedBooster;
                animator.SetFloat(AnimatorHashes.Param_AnimSpeed, 1.7f);
            }
        }
        public void Stop()
        {
            if (speed != null)
                StopCoroutine(speed);
            speed = null;
            audioSource.loop = false;
            audioSource.clip = null;
            audioSource.Stop();
        }
        public void StartSpeedSecuence()
        {
            if (IsSpeedBoosterActivated)
                return;
            if (speed != null)
                return;
            speed = StartCoroutine(SpeedSecuence());
        }
        IEnumerator SpeedSecuence()
        {
            StartSpeed();
            yield return new WaitUntil(() => !audioSource.isPlaying);
            StartLoop();
        }
        public void StartLoop()
        {
            audioSource.clip = speedLoop;
            audioSource.loop = true;
            audioSource.Play();
        }
        public void StartExecution()
        {
            audioSource.loop = false;
            audioSource.clip = speedExecuted;
            audioSource.Play();
        }
        public enum RunningState
        {
            Default, Running, SpeedBooster
        }
    }
}