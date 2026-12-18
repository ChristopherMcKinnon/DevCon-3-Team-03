using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool redirectRequest;
    private bool redirectPossible;
    private float cooldownTimer;
    private bool preview;

    [SerializeField] private float cooldownTime;
    [SerializeField] private float redirectStrength;
    [SerializeField] private GameObject GameManagerObj;
    [SerializeField] private GameManager GameManager;

    [SerializeField] private Transform PlayerBall;
    [SerializeField] private Rigidbody PlayerBallBody;


    private Rigidbody RigidBody;
    // Start is called before the first frame update
    void Awake()
    {
        redirectRequest = false;
        preview = false;
        redirectPossible = true;
        cooldownTimer = cooldownTime;
        RigidBody = transform.GetComponent<Rigidbody>();
        GameManager = GameManagerObj.GetComponent<GameManager>();
    }

    // Update is called once per frame
    private void Update()
    {


        if (PlayerBallBody.freezeRotation == true)
        {
            redirectPossible = true;
            cooldownTimer = cooldownTime;
        }
        // Check for user input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            redirectRequest = true;
        } 
        else if (Input.GetKeyUp(KeyCode.Space))
        {
            redirectRequest = false;
        }
        // Countdown timer
        if (cooldownTimer > 0 && redirectPossible == false)
        {
            GameManager.UpdateCooldown(Mathf.Round(cooldownTimer), cooldownTime, false);
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0)
            {
                redirectPossible = true;
                cooldownTimer = cooldownTime;
                GameManager.UpdateCooldown(Mathf.Round(cooldownTimer), cooldownTime, true);
            }
        }
        // Debug.Log($"Cooldown: {cooldownTimer}");
    }
    private void FixedUpdate()
    {
        // movement
        if (redirectPossible && redirectRequest && (!(Input.GetAxis("Horizontal") == 0) || !(Input.GetAxis("Vertical") == 0)))
        {
            Vector3 targetDirection = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")).normalized;
            RigidBody.velocity *= 0.75f;
            RigidBody.AddForce(targetDirection * redirectStrength, ForceMode.Impulse);
            redirectPossible = false;
            GetComponent<AudioSource > ().Play();
        }
    }
}
