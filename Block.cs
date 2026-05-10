using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Block : MonoBehaviour
{
    public BlockData BlockData;

    private Vector3 mouseDownPosition;
    private bool isDragging;
    private Vector3 offset;
    private SpriteRenderer sr;
    private Vector2 StandartScale;

    private readonly List<Block> nearbyBlocks = new List<Block>();
    private const float DragThreshold = 0.2f;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (BlockData != null)
            sr.sprite = BlockData.Sprite;

        StandartScale = Vector2.one;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Block other = collision.GetComponentInParent<Block>();

        if (other != null && other != this && !nearbyBlocks.Contains(other))
        {
            nearbyBlocks.Add(other);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Block other = collision.GetComponentInParent<Block>();

        if (other != null)
        {
            nearbyBlocks.Remove(other);
        }
    }

    private void OnMouseDown()
    {
        transform.DOKill();
        transform.DOScale(StandartScale * 0.92f, 0.1f);

        mouseDownPosition = Input.mousePosition;
        isDragging = false;
        offset = transform.position - GetWorldPos();
    }

    private void OnMouseDrag()
    {
        if (!isDragging && Vector3.Distance(Input.mousePosition, mouseDownPosition) > DragThreshold)
        {
            isDragging = true;
        }

        if (isDragging)
        {
            transform.position = GetWorldPos() + offset;
        }
    }

    private void OnMouseUp()
    {
        if (!isDragging)
        {
            Game.game.AddMoney(BlockData.MoneyClick * Game.game.BoostMoney);
            transform.DOKill();
            transform.DOScale(StandartScale, 0.1f);
            return;
        }

        Block target = FindBestMergeTarget();

        if (target != null)
        {
            Merge merge = FindObjectOfType<Merge>();
            if (merge != null)
            {
                merge.TryMerge(this, target);
                return;
            }
        }

        transform.DOKill();
        transform.DOScale(StandartScale, 0.1f);
        isDragging = false;
    }

    private Block FindBestMergeTarget()
    {
        Block bestTarget = null;
        float bestDistance = float.MaxValue;

        for (int i = nearbyBlocks.Count - 1; i >= 0; i--)
        {
            Block candidate = nearbyBlocks[i];

            if (candidate == null || !candidate.isActiveAndEnabled || candidate == this)
            {
                nearbyBlocks.RemoveAt(i);
                continue;
            }

            if (candidate.BlockData == null || BlockData == null)
                continue;

            if (candidate.BlockData.id != BlockData.id)
                continue;

            float distance = Vector2.Distance(transform.position, candidate.transform.position);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestTarget = candidate;
            }
        }

        return bestTarget;
    }

    private Vector3 GetWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = Mathf.Abs(Camera.main.transform.position.z);
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
}