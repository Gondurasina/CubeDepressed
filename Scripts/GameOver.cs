using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class GameOver : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI _gameOverText;
    [SerializeField] private Button _restartButton;
    public void SetText(float depress, float stamina, float health)
    {
        _restartButton.gameObject.SetActive(true);
        _gameOverText.gameObject.SetActive(true);
        _gameOverText.text =  "the cube died from " + (depress == 100 ? "complications related to depression" : "")
            + (stamina > 0f && health > 0f  && depress < 100f ? "." : ",")
            + (stamina == 0 ? "exhaustion" : "")
            + (health > 0 && stamina == 0 && depress == 100 ? "." : ",")
            + (health == 0 ? "health issues." : "");
    }

    internal void Clear()
    {
        _restartButton.gameObject.SetActive(false);
        _gameOverText.gameObject.SetActive(false);
    }
}
