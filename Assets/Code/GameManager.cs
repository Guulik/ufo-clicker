using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int abducted;
    [SerializeField] private TextMeshProUGUI textAbducted;
    public int alive;
    [SerializeField] private int requiredAb;
    [Header("Win UI")]
    [SerializeField] private TextMeshProUGUI winText;
    [SerializeField] private string winMessage = "Target sample count collected. You may continue if you want.";
    [SerializeField] private float winFadeDuration = 3f;
    private Coroutine _winFadeRoutine;
    private bool _hasWon;
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        textAbducted.text = $"{abducted}";
        if (winText)
        {
            winText.gameObject.SetActive(false);
        }
        _hasWon = false;
    }

    public void AddAbducted()
    {
        DecreaseAlive();
        abducted += 1;
        UpdateText();
        CheckWinCondition();
    }

    public void RemoveAbducted(int cost)
    {
        if (abducted <= 0)
        {
            return;
        }
        abducted -= cost;
        UpdateText();
        CheckWinCondition();
    }

    public void IncreaseAlive()
    {
        alive += 1;
    }
    private void DecreaseAlive()
    {
        alive = Mathf.Max(0, alive - 1);
    }
    private void CheckWinCondition()
    {
        if (_hasWon) return;
        if (abducted >= requiredAb)
        {
            Win();
        }
    }
    private void Win()
    {
        if (_hasWon) return;
        _hasWon = true;
        if (winText)
        {
            winText.text = winMessage;
            winText.gameObject.SetActive(true);
            if (_winFadeRoutine != null)
            {
                StopCoroutine(_winFadeRoutine);
            }
            _winFadeRoutine = StartCoroutine(FadeOutWin());
        }
        Debug.Log("Win condition reached");
    }

    private IEnumerator FadeOutWin()
    {
        var startColor = winText.color;
        float t = 0f;
        while (t < winFadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / winFadeDuration);
            winText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }
        winText.gameObject.SetActive(false);
        winText.color = startColor;
        _winFadeRoutine = null;
    }

    private void UpdateText()
    {
        textAbducted.text = $"{abducted}";
    }
}
