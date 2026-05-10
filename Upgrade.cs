using TMPro;
using UnityEngine;

public class Upgrade : MonoBehaviour
{
    public TextMeshProUGUI Price1;
    public TextMeshProUGUI Price2;
    public TextMeshProUGUI LevelText1;
    public TextMeshProUGUI LevelText2;
    public AudioSource UpgradeSound;

    private void Start()
    {
        UpdateTexts();
    }

    public void UpgradeNew(string Type)
    {

        if (Type == "MaxBlocks")
        {
            float price = 1000 * Mathf.Ceil(Game.game.MaxBlocksUpgradeLevel / 2f);

            if (Game.game.Money >= price)
            {
                UpgradeSound.Play();
                Game.game.AddMoney(-price);
                Game.game.MaxBlocksUpgradeLevel++;
                Game.game.MaxBlocks = 10 + Game.game.MaxBlocksUpgradeLevel;
                Game.game.UpdateUi();
            }
        }

        else if (Type == "BoostMoney")
        {
            float price = 1000 * Mathf.Ceil(Game.game.BoostMoneyUpgradeLevel / 2f);

            if (Game.game.Money >= price)
            {
                UpgradeSound.Play();
                Game.game.AddMoney(-price);
                Game.game.BoostMoneyUpgradeLevel++;
                Game.game.BoostMoney = 1f + Game.game.BoostMoneyUpgradeLevel / 10f;
                Game.game.UpdateUi();
                Debug.Log(Game.game.BoostMoney);
            }
        }

        UpdateTexts();
    }

    void UpdateTexts()
    {
        Price1.text = ("$" + 1000 * Mathf.Ceil(Game.game.MaxBlocksUpgradeLevel / 2f)).ToString();
        Price2.text = ("$" + 1000 * Mathf.Ceil(Game.game.BoostMoneyUpgradeLevel / 2f)).ToString();
        LevelText1.text = "Lvl " + Game.game.MaxBlocksUpgradeLevel;
        LevelText2.text = "Lvl " + Game.game.BoostMoneyUpgradeLevel;
    }
}