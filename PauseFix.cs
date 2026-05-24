using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseFix : MonoBehaviour
{
    [SerializeField] private GameObject panelPause;

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (panelPause != null)
            panelPause.SetActive(false);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (panelPause != null)
            panelPause.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void Resume()
    {
        isPaused = false;

        if (panelPause != null)
            panelPause.SetActive(false);

        Time.timeScale = 1f;
    }

    public void SaveGame()
    {
        PlayerController player = FindObjectOfType<PlayerController>();

        if (player != null)
        {
            Vector3 pos = player.transform.position;

            PlayerPrefs.SetFloat("PlayerPosX", pos.x);
            PlayerPrefs.SetFloat("PlayerPosY", pos.y);
        }

        EconomyManager economy = FindObjectOfType<EconomyManager>();

        if (economy != null)
        {
            PlayerPrefs.SetInt("SavedGold", economy.GetCurrentGold());
        }

        PlayerPrefs.SetString("SavedScene", SceneManager.GetActiveScene().name);

        PlayerPrefs.SetInt("HasSave", 1);

        PlayerPrefs.Save();

        Debug.Log("GAME SAVED");
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;

        Debug.Log("Keluar Game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}