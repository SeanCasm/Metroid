using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
public class TimeCounter : MonoBehaviour
{
    public static TimeCounter instance;
    [SerializeField] TMPro.TextMeshProUGUI textMesh;
    public float time { get; set; }
    private int ss, min, hr, dec;
    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        GameEvents.instance.onGameStart += StartCounter;
    }
    private void OnDisable()
    {
        GameEvents.instance.onGameStart -= StartCounter;
        ResetTime();
    }

    private void ResetTime()
    {
        time = 0;
    }
    public void StartCounter()
    {
        textMesh.gameObject.SetActive(false);
        StartCoroutine(nameof(Counter));
    }
    public void PauseTimer()
    {
        StopCoroutine(nameof(Counter));
        textMesh.gameObject.SetActive(true);
        textMesh.text = TimeArrayIntToString();
    }
    IEnumerator Counter()
    {
        while (true)
        {
            time += Time.deltaTime;
            yield return null;
        }
    }
    public string TimeArrayIntToString()
    {
        SetTimeValues();
        return $"{hr.ToString("00")}:{min.ToString("00")}:{ss.ToString("00")}.{dec.ToString("00")}";
    }
    private void SetTimeValues()
    {
        int opt = (int)(time / 60);
        ss = (int)(time % 60);
        hr = (int)(opt / 60);
        min = (int)(opt % 60);
        dec = int.Parse(time.ToString().Split(',')[1].Substring(0, 2));
    }

}
