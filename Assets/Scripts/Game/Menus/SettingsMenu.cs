using MetroidDX.Game.UI;
using MetroidDX.GameInput;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public static SettingsMenu instance;
    private Pause pauseRef;
    private void Awake()
    {
        if (instance == null || (instance != null && SceneManager.GetActiveScene().buildIndex == 0))
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Enable()
    {
        gameObject.GetChild(0).SetActive(true);
    }
    public void Back()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            gameObject.GetChild(0).SetActive(false);
            MainMenu.current.Enable();
        }
        else
        {
            if (pauseRef == null)
                pauseRef = GameObject.FindObjectOfType<Pause>();
            pauseRef.gameObject.GetChild(0).SetActive(true);
            gameObject.GetChild(0).SetActive(false);
            PauseInput.instance.Enable();
        }
    }
}