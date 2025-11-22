using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.InputSystem.Controls.AxisControl;

public class Grenade : MonoBehaviour
{
    private Rigidbody2D rb;
    public float delayExplodeTime = 3f;
    public float hitBoxTime = 0.1f;
    public float destroyBombTime = 0.2f;

    public GameObject explosionRange;

    public float explosionRadius = 2f;
    public float explosionForce = 500f;
    public LayerMask explosionLayerMask = ~0;

    public int maxDamage = 50; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        Invoke("Explosion", delayExplodeTime);
    }
    void Explosion()
    {
        Invoke("GenExplosionRange", hitBoxTime);
        Invoke("ApplyExplosionForce", hitBoxTime);
        Invoke("DestroyThisBomb", destroyBombTime);
    }
    void GenExplosionRange()
    {
        if (explosionRange != null)
            Instantiate(explosionRange, transform.position, Quaternion.identity);
    }

    void DestroyThisBomb()
    {
        Destroy(gameObject);
    }

    
    void ApplyExplosionForce()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, explosionLayerMask);
        foreach (var col in hits)
        {
            //如果该条目为空（保险检查）则跳过
            //如果目标没有刚体，就不能用物理力推动，跳过它。
            //如果找到的是手榴弹自身的刚体，则跳过，避免反向影响自己。
            Rigidbody2D hitRb = col.attachedRigidbody;
            if (col == null) continue;
            if (hitRb == null) continue;
            if (hitRb == rb) continue;

            Vector2 direction = (hitRb.position - (Vector2)transform.position);
            float distance = direction.magnitude;
            if (distance <= 0f) continue;
            direction.Normalize();
            //计算线性衰减系数：距离越近 effect 越接近 1，距离到达 explosionRadius 时 effect 为 0。Clamp01 保证比例在 0 到 1 之间。
            float effect = 1f - Mathf.Clamp01(distance / explosionRadius);
            Vector2 force = direction * explosionForce * effect;
            hitRb.AddForce(force, ForceMode2D.Impulse);

            if (maxDamage > 0)
            {
                int damage = Mathf.CeilToInt(maxDamage * effect);
                if (damage > 0)
                {
                    // 尝试在被击中的物体上调用 changeHealth（负值用于减少生命值）
                    col.gameObject.SendMessage("changeHealth", -damage, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }

    public void grenadeLaunch2(Vector2 direction, float force)

    {
        rb.AddForce(direction * force);
        // start explosion countdown if not already scheduled
        CancelInvoke("Explosion");
        Invoke("Explosion", 3f);
    }

}
