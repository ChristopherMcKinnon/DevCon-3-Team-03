using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreBumper : MonoBehaviour
{
    [SerializeField] private GameObject GameManagerObj;
    [SerializeField] private int Score;
    private GameManager GameManager;

    void Awake()
    {
        GameManager = GameManagerObj.GetComponent<GameManager>();
    }
    
    void OnCollisionEnter(Collision collider)
    {
        if (collider.transform.GetComponent<TagPlayer>())
        {
            GameManager.UpdateScore(Score);
            GetComponent<AudioSource>().Play();
        }
    }
}
