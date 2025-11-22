using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerNew : MonoBehaviour
{
    Transform transform;
    [SerializeField] float speed = 2.5f;
    public Rigidbody2D rb;

    [SerializeField] GameObject projectileBullet1;
    [SerializeField] GameObject projectileGrenade;

    public Vector2 lookDirection = new Vector2(1, 0);
    private Vector2 moveVector;
    Transform muzzlePosition;

    float horizontal;
    float vertical;

    public bool isCoolDown;
    public float timeCoolDown = 0.2f;
    public float CoolDownTimer;

    int maxHealth = 100;
    int currentHealth;
    public int health { get { return currentHealth; } }

    private BoxCollider2D myFeet;
    private bool isGround;
    private bool canDoubleJump;
    public float jumpSpeed;
    public int jumpCount = 2;
    public float doubleJumpSpeed;

    void Awake()
    {
        muzzlePosition = this.transform.Find("rifle/muzzle");
        if (muzzlePosition == null)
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
        myFeet = GetComponent<BoxCollider2D>();
  
    }
    void Update()
    {
        CheckGrounded();
        LookDirection();
        cooldownDetect();
    }

    void FixedUpdate()
    {
        if (moveVector != Vector2.zero)
        {
            rb.velocity = new Vector2(moveVector.x * speed, rb.velocity.y);
        }
        else
        {
            // keep existing horizontal velocity (allow external impulses to take effect)
            // rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y);
        }
    }
    //Jump
    public void Jump(InputAction.CallbackContext jump)
    {
        if (!jump.performed) return;
        if (jumpCount <= 1) return;
        if (isGround)
        {
            // First jump from ground
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
            jumpCount--;
            canDoubleJump = true;
        }
        else
        {
            // Second jump (double jump)
            rb.velocity = new Vector2(rb.velocity.x, doubleJumpSpeed);
            jumpCount--;
            canDoubleJump = false;
        }
    }

    void LookDirection()
    {
        Vector2 move = (moveVector != Vector2.zero) ? new Vector2(moveVector.x, 0) : new Vector2(Input.GetAxis("Horizontal"), 0);
        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            lookDirection.Set(move.x, move.y);
            lookDirection.Normalize();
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
        // Only fire when not in cooldown
        if (fire.performed && !isCoolDown)
        {
            bulletLaunch();
            isCoolDown = true;
            CoolDownTimer = timeCoolDown;
        }
    }
    public void grenadeFire(InputAction.CallbackContext grenadeFire)
    {
        if (grenadeFire.performed && !isCoolDown)
        {
            grenadeLaunch();
            isCoolDown = true;
            CoolDownTimer = timeCoolDown;
        }
    }
    //Launch
    public void bulletLaunch()
    {
        if (projectileBullet1 == null || muzzlePosition == null) return;

        GameObject projectileObject = Instantiate(projectileBullet1, muzzlePosition.position, Quaternion.identity);
        Projectile projectile = projectileObject.GetComponent<Projectile>();
        if (projectile != null)
            projectile.Launch2(lookDirection, 1000f);
    }

    public void grenadeLaunch()
    {
        if (projectileGrenade == null) return;

        GameObject projectileObject2 = Instantiate(projectileGrenade, rb.position + Vector2.up * 0.95f, Quaternion.identity);

        Grenade grenade = projectileObject2.GetComponent<Grenade>();
        if (grenade != null)
            grenade.grenadeLaunch2(lookDirection, 500f);
    }
    //isGrounded?
    void CheckGrounded()
    {
        isGround = myFeet.IsTouchingLayers(LayerMask.GetMask("platform"));
        if (isGround)
        {
            jumpCount = 2;
            canDoubleJump = false;
        }
    }

    //changeHealth
    public void changeHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }
    //changeMoveview
    private void SetFlipX(bool isFlip)
    {
        Vector2 scale = transform.localScale;
        scale.x = isFlip ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    // Cooldown timer handling
    void cooldownDetect()
    {
        if (isCoolDown)
        {
            CoolDownTimer -= Time.deltaTime;
            if (CoolDownTimer <= 0f)
            {
                isCoolDown = false;
                CoolDownTimer = 0f;
            }
        }
    }

}
