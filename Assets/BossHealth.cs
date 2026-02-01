using UnityEngine;
using System.Collections;

public class BossHealth : MonoBehaviour
{
    public int maxHP = 10;
    int hp;

    [Header("Death")]
    public float destroyDelay = 1.2f; // duración aprox del clip Die

    Animator anim;
    MonoBehaviour[] scriptsToDisable;
    Rigidbody2D rb;
    Collider2D col;
    bool dead;

    void Awake()
    {
        hp = maxHP;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        scriptsToDisable = GetComponents<MonoBehaviour>();
    }

    public void TakeDamage(int dmg)
    {
        if (dead) return;

        hp -= dmg;
        Debug.Log("Boss HP: " + hp);

        if (hp <= 0)
            Die();
    }

    void Die()
    {
        dead = true;

        // Animación
        if (anim != null) anim.SetTrigger("Die");

        // Apagar IA / scripts del boss (incluye BossSimple2D)
        foreach (var s in scriptsToDisable)
        {
            if (s != this) s.enabled = false;
        }

        // Física y colisiones
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (col != null) col.enabled = false;

        StartCoroutine(DestroyAfter());
    }

    IEnumerator DestroyAfter()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}
