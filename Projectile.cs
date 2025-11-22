using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{ 
    Rigidbody2D rb2;
    //PlayerControllerNew controllerNew;
    void Awake()
    {
       rb2 = GetComponent<Rigidbody2D>(); 
       // controllerNew = GetComponent<PlayerControllerNew>();
    }

    void Update()
    { 
        if (transform.position.magnitude >50.0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Destroy(gameObject);
    }

    public void Launch2(Vector2 direction, float force)
    
    {
        rb2.AddForce(direction * force);
    }



}