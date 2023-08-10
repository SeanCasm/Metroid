using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstSelect : MonoBehaviour
{
    private void OnEnable()
    {
        StartCoroutine("SetFirst");
    }
    private IEnumerator SetFirst()
    {
        yield return new WaitForSecondsRealtime(.1f);
        EventSystem.current.SetSelectedGameObject(gameObject);
    }
}