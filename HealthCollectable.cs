using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    PlayerControllerNew playerController;
    void OnTriggerEnter2D(Collider2D other)
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerControllerNew>();
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            playerController.changeHealth(50);
            Debug.Log("collect!");
        }   
    }
}
