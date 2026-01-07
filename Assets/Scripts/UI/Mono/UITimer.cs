using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UITimer : MonoBehaviour
{
    public GameObject timerObject;
    public Slider timeSlider;

    private void Start()
    {
        timerObject.SetActive(false);
    }

    public void SetTime(float time)
    {
        timerObject.SetActive(true);
        if (timeSlider == null)
            timeSlider = timerObject.GetComponentInChildren<Slider>();
        timeSlider.value = 1;
        timeSlider.DOValue(0, time).SetEase(Ease.Linear).OnComplete(() => timerObject.SetActive(false));
    }
}
