using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Unity.Mathematics;
using System;
public class PlayerControllerNew : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rb;

    public int jumpCount = 2;
    public LayerMask jumpMask;

    public GameObject projectileBullet1;
    public GameObject projectileGrenade;

    public Vector2 lookDirction = new Vector2(1, 0);
    private Vector2 moveVector;
    Transform muzzlePosition;

    float horizontal;
    float vertical;
    float flipx;

    bool isCoolDown;
    public float timeCoolDown = 0.02f;
    float CoolDownTimer;

    int maxHealth = 100;
    int currentHealth;
    public int health { get { return currentHealth; } }

    private void Awake()
    {
        muzzlePosition = this.transform.Find("rifle/muzzle");
        if (muzzlePosition == null )
        {
            Debug.Log("没找到");
        }
        else
        {
            Debug.Log("找到了");
        }
    }
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        flipx= this.transform.localScale.x;
    }

    void Update()
    {


        Debug.Log(currentHealth);
        //getLookDirction
        horizontal = Input.GetAxis("Horizontal");
        Vector2 move = new Vector2(horizontal, 0);
        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            lookDirction.Set(move.x, move.y);
            lookDirction.Normalize();
        }
        //CooldownTimer
        if (isCoolDown)
        {
            CoolDownTimer -= Time.deltaTime;
            if (CoolDownTimer <= 0)
            {
                isCoolDown = false;
               
            }
        }
        if (!isCoolDown)
        {

            CoolDownTimer = timeCoolDown;
            isCoolDown = true; // Entering CooldownTime
        }
        else
        {
         
        }
    }


    void FixedUpdate()
    { 
        if (moveVector != Vector2.zero)
        {
            rb.velocity = new Vector2(moveVector.x * 2.5f, rb.velocity.y);
        }
    }
    //Jump
    public void Jump(InputAction.CallbackContext jump)
    {
        if(jump.performed)
        {
            if (jumpCount > 0)
            {
                rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
                jumpCount--;
            }
            else { return; }
        }
    }
    //Move
    public void Move(InputAction.CallbackContext move)
    {
        moveVector = move.ReadValue<Vector2>();
        if (moveVector.x > 0)
        {   
            SetFlipX(true);
        }
        else if (moveVector.x < 0)
        {
            SetFlipX(false);
        }
    }
    //Fire
    public void Fire(InputAction.CallbackContext fire)
    {
        if (fire.performed && isCoolDown)
        {
            bulletLaunch();
        }  
    }
    public void grenadeFire(InputAction.CallbackContext grenadeFire)
    {
        if (grenadeFire.performed)
        {
            grenadeLaunch();
        }
    }
    //Launch
    public void bulletLaunch()
    {
        {
            GameObject projectileObject = Instantiate(projectileBullet1, muzzlePosition.position, quaternion.identity);
            Projectile projectile = projectileObject.GetComponent<Projectile>();
            projectile.Launch2(lookDirction, 1000f);
        }
    }

    public void grenadeLaunch()
    {
        {
            GameObject projectileObject2 = Instantiate(projectileGrenade, rb.position+Vector2.up * 0.95f, quaternion.identity);

            Grenade grenade = projectileObject2.GetComponent<Grenade>();
            grenade.grenadeLaunch2(lookDirction, 500f);
        }
    }
    

    //Double Jump Detect
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("platform"))
        {
            jumpCount = 2;
            Debug.Log("重置跳跃次数");
        }
    }
    //changeHealth
    public void changeHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }

    private void SetFlipX(bool isFlip)
    {
        Vector2 scale = transform.localScale;
        scale.x = isFlip ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
        transform.localScale = scale;
    }
}
