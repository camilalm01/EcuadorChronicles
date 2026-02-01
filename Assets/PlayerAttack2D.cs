using UnityEngine;

public class PlayerAttack2D : MonoBehaviour
{
    public KeyCode attackKey = KeyCode.J;

    [Header("Attack")]
    public Transform attackPoint;
    public float attackRadius = 0.6f;
    public LayerMask enemyLayer;
    public int damage = 2;
    public float attackCooldown = 0.4f;

    Animator anim;
    float lastAttack;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.time - lastAttack < attackCooldown) return;

        if (Input.GetKeyDown(attackKey))
        {
            lastAttack = Time.time;

            // 🔥 dispara la animación del asset
            anim.SetTrigger("Attack");
        }
    }

    // ⚔️ ESTE MÉTODO SE LLAMA DESDE LA ANIMACIÓN
    public void DealDamage()
    {
	Debug.Log("Player atacó: DealDamage()");
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRadius,
            enemyLayer
        );

        foreach (var h in hits)
        {
            BossHealth bh = h.GetComponentInParent<BossHealth>();
            if (bh != null)
                bh.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
