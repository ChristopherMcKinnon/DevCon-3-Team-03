using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectBall : MonoBehaviour
{
    void OnCollisionEnter(Collision collider)
    {
        if (collider.transform.GetComponent<TagPlayer>())
        {
            collider.gameObject.SetActive(false);
            // Transition to win screen for real game

        }
        else
        {
            
        }
    }
}
