using UnityEngine;

[CreateAssetMenu(menuName = "GameD/Block")]
public class BlockData : ScriptableObject
{
    public Sprite Sprite;
    public int MoneyClick;
    public int id;
    public int Price;
    public string NameBlock;
}