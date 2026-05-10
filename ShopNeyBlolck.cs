using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopNeyBlolck : MonoBehaviour
{
    public Blocks blocks;
    public BlockData blockData;
    public int UpdateLvl = 1;
    public int CurID = 0;

    public Image image;
    public TextMeshProUGUI PriceText;

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        if (blocks.MaxNewId >= CurID + 3)
        {
            CurID++;
            UpdateLvl = 1;
            UpdateUI();
        }
    }

    public void BuyNewBlock()
    {
        if (Game.game.BlockA >= Game.game.MaxBlocks) return;

        if (Game.game.Money >= blockData.Price * UpdateLvl * 0.1f)
        {
            blockData = blocks.GetBlock(CurID);
            Game.game.AddMoney(-(blockData.Price * UpdateLvl * 0.1f));
            blocks.NewBlock(blockData, RndPos());
            UpdateLvl++;
            UpdateUI();
        }
    }

    public Vector2 RndPos()
    {
        float randomX = Random.Range(0.1f, 0.9f);
        float randomY = Random.Range(0.1f, 0.9f);

        Vector3 spawnPos = Camera.main.ViewportToWorldPoint(new Vector3(randomX, randomY, 0));
        spawnPos.z = 0;

        return spawnPos;
    }

    public void UpdateUI()
    {
        blockData = blocks.GetBlock(CurID);
        image.sprite = blockData.Sprite;
        PriceText.text = "$" + Mathf.RoundToInt(blockData.Price * UpdateLvl * 0.3f).ToString();
    }
}