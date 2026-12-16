using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool redirectRequest;
    private bool redirectPossible;
    private float cooldownTimer;

    [SerializeField] private float cooldownTime;
    [SerializeField] private float redirectStrength;
    [SerializeField] private GameObject GameManagerObj;
    private GameManager GameManager;

    private Rigidbody RigidBody;
    // Start is called before the first frame update
    void Awake()
    {
        redirectRequest = false;
        redirectPossible = true;
        cooldownTimer = cooldownTime;
        RigidBody = transform.GetComponent<Rigidbody>();
        GameManager = GameManagerObj.GetComponent<GameManager>();
    }

    // Update is called once per frame
    private void Update()
    {
        // Check for user input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            redirectRequest = true;
        } else if (Input.GetKeyUp(KeyCode.Space))
        {
            redirectRequest = false;
        }
        // Countdown timer
        if (cooldownTimer > 0 && redirectPossible == false)
        {
            cooldownTimer -= Time.deltaTime;
            GameManager.UpdateCooldown(Mathf.Round(cooldownTimer));
            if (cooldownTimer <= 0)
            {
                redirectPossible = true;
                cooldownTimer = cooldownTime;

            }
        }
        Debug.Log($"Cooldown: {cooldownTimer}");
    }
    private void FixedUpdate()
    {
        // Perform movement
        if (redirectPossible && redirectRequest)
        {
            Vector3 targetDirection = new Vector3(Input.GetAxis("Horizontal"), 0.25f, Input.GetAxis("Vertical")).normalized;
            RigidBody.AddForce(targetDirection * redirectStrength, ForceMode.Impulse);
            redirectPossible = false;
        }
    }
}
