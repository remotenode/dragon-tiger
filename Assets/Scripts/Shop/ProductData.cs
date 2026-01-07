using UnityEngine;


[CreateAssetMenu(fileName = "ProductData", menuName = "Shop/New Product")]
public class ProductData : ScriptableObject
{
    public string Key => _key;
    public Sprite Icon => _icon;
    public PriceType PriceType => _priceType;
    public float Price => _price;
    public RewardType RewardType => _rewardType;
    public int ChipsReward => _chipsReward;
    public Sprite PriceIcon => _priceIcon;


    [SerializeField] private string _key;
    [SerializeField] private Sprite _icon;
    [SerializeField] private PriceType _priceType;
    [SerializeField] private float _price;
    [SerializeField] private RewardType _rewardType;
    [SerializeField] private int _chipsReward;
    [SerializeField] private Sprite _priceIcon;
}


public enum PriceType
{
    USD,
    AD
}

public enum RewardType
{
    CHIPS,
    FORTUNE
}