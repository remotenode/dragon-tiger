using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using Playmex.Balance;

public class Fortune : MonoBehaviour
{
    [SerializeField] private Image _actionButtonImage;
    [SerializeField] private TextMeshProUGUI _actionTextField;
    [SerializeField] private Transform _wheelTransform;

    private float _startSpeed;
    private float _deceleration;
    [SerializeField] private int[] _sectors;

    private bool _isSpinning;

    private bool _isSkipping;
    private float _currentSpeed;
    private float _angle;
    private int _reward = 0;

    private Coroutine _spinRoutine;


    private void OnEnable()
    {
        Spin();
    }


    public void Spin()
    {
        if (_isSpinning) return;
        _spinRoutine = StartCoroutine(SpinCoroutine());
    }

    public void OnClick()
    {
        if (_isSpinning && !_isSkipping)
        {
            _isSkipping = true;
            _currentSpeed = 0;
        }
        else if (!_isSpinning)
        {
            GiveRewardToPlayer();
        }
    }

    private IEnumerator SpinCoroutine()
    {
        _startSpeed = UnityEngine.Random.Range(600f, 1500f);
        _deceleration = 200f;

        _isSpinning = true;
        _isSkipping = false;
        ChangeActionButtonState();

        _currentSpeed = _startSpeed;

        while (_currentSpeed > 0)
        {
            _angle += _currentSpeed * Time.deltaTime;
            _wheelTransform.eulerAngles = new Vector3(0, 0, _angle);
            _currentSpeed -= _deceleration * Time.deltaTime;
            yield return null;
        }

        float finalAngle = _angle % 360f;
        if (_isSkipping)
        {
            finalAngle = UnityEngine.Random.Range(0f, 360f);
            _wheelTransform.eulerAngles = new Vector3(0, 0, finalAngle);
        }

        int index = GetSectorIndex(finalAngle);
        _reward = GetRewardFromAngle(finalAngle);

        _isSpinning = false;
        _isSkipping = false;

        ChangeActionButtonState();

        Debug.Log($"🎯 Угол {finalAngle:F1}°, выигрыш: {_reward} - элемент {index}");
    }

    private int GetRewardFromAngle(float angle)
    {
        float sectorAngle = 360f / _sectors.Length;
        int index = Mathf.FloorToInt(angle / sectorAngle);
        index = _sectors.Length - 1 - index;
        return _sectors[Mathf.Clamp(index, 0, _sectors.Length - 1)];
    }

    private int GetSectorIndex(float angle)
    {
        float sectorAngle = 360f / _sectors.Length;
        int index = Mathf.FloorToInt(angle / sectorAngle);
        index = _sectors.Length - 1 - index;
        return Mathf.Clamp(index, 0, _sectors.Length - 1);
    }

    private void GiveRewardToPlayer()
    {
        FindFirstObjectByType<BalanceManager>().ChangeBalanceBy(_reward);
        gameObject.SetActive(false);
    }


    private void ChangeActionButtonState()
    {
        if (_isSpinning)
        {
            _actionTextField.text = "Tap to skip";
            _actionButtonImage.enabled = false;
        }
        else
        {
            _actionTextField.text = "Claim";
            _actionButtonImage.enabled = true;
        }
    }
}
