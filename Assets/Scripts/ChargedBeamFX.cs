using System.Collections;
using UnityEngine;

public class ChargedBeamFX : MonoBehaviour
{
    [SerializeField] AudioClip clip, loopClip;
    [SerializeField] AudioSource audioSource;
    [SerializeField] GameObject start, loop;
    private void OnEnable()
    {
        audioSource.clip = clip;
        audioSource.Play();
        StartCoroutine(nameof(WaitForClip));
    }
    private void OnDisable()
    {
        audioSource.Stop();
        audioSource.loop = false;
        loop.SetActive(false);
        start.SetActive(true);
    }
    private IEnumerator WaitForClip()
    {
        yield return new WaitUntil(() => !audioSource.isPlaying);
        start.SetActive(false);
        audioSource.loop = true;
        audioSource.clip = loopClip;
        audioSource.Play();
        loop.SetActive(true);
    }
}