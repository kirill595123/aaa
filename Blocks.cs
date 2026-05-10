using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Blocks : MonoBehaviour
{
    public List<BlockData> BlocksList = new List<BlockData>();
    public GameObject BlockPrefab;

    public GameObject WindowNewBlock;
    public GameObject WindowLastBlock;
    public TextMeshProUGUI NameTextNewBlock;
    public Image NewBlockImage;

    public int MaxNewId;
    public int LastBlockId;

    public BlockData GetBlock(int Id)
    {
        foreach (var block in BlocksList)
        {
            if (block.id == Id)
            {
                return block;
            }
        }
        return null;
    }

    public GameObject NewBlock(BlockData BlockData, Vector2? Pos = null)
    {
        if (Game.game.BlockA >= Game.game.MaxBlocks) return null;

        GameObject clone = Instantiate(BlockPrefab);
        Block newBlock = clone.GetComponent<Block>();
        newBlock.BlockData = BlockData;

        if (Pos == null)
        {
            Vector3 screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Mathf.Abs(Camera.main.transform.position.z)));
            clone.transform.position = new Vector2(Random.Range(-screenBounds.x + 1f, screenBounds.x - 1f), Random.Range(-screenBounds.y + 1f, screenBounds.y - 1f));
        }
        else
        {
            clone.transform.position = Pos.Value;
        }

        if (MaxNewId < BlockData.id)
        {
            MaxNewId = BlockData.id;
            VisibleNewBlockWindow(BlockData);
        }

        Vector3 targetScale = clone.transform.localScale;
        clone.transform.localScale = Vector3.zero;

        clone.transform.DOKill();
        clone.transform.DOScale(targetScale, 0.25f).SetEase(Ease.OutBack);
        Game.game.BlockA ++;
        Game.game.UpdateUi();

        if (BlockData.id >= LastBlockId)
        {
            Game.game.Open(WindowLastBlock);
        }

        return clone;
    }

    public void VisibleNewBlockWindow(BlockData blockData)
    {
        Game.game.Open(WindowNewBlock);
        NameTextNewBlock.text = blockData.NameBlock;
        NewBlockImage.sprite = blockData.Sprite;
    }
}