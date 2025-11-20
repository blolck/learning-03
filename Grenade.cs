using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    Vector2 dir = new Vector2(1, 1);
    PlayerControllerNew controllerNew;
    Rigidbody2D rb;
    public float delayExplodeTime;
    public float hitBoxTime;
    public float destroyBombTime;

    public GameObject explosionRange;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controllerNew=GetComponent<PlayerControllerNew>();
  
    }
    void Start()
    {
        Invoke("Explosion", delayExplodeTime);
    }
    void Explosion()
    {
        Invoke("GenExplosionRange", hitBoxTime);
        Invoke("DestroyThisBomb", destroyBombTime);
    }
    void GenExplosionRange()
    {
        Instantiate(explosionRange, transform.position, Quaternion.identity);
    }

    void DestroyThisBomb()
    {
        Destroy(gameObject);
    }

    public void grenadeLaunch2(Vector2 direction, float force)

    {
        rb.AddForce(direction * force);
        Invoke("Explosion", 3f);
    }

}
