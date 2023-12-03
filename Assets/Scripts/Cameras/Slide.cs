using System;
using System.Collections;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Animations
{
    public class Slide : MonoBehaviour
    {
        [SerializeField, Range(.25f, 2f)] float time = 1.5f;
        private Action callback;
        private void OnEnable()
        {
            GameEvents.instance.OnDoorEnter += OnDoorEnter;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnDoorEnter -= OnDoorEnter;
            callback = null;
        }
        private void OnDoorEnter(Vector3 target, Action callback, bool isHorizontal)
        {
            this.callback = callback;
            CurrentCamera.current.CamSlideStarted();
            if (isHorizontal)
                StartCoroutine(nameof(HorizontalSlide), target);
            else
                StartCoroutine(nameof(VerticalSlide), target);
        }
        IEnumerator HorizontalSlide(Vector3 target)
        {
            float elapsedTime = 0;
            target = new(target.x, target.y, -10);
            Vector3 start = transform.position;
            Vector3 aligned = new(start.x, target.y, target.z);
            //Align in Y axis
            while (elapsedTime < .35f)
            {
                transform.position = Vector3.Lerp(start, aligned, elapsedTime / .5f);
                yield return null;
                elapsedTime += Time.unscaledDeltaTime;
            }
            transform.position = aligned;
            elapsedTime = 0;

            //Slide
            while (elapsedTime < time)
            {
                transform.position = Vector3.Lerp(aligned, target, elapsedTime / time);
                yield return null;
                elapsedTime += Time.unscaledDeltaTime;
            }
            transform.position = target;
            SlideCompleted();
        }
        IEnumerator VerticalSlide(Vector3 target)
        {
            float elapsedTime = 0;
            target = new(target.x, target.y, -10);
            Vector3 start = transform.position;
            Vector3 aligned = new(target.x, start.y, target.z);
            //Align in X axis
            while (elapsedTime < .35f)
            {
                yield return null;
                transform.position = Vector3.Lerp(start, aligned, elapsedTime / .5f);
                elapsedTime += Time.unscaledDeltaTime;
            }
            transform.position = aligned;
            elapsedTime = 0;

            //Slide
            while (elapsedTime < time)
            {
                yield return null;
                transform.position = Vector3.Lerp(aligned, target, elapsedTime / time);
                elapsedTime += Time.unscaledDeltaTime;
            }
            transform.position = target;
            SlideCompleted();
        }
        void SlideCompleted()
        {
            CurrentCamera.current.CamSlideCompleted();
            this.callback();
        }
    }
}
