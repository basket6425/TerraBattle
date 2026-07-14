using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


/*
 * <summary>
 * Manages the countdown UI for the game start.
 * </summary>
 */
public class CountdownUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI countdownText;
    [SerializeField] float remainingTime;

    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 0)
        {
            GameManager.Instance.gameStarted = true;
            Hide();
        }

        int seconds = Mathf.FloorToInt(remainingTime % 60);
        countdownText.text = "Game starts in: " + seconds.ToString();
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
