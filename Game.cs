using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class Game : MonoBehaviour
{
    public static Game game;

    public float Money;
    public int BlockA;
    public int MaxBlocksUpgradeLevel = 1;
    public int BoostMoneyUpgradeLevel = 1;
    public int MaxBlocks = 10;
    public float BoostMoney = 1;

    public TextMeshProUGUI MoneyText;
    public TextMeshProUGUI MaxText;

    public float openDuration = 0.25f;
    public float closeDuration = 0.2f;
    public Ease openEase = Ease.OutBack;
    public Ease closeEase = Ease.InBack;
    public float hiddenScale = 0.85f;

    private readonly Dictionary<GameObject, bool> isAnimating = new Dictionary<GameObject, bool>();

    public void Open(GameObject panel)
    {
        if (panel == null) return;

        if (!isAnimating.ContainsKey(panel))
            isAnimating.Add(panel, false);

        if (isAnimating[panel]) return;
        if (panel.activeSelf) return;

        RectTransform rt = panel.GetComponent<RectTransform>();
        if (rt == null) return;

        isAnimating[panel] = true;

        panel.SetActive(true);
        rt.DOKill();

        rt.localScale = Vector3.one * hiddenScale;

        rt.DOScale(1f, openDuration)
            .SetEase(openEase)
            .OnComplete(() =>
            {
                isAnimating[panel] = false;
            })
            .OnKill(() =>
            {
                isAnimating[panel] = false;
            });
    }

    public void Close(GameObject panel)
    {
        if (panel == null) return;

        if (!isAnimating.ContainsKey(panel))
            isAnimating.Add(panel, false);

        if (isAnimating[panel]) return;
        if (!panel.activeSelf) return;

        RectTransform rt = panel.GetComponent<RectTransform>();
        if (rt == null) return;

        isAnimating[panel] = true;

        rt.DOKill();

        rt.DOScale(hiddenScale, closeDuration)
            .SetEase(closeEase)
            .OnComplete(() =>
            {
                panel.SetActive(false);
                isAnimating[panel] = false;
            })
            .OnKill(() =>
            {
                isAnimating[panel] = false;
            });
    }

    public void AddMoney(float moneyAdd)
    {
        Money += moneyAdd;
        UpdateUi();
    }

    public void UpdateUi()
    {
        MoneyText.text = "$" + Mathf.RoundToInt(Money).ToString();
        MaxText.text = BlockA + "/" + MaxBlocks;
    }

    private void Awake()
    {
        game = this;
        DontDestroyOnLoad(gameObject);
        UpdateUi();
    }
}