using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panelMenu;
    public GameObject panelSetting;
    public GameObject panelExit;

    [Header("Text")]
    public TMP_Text titleText;
    public TMP_Text versiText;

    [Header("Audio")]
    public Slider volumeSlider;
    public AudioSource audioSource;

    [Header("Game Setting")]
    public string sceneName = "Scene1";

    void Start()
    {
        Time.timeScale = 1f;

        panelMenu.SetActive(true);
        panelSetting.SetActive(false);

        if (panelExit != null)
            panelExit.SetActive(false);

        if (titleText != null)
            titleText.gameObject.SetActive(true);

        if (versiText != null)
            versiText.gameObject.SetActive(true);

        if (volumeSlider != null && audioSource != null)
        {
            volumeSlider.value = audioSource.volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void NewGame()
    {
        PlayerPrefs.DeleteKey("PlayerPosX");
        PlayerPrefs.DeleteKey("PlayerPosY");
        PlayerPrefs.DeleteKey("SavedGold");
        PlayerPrefs.DeleteKey("SavedScene");
        PlayerPrefs.DeleteKey("HasSave");

        PlayerPrefs.Save();

        SceneManager.LoadScene(sceneName);
    }

    public void ContinueGame()
    {
        if (PlayerPrefs.GetInt("HasSave", 0) == 0)
        {
            Debug.Log("Tidak ada save");
            return;
        }

        string savedScene = PlayerPrefs.GetString("SavedScene", sceneName);

        SceneManager.LoadScene(savedScene);
    }

    private IEnumerator LoadSavedGame(string savedScene)
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(savedScene);

        while (!load.isDone)
        {
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        PlayerController player = FindObjectOfType<PlayerController>();

        if (player != null)
        {
            float x = PlayerPrefs.GetFloat("PlayerPosX", 0f);
            float y = PlayerPrefs.GetFloat("PlayerPosY", 0f);

            player.transform.position = new Vector3(x, y, 0f);

            Debug.Log("PLAYER POSITION LOADED");
        }
        else
        {
            Debug.Log("PLAYER TIDAK DITEMUKAN");
        }

        EconomyManager economy = FindObjectOfType<EconomyManager>();

        if (economy != null)
        {
            int gold = PlayerPrefs.GetInt("SavedGold", 0);

            economy.SetGold(gold);

            Debug.Log("GOLD LOADED: " + gold);
        }
        else
        {
            Debug.Log("ECONOMY TIDAK DITEMUKAN");
        }

        Debug.Log("SAVE LOADED");
    }

    public void OpenExitPanel()
    {
        if (panelExit != null)
            panelExit.SetActive(true);
    }

    public void CloseExitPanel()
    {
        if (panelExit != null)
            panelExit.SetActive(false);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OpenSetting()
    {
        panelMenu.SetActive(false);
        panelSetting.SetActive(true);

        if (titleText != null)
            titleText.gameObject.SetActive(false);

        if (versiText != null)
            versiText.gameObject.SetActive(false);
    }

    public void CloseSetting()
    {
        panelMenu.SetActive(true);
        panelSetting.SetActive(false);

        if (titleText != null)
            titleText.gameObject.SetActive(true);

        if (versiText != null)
            versiText.gameObject.SetActive(true);
    }

    public void SetVolume(float value)
    {
        if (audioSource != null)
            audioSource.volume = value;
    }
}