using System.Collections;
using MetroidDX.Data;
using MetroidDX.Scriptables;
using UnityEngine;
public class TimeCounter : MonoBehaviour, IDataLoader
{
    [SerializeField] TMPro.TextMeshProUGUI textMesh;
    public static float time { get; set; }
    private void ResetTime()
    {
        time = 0;
    }
    public void UpdateCounter(bool pause)
    {
        if (pause)
        {
            StopCoroutine(nameof(Counter));
            textMesh.text = "Time: " + TimeArrayIntToString(time);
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
    public static string TimeArrayIntToString()
    {
        (int hr, int min, int ss, int dec) = SetTimeValues(time);
        return $"{hr:00}:{min:00}:{ss:00}.{dec:00}";
    }
    public static string TimeArrayIntToString(float time)
    {
        int opt = (int)(time / 60);
        int ss, min, hr, dec = 0;
        hr = (int)(opt / 60);
        min = (int)(opt % 60);
        ss = (int)(time % 60);
        if (ss >= 1)
            dec = int.Parse(time.ToString().Split(',')[1][..2]);
        return $"{hr:00}:{min:00}:{ss:00}.{dec:00}";
    }
    private static (int, int, int, int) SetTimeValues(float time)
    {
        int opt = (int)(time / 60);
        int hr = (int)(opt / 60);
        int min = (int)(opt % 60);
        int ss = (int)(time % 60);
        int dec = 0;
        if (ss >= 1)
            dec = int.Parse(time.ToString().Split(',')[1][..2]);

        return (hr, min, ss, dec);
    }

    public void LoadDefaultData(BaseData baseData)
    {
        time = 0;
    }

    public void LoadFromSaveFileData(PersistentData data)
    {
        time = data.time;
    }
}