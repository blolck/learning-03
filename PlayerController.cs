using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed;
    Rigidbody2D rb;
    float dir = 1f;
    public int jumpCount = 2;
    public LayerMask jumpMask;
    public GameObject projectileBullet1;

    public Vector2 lookDirction = new Vector2(1, 0);

    float horizontal;
    float vertical;

    bool isCoolDown;
    public float timeCoolDown = 0.02f;
    float CoolDownTimer;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        Vector2 move = new Vector2(horizontal, 0);
        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            lookDirction.Set(move.x, move.y);
            lookDirction.Normalize();
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            jump();
            Debug.Log(jumpCount);
        }
        //CooldownTimer
        if (isCoolDown)
        {
            CoolDownTimer -= Time.deltaTime;
            if (CoolDownTimer <= 0)
            {
                isCoolDown = false;
                Debug.Log("¿‰»¥Ω· ¯");
            }
        }
        //Shooting
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (!isCoolDown)
            {
                Launch();
                CoolDownTimer = timeCoolDown;
                isCoolDown = true; // Entering CooldownTime
            }
            else
            {
                Debug.Log($"¿‰»¥ £”‡£∫{CoolDownTimer:F1} √Î");
            }

        }
        if (Input.GetKey(KeyCode.K))
        {
            Launch();
        }

    }

    void FixedUpdate()
    {
        Vector2 position = rb.position;
        if (Input.GetKey(KeyCode.D))
        {
            position.x = position.x + speed * dir * Time.deltaTime;
            rb.position = position;
        }
        if (Input.GetKey(KeyCode.A))
        {
            position.x = position.x + speed * -dir * Time.deltaTime;
            rb.position = position;
        }

        /*
         * …‰œﬂºÏ≤‚£ø
        RaycastHit2D hit = Physics2D.Raycast(this.transform.position, Vector2.down, 1.3f,jumpMask);
        {
           if (hit.collider != null)
            {
            if (hit.collider.CompareTag("platform"))
              {
                    jumpCount = 2;
              }
            }
        }
        */  
    }

    void jump()
    {
            if (jumpCount > 0)
            {
                rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
                jumpCount--;
            }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("platform"))
        {
            jumpCount = 2;
            Debug.Log("Ω”¥•µΩ∆ΩÃ®£¨÷ÿ÷√Ã¯‘æ¥Œ ˝");
        }
    }

    void Launch()
    {
        GameObject projectileObject = Instantiate(projectileBullet1, rb.position + Vector2.right * 0.5f,quaternion.identity);

        Projectile projectile = projectileObject.GetComponent<Projectile>();
        projectile.Launch2(lookDirction, 1000f);
    }

}

    

