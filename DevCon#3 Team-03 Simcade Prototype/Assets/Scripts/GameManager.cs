using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    private int Score;
    private int Highscore;

    [SerializeField] private TextMeshProUGUI ScoreText;
    [SerializeField] private TextMeshProUGUI FinalScoreText;
    [SerializeField] private TextMeshProUGUI HighScoreText;

    [SerializeField] private RectTransform InstructionText;

    [SerializeField] private TextMeshProUGUI BoostCooldownText;

    [SerializeField] private RectTransform FinalText;

    [SerializeField] private Transform PlayerBall;
    [SerializeField] private Rigidbody PlayerBallBody;

    private bool IsRunning = false;

    void Start()
    {
        Score = 0;   
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsRunning == false && (!(Input.GetAxis("Horizontal") == 0) || !(Input.GetAxis("Vertical") == 0))) // start the gameeee!!!
        {
            IsRunning = true;

            Score = 0;
            ScoreText.text = $"Score: {Score}";
        }
            if (IsRunning)
        {
            // player stuff
            
            PlayerBallBody.isKinematic = false;
            PlayerBallBody.freezeRotation = false;

            // ui stuff
            if (FinalText.localScale.x < 0.01f)
                FinalText.localScale = new Vector3(0, FinalText.localScale.y, FinalText.localScale.z);
            FinalText.localScale = new Vector3(FinalText.localScale.x / 2, FinalText.localScale.y, FinalText.localScale.z);

            InstructionText.localScale = Vector3.zero;
        }
        else
        {
            // player stuff
            PlayerBall.position = new Vector3(0f, 1f, -1.5f);
            PlayerBallBody.velocity = Vector3.zero;
            PlayerBallBody.freezeRotation = true;

            // ui stuff
            float scalar = (FinalText.localScale.x + 1) / 2;
            if (scalar > 0.99) scalar = 1;
            FinalText.localScale = new Vector3(scalar, FinalText.localScale.y, FinalText.localScale.z);

            InstructionText.localScale = new Vector3(1,1,1);
        }
    }
    public void UpdateCooldown(float Cooldown, float Maxtime, bool IsBoostReady)
    {
        if (IsBoostReady || Cooldown == Maxtime)
        {
            BoostCooldownText.text = $"Boost Ready!";
        }
        else BoostCooldownText.text = $"Boost Cooldown: {Mathf.Round(Cooldown)}";
    }
    public void UpdateScore(int ScoreIncrease)
    {
        Score += ScoreIncrease;
        ScoreText.text = $"Score: {Score}";
    }

    public void EndGame()
    {
        IsRunning = false; // game is no longer running!

        // final text stuff
        FinalScoreText.text = $"Score: {Score}";

        if (Score > Highscore)
        {
            FinalScoreText.text = $"NEW BEST! Score: {Score}";
            Highscore = Score;
        }
        
        HighScoreText.text = $"Highscore: {Highscore}";
    }

}
