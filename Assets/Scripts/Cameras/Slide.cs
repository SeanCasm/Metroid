using System;
using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Animations
{
    public class Slide : MonoBehaviour
    {
        [SerializeField, Range(0, 2.6f)] float slideAmount = 2.56f;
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
        private void OnDoorEnter(Vector3 target, Action callback)
        {
            this.callback = callback;
            CurrentCamera.current.CamSlideStarted();

            StartCoroutine(nameof(HorizontalSlide), target);
        }
        IEnumerator HorizontalSlide(Vector3 target)
        {
            float speed = slideAmount / time;
            float curTime = 0;
            target = new(target.x, target.y, -10);
            while (curTime < time)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.unscaledDeltaTime);
                curTime += Time.unscaledDeltaTime;
                yield return null;
            }
            transform.position = target;
            CurrentCamera.current.CamSlideCompleted();
            this.callback();
        }
    }
}
