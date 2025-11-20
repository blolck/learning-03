using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerControllerNew playerController = other.GetComponent<PlayerControllerNew>();
        if (playerController != null )
        {
            Destroy(gameObject);
            playerController.changeHealth(50);
            Debug.Log("collect!");
        }   
    }
}
