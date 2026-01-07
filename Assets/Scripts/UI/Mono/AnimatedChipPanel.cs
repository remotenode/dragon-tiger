using Playmex.UI;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using Playmex.Cloth;

public class AnimatedChipPanel : ChipPanel, IPointerClickHandler
{
    [SerializeField] Image _selectedChipImage;
    [SerializeField] TMP_Text _selectedChipValueText;
    [SerializeField] GameObject _background;
    private IChipIdleArrange _idleArranger;
    private IChipOnSelectedArrange _selectedArranger;
    [SerializeField] CanvasGroup _buttonsGroup;
    [SerializeField] ClothManager _clothHandler;

    private bool _isOpen = false;
    public bool isOpen
    {
        get => _isOpen;
        set
        {
            _isOpen = value;
            if (value)
            {
                _selectedArranger.AnimatedArrange(_chips);
            }
            else
            {
                _idleArranger.AnimatedArrange(_chips);
            }
            _clothHandler.betsEnabled = !value;
            _buttonsGroup.interactable = !value;
            _background.SetActive(value);
        }
    }

    private void Update()
    {
        if (isOpen)
        {
            if (Input.GetMouseButtonDown(0))
            {
                isOpen = false;
            }
        }
    }

    protected override void Awake()
    {
        base.Awake();
        _idleArranger = GetComponent<IChipIdleArrange>();
        _selectedArranger = GetComponent<IChipOnSelectedArrange>();
    }

    public override void ShowSelected(ChipButton chip)
    {
        base.ShowSelected(chip);
        _selectedChipImage.sprite = chip.sprite;
        _selectedChipValueText.text = chip.value.ToString();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        isOpen = !isOpen;
    }
}
