using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PulseAnimation : MonoBehaviour
{
    public Image image;
    [Space(10)]
    public float duration = 1f;
    public Color initialColor = Color.white;
    public Color endColor = Color.white;
    public Ease easeType = Ease.InOutSine;

    [Space(10)]
    public GameObject onObject;
    public GameObject offObject;
    public void Toggle(bool toggle)
    {
        onObject.SetActive(toggle);
        offObject.SetActive(!toggle);
    }

    private void OnEnable()
    {
        image.color = initialColor;
        image.DOColor(endColor, duration).SetLoops(-1, LoopType.Yoyo).SetEase(easeType);
    }

    private void OnDisable()
    {
        image.DOKill();
    }
}
