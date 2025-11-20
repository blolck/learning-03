using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{ 
    Rigidbody2D rb2;
    PlayerControllerNew controllerNew;
    void Awake()
    {
       rb2 = GetComponent<Rigidbody2D>();   
       controllerNew = GetComponent<PlayerControllerNew>();
    }

    void Update()
    { 
        if (transform.position.magnitude > 50.0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        PlayerController player = other.collider.GetComponent<PlayerController>();
        /*Åöµ½
         * if (player!=null)
        {
            Destroy(gameObject);
        }*/
        Destroy(gameObject);
        //controllerNew.changeHealth(-10);
    }


    public void Launch2(Vector2 direction, float force)
    
    {
        rb2.AddForce(direction * force);
    }



}