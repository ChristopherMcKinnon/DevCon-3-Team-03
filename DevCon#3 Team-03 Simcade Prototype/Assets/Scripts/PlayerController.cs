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
    private Rigidbody RigidBody;
    // Start is called before the first frame update
    void Awake()
    {
        redirectRequest = false;
        redirectPossible = true;
        cooldownTimer = cooldownTime;
        RigidBody = transform.GetComponent<Rigidbody>();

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
            Vector3 targetDirection = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")).normalized;
            RigidBody.AddForce(targetDirection * redirectStrength, ForceMode.Impulse);
            redirectPossible = false;
        }
    }
}
