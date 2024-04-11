using System;
using System.Collections;
using UnityEngine;

public class LinearInterpolation : MonoBehaviour
{
    [SerializeField] AnimationCurve curve;

    public void StartTransformInterpolation(Vector3 initialPosition, Vector3 targetPosition, float totalTime, Action endAction = null)
    {
        StartCoroutine(TransformInterpolation(initialPosition, targetPosition, totalTime, endAction));
    }
    public void StartRigidbodyInterpolation(Vector3 initialPosition, Vector3 targetPosition, float totalTime, Rigidbody2D rigid, bool interruptAtBeginOfNew, Action endAction = null)
    {
        if (interruptAtBeginOfNew)
            Interrupt();
        StartCoroutine(RigidbodyInterpolation(initialPosition, targetPosition, totalTime, rigid, endAction));
    }
    public void InterruptTransformInterpolation()
    {
        StopCoroutine(nameof(StartTransformInterpolation));
    }
    void Interrupt()
    {
        StopCoroutine(nameof(RigidbodyInterpolation));
    }
    private IEnumerator TransformInterpolation(Vector3 initialPosition, Vector3 targetPosition, float totalTime, Action endAction = null)
    {
        bool targetReached = false;
        float elapsedTime = 0;
        while (!targetReached)
        {
            if (curve != null)
                transform.position = Vector3.Lerp(initialPosition, targetPosition, curve.Evaluate(elapsedTime / totalTime));
            else
                transform.position = Vector3.Lerp(initialPosition, targetPosition, elapsedTime / totalTime);
            yield return new WaitForEndOfFrame();
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= totalTime)
            {
                elapsedTime = 0;
                targetReached = !targetReached;
                yield return new WaitForSeconds(.1f);
            }
        }
        endAction?.Invoke();
    }
    private IEnumerator RigidbodyInterpolation(Vector3 initialPosition, Vector3 targetPosition, float totalTime, Rigidbody2D rigid, Action endAction = null)
    {
        bool targetReached = false;
        float elapsedTime = 0;
        Vector3 point;
        while (!targetReached)
        {
            if (curve != null)
                point = Vector3.Lerp(initialPosition, targetPosition, curve.Evaluate(elapsedTime / totalTime));
            else
                point = Vector3.Lerp(initialPosition, targetPosition, elapsedTime / totalTime);

            rigid.MovePosition(point);
            yield return new WaitForEndOfFrame();
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= totalTime)
            {
                elapsedTime = 0;
                targetReached = !targetReached;
            }
        }
        endAction?.Invoke();
    }
}