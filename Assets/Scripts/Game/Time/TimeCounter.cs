using System.Collections;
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
    private void ResetTime()
    {
        time = 0;
    }
    public void UpdateCounter(bool pause)
    {
        if (pause)
        {
            StopCoroutine(nameof(Counter));
            textMesh.text = "Time: " + TimeArrayIntToString();
        }
        else
        {
            StartCoroutine(nameof(Counter));
        }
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
        return $"{hr:00}:{min:00}:{ss:00}.{dec:00}";
    }
    private void SetTimeValues()
    {
        int opt = (int)(time / 60);
        hr = (int)(opt / 60);
        min = (int)(opt % 60);
        ss = (int)(time % 60);
        if (ss >= 1)
            dec = int.Parse(time.ToString().Split(',')[1][..2]);
    }
}