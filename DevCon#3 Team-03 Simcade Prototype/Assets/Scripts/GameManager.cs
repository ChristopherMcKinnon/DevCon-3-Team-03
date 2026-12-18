using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    private int Score;
    [SerializeField] private TextMeshProUGUI ScoreText;
    [SerializeField] private TextMeshProUGUI CooldownText;

    // Start is called before the first frame update
    void Start()
    {
        Score = 0;   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateScore(int ScoreIncrease)
    {
        Score += ScoreIncrease;
        ScoreText.text = $"Score: {Score}";
    }
    public void UpdateCooldown(float Cooldown)
    {
        if (Cooldown == 0)
        {
            CooldownText.text = $"Boost: Ready!";
        } else
        {
            CooldownText.text = $"Boost: {Cooldown}s";

        }
    }
}
