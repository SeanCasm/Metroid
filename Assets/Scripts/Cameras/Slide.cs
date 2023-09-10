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
            //determines if target is upper or lower than current camera position
            if (target.y - .5f < transform.position.y)
                target = new Vector3(target.x, transform.position.y, -10);
            else
                target = new Vector3(transform.position.x, target.y, -10);

            float speed = slideAmount / time;
            float curTime = 0;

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
