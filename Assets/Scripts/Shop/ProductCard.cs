using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ProductCard : MonoBehaviour
{
    [SerializeField] private Image _iconField;

    [SerializeField] private GameObject _textWithIconBox;
    [SerializeField] private Image _priceIconField;
    [SerializeField] private TextMeshProUGUI _smallPriceField;

    [SerializeField] private TextMeshProUGUI _bigPriceField;



    private ProductData _productData;

    private Action _onClickCallback;


    public void Init(ProductData productData, Action onClickCallback)
    {
        _productData = productData;

        _iconField.sprite = productData.Icon;


        if (productData.PriceType == PriceType.USD)
        {
            _bigPriceField.text = $"${productData.Price}";
        }
        else
        {
            _smallPriceField.text = "Spin for";

            if (_productData.PriceIcon != null)
            {
                _priceIconField.sprite = productData.PriceIcon;
            }

            _bigPriceField.gameObject.SetActive(false);
            _textWithIconBox.gameObject.SetActive(true);
        }


        _onClickCallback = onClickCallback;
    }


    public void OnClick()
    {
        if (_onClickCallback != null)
        {
            _onClickCallback?.Invoke();
        }
    }


    public void SetPriceText(string text)
    {
        if (_bigPriceField != null) _bigPriceField.text = text;
    }
}

