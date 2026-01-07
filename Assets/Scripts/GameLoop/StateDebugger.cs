using System.Collections;
using Playmex.Cards;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StateDebugger : MonoBehaviour
{
    public bool Active
    {
        get { return _isActive; }
        set
        {
            _isActive = value;
            text.text = $"Debug {(_isActive ? "ON" : "OFF")}";
        }
    }

    private int _currentDragonRank;
    private int _currentDragonSuit;
    private int _currentTigerRank;
    private int _currentTigerSuit;

    public int CurrentDragonRank
    {
        get => _currentDragonRank;
        set => _currentDragonRank = value;
    }

    public int CurrentDragonSuit
    {
        get => _currentDragonSuit;
        set
        {
            Debug.Log("Dragon Suit: " + value);
            _currentDragonSuit = value;
        }
    }

    public int CurrentTigerRank
    {
        get => _currentTigerRank;
        set {
            Debug.Log("Tiger rank: " + value);
            _currentTigerRank = value;
        }
    }

    public int CurrentTigerSuit
    {
        get => _currentTigerSuit;
        set => _currentTigerSuit = value;
    }


    private bool _isActive = false;
    private bool _looping = false;
    public Button nextButton;
    public TMP_Text text;
    public TMP_Text stateText;

    public IEnumerator Wait(string name)
    {
        if (!_isActive)
        {
            stateText.text = "State: Idle";
            yield break;
        }

        _looping = true;
        stateText.text = $"State: {name}";
        nextButton.interactable = true;
        while (_looping && _isActive)
        {
            yield return null;
        }
    }

    public void EndWait()
    {
        _looping = false;
        nextButton.interactable = false;
    }

    public CardData[] GetDebugCards()
    {
        return new CardData[]
        {
            new CardData(CurrentDragonRank + 1, CurrentDragonSuit),
            new CardData(CurrentTigerRank + 1, CurrentTigerSuit)
        };
    }
}