using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionRange : MonoBehaviour
{
    
    public int damage;
    void Start()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {

        PlayerControllerNew player = other.GetComponent<PlayerControllerNew>();
      
        if (player != null)
        {
            {
                player.changeHealth(damage);
                
            }
        }
        Destroy(gameObject);
    }
}
