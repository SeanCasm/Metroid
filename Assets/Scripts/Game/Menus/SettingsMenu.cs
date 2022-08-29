using MetroidDX.Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public static SettingsMenu instance;
    [SerializeField] GameObject slotsMenu;
    private Pause pauseRef;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }
    public void Back()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            gameObject.GetChild(0).SetActive(false);
            slotsMenu.SetActive(true);
        }
        else
        {
            if (pauseRef == null)
                pauseRef = GameObject.FindObjectOfType<Pause>();
            pauseRef.gameObject.GetChild(0).SetActive(true);
            gameObject.GetChild(0).SetActive(false);
        }
    }
}