using UnityEngine;

public class Merge : MonoBehaviour
{
    public GameObject BlockPrefab;
    public Blocks Blocks;
    public AudioSource MergeSound;

    public void TryMerge(Block block1, Block block2)
    {
        if (block1 == null || block2 == null) return;
        if (block1.BlockData == null || block2.BlockData == null) return;

        if (block1.BlockData.id != block2.BlockData.id)
            return;

        if (block1.BlockData.id >= Blocks.LastBlockId)
        {
            Game.game.AddMoney(100000);
        }

        int newId = block1.BlockData.id + 1;
        BlockData newData = Blocks.GetBlock(newId);
        if (newData == null)
            return;

        Vector2 spawnPos = (block1.transform.position + block2.transform.position) / 2f;

        Destroy(block1.gameObject);
        Destroy(block2.gameObject);
        Game.game.BlockA -= 2;

        if (MergeSound != null)
            MergeSound.Play();

        Blocks.NewBlock(newData, spawnPos);
    }
}