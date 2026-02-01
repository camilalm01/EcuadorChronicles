using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 7;
    int hp;

    [Header("Death")]
    public float reloadDelay = 1.2f; // tiempo para ver la animación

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

        // desactiva TODOS los scripts del Player al morir (menos este)
        scriptsToDisable = GetComponents<MonoBehaviour>();
    }

    public void TakeDamage(int dmg)
    {
        if (dead) return;

        hp -= dmg;
        Debug.Log("Player HP: " + hp);

        if (hp <= 0)
            Die();
    }

    void Die()
    {
        dead = true;

        // Animación
        if (anim != null) anim.SetTrigger("Die");

        // Bloquear controles / scripts
        foreach (var s in scriptsToDisable)
        {
            if (s != this) s.enabled = false;
        }

        // Física
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false; // evita que siga cayendo/colisionando
        }

        if (col != null) col.enabled = false;

        StartCoroutine(ReloadScene());
    }

    IEnumerator ReloadScene()
    {
        yield return new WaitForSeconds(reloadDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
