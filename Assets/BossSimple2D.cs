using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossSimple2D : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float chaseRange = 10f;
    public float stopDistance = 1.2f;
    public float deadZone = 0.1f;

    [Header("Facing")]
    public bool spriteFacesRight = false;

    [Header("Attack (Timing)")]
    public float attackRange = 1.1f;     // distancia para INICIAR anim de ataque
    public float attackCooldown = 1.0f;  // tiempo entre ataques
    public int attackDamage = 1;

    [Header("Attack (Hitbox real)")]
    public Transform attackPoint;        // BossAttackPoint
    public float attackRadius = 0.7f;    // radio del golpe
    public LayerMask playerLayer;        // Layer del Player

    Rigidbody2D rb;
    Animator anim;
    Vector3 baseScale;
    float nextAttackTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        anim = GetComponent<Animator>();
        baseScale = transform.localScale;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void OnEnable()
    {
        // mantiene el tamaño correcto
        transform.localScale = baseScale;
        nextAttackTime = Time.time + 0.3f;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        // 1) Si está en rango de ataque -> se detiene y ataca con cooldown
        if (dist <= attackRange)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            FacePlayer();

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;

                // dispara animación de ataque si existe
                if (anim != null) anim.SetTrigger("Attack");
                // el daño real lo hará el Animation Event llamando DealDamageToPlayer()
            }

            // Speed para Idle/Run si lo usas en el Animator
            if (anim != null) anim.SetFloat("Speed", 0f);
            return;
        }

        // 2) Si está fuera de rango de persecución -> quieto
        if (dist > chaseRange)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (anim != null) anim.SetFloat("Speed", 0f);
            return;
        }

        // 3) Perseguir
        float dx = player.position.x - transform.position.x;

        if (Mathf.Abs(dx) <= stopDistance || Mathf.Abs(dx) < deadZone)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            FacePlayer();
            if (anim != null) anim.SetFloat("Speed", 0f);
            return;
        }

        float dir = Mathf.Sign(dx);
        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);

        ApplyFlip(dir);

        if (anim != null) anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void FacePlayer()
    {
        float dx = player.position.x - transform.position.x;
        if (Mathf.Abs(dx) < 0.01f) return;
        ApplyFlip(Mathf.Sign(dx));
    }

    void ApplyFlip(float dir)
    {
        float sign = dir > 0 ? 1f : -1f;
        if (!spriteFacesRight) sign *= -1f;

        transform.localScale = new Vector3(Mathf.Abs(baseScale.x) * sign, baseScale.y, baseScale.z);
    }

    // ✅ ESTE MÉTODO LO LLAMAS DESDE EL ANIMATION EVENT EN EL CLIP DE ATTACK
    public void DealDamageToPlayer()
    {
        if (attackPoint == null) return;

        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRadius, playerLayer);
        if (hit == null) return;

        PlayerHealth ph = hit.GetComponentInParent<PlayerHealth>();
        if (ph != null)
        {
            ph.TakeDamage(attackDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}

