using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Playmex.Cloth;
using Playmex.UI;
using UnityEngine;
using UnityEngine.Purchasing;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private Transform _productsContainer;
    [SerializeField] private ProductCard _productCardPrefab;
    private List<ProductData> _productDatas = new List<ProductData>();
    private readonly Dictionary<string, ProductCard> _cardsByKey = new();
    [SerializeField] private Fortune _fortune;

    [SerializeField] private ClothManager _clothHandler;
    [SerializeField] private UIHandler _uiHandler;


    void Awake()
    {
        _clothHandler = FindFirstObjectByType<ClothManager>();
        _uiHandler = FindFirstObjectByType<UIHandler>();
    }



    private void Start()
    {
        _productDatas = Resources.LoadAll<ProductData>("Shop")
            .OrderBy(p => p.ChipsReward == 0)
            .ThenBy(p => p.ChipsReward)
            .ToList();

        _productDatas.ForEach(product =>
        {
            var card = Instantiate(_productCardPrefab, _productsContainer.transform);
            _cardsByKey[product.Key] = card; // <-- важно!

            card.Init(product, () => OnClickByProduct(product));

            if (product.PriceType == PriceType.USD)
            {
                string label;

                var iap = IAPCatalogManager.Instance;
                if (iap != null && iap.TryGetStorePriceLabel(product.Key, out var storeLabel))
                {
                    label = storeLabel; // реальная локализованная цена
                }
                else if (product.Price > 0f)
                {
                    label = $"${product.Price:0.##}"; // фолбэк из ScriptableObject, только если он не 0
                }
                else
                {
                    label = "…"; // плейсхолдер, пока цена не подтянулась
                }

                card.SetPriceText(label);
            }

        });

    }




    private void OnEnable()
    {
        var iap = IAPCatalogManager.Instance;
        if (iap == null) return;

        iap.AddProductsReadyListener(HandleProductsReady, invokeIfReady: true);

        EnableBets(false);
    }




    private void EnableBets(bool enable)
    {
        _clothHandler.betsEnabled = enable;
        _uiHandler.ShowChips(enable);
        _uiHandler.EnableButtons(enable);
    }



    private void OnDisable()
    {
        var iap = IAPCatalogManager.Instance;
        if (iap != null) iap.OnProductsReady -= HandleProductsReady;

        Sequence sequence = DOTween.Sequence();
        sequence
            .Append(transform.DOLocalMoveY(-20, 0))
            .Append(transform.DOLocalMoveY(0, .2f).SetEase(Ease.OutSine))
            .OnComplete(() =>
            {
                EnableBets(!Playmex.GameLoop.GameManager.isGameStarted);
            });
    }


    private void HandleProductsReady(List<Product> products)
    {
        foreach (var p in products)
        {
            string pid = p.definition.id;
            if (_cardsByKey.TryGetValue(pid, out var card))
            {
                card.SetPriceText(p.metadata.localizedPriceString);
            }
        }
    }


    private void OnClickByProduct(ProductData productData)
    {
        if (productData.PriceType == PriceType.AD)
        {
            AdManager adManager = FindFirstObjectByType<AdManager>();

            if (adManager != null)
            {
                adManager.ShowRewardedAd(() =>
                {
                    _fortune.gameObject.SetActive(true);
                    print($"<color=green></color>");
                });
            }
        }
        else if (productData.PriceType == PriceType.USD)
        {
            IAPCatalogManager.Instance.Buy(productData.Key);
        }
    }


    public void OnExit()
    {
        Destroy(gameObject);
    }
}
