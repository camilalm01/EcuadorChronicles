using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class DropThroughOneWay_S : MonoBehaviour
{
    public KeyCode dropKey = KeyCode.S;

    [Header("Detect OneWay Below")]
    public LayerMask oneWayMask;        // Marca aquí la layer OneWay
    public float rayDistance = 0.8f;    // Distancia del rayo hacia abajo

    [Header("Drop Settings")]
    public float disableTime = 0.05f;   // Tiempo que se apaga el collider
    public float nudgeDown = 0.5f;        // Empujón hacia abajo

    private Collider2D col;
    private Rigidbody2D rb;
    private bool dropping;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (dropping) return;

        if (Input.GetKeyDown(dropKey))
        {
            if (IsOnOneWayPlatform())
                StartCoroutine(DropRoutine());
        }
    }

    bool IsOnOneWayPlatform()
    {
        // Rayo desde el centro hacia abajo
        Vector2 origin = col.bounds.center;

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayDistance, oneWayMask);

        // Debug visual (verás la línea en Scene si Gizmos está activo)
        Debug.DrawRay(origin, Vector2.down * rayDistance, hit.collider ? Color.green : Color.red, 0.1f);

        return hit.collider != null;
    }

    IEnumerator DropRoutine()
{
    dropping = true;

    // Empujón mínimo (opcional)
    rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Min(rb.linearVelocity.y, -0.5f));

    // Apaga collider MUY poco tiempo: solo para pasar la madera
    col.enabled = false;
    yield return new WaitForSeconds(0.06f);
    col.enabled = true;

    dropping = false;
}

}
