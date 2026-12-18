using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectBall : MonoBehaviour
{
    [SerializeField] private GameObject GameManagerObj;
    [SerializeField] private GameManager GameManager;

    void Awake()
    {
        GameManager = GameManagerObj.GetComponent<GameManager>();
    }
    void OnCollisionEnter(Collision collider)
    {
        Debug.Log($"yeah");
        if (collider.gameObject.name == "Player Ball")
        {
            // Transition to win screen for real game
            GameManager.EndGame();
        }
    }
}
