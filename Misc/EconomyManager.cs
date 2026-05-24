using TMPro;
using UnityEngine;

public class EconomyManager : Singleton<EconomyManager>
{
    private TMP_Text goldText;
    public int currentGold = 0;

    const string COIN_AMOUNT_TEXT = "Gold Amount Text";

    private void Start()
    {
        if (PlayerPrefs.GetInt("HasSave", 0) == 1)
        {
            currentGold = PlayerPrefs.GetInt("SavedGold", 0);
        }

        UpdateGoldTextReference();
        UpdateGoldDisplay();
    }

    private void UpdateGoldTextReference()
    {
        if (goldText == null)
        {
            GameObject textObject = GameObject.Find(COIN_AMOUNT_TEXT);

            if (textObject != null)
            {
                goldText = textObject.GetComponent<TMP_Text>();
            }
        }
    }

    private void UpdateGoldDisplay()
    {
        if (goldText != null)
        {
            goldText.text = currentGold.ToString("D3");
        }
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        UpdateGoldDisplay();
    }

    public void UpdateCurrentGold()
    {
        currentGold += 1;
        UpdateGoldDisplay();
    }

    public void ResetGold()
    {
        currentGold = 0;
        UpdateGoldDisplay();
    }

    public int GetCurrentGold()
    {
        return currentGold;
    }

    public void SetGold(int amount)
    {
        currentGold = amount;
        UpdateGoldDisplay();
    }
}