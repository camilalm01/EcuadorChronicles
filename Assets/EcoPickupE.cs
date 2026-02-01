using UnityEngine;
using TMPro;
using System.Collections;

public class EcoPickupE : MonoBehaviour
{
    [Header("Dialog UI (Overlay)")]
    public GameObject infoPanel;
    public TextMeshProUGUI infoText;

    [Header("World Hint (E)")]
    public GameObject hintWorldE;

    [Header("Eco Text")]
    [TextArea(3,6)]
    public string ecoMessage;

    public float showTime = 3.5f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Boss Activation")]
    public GameObject bossToActivate;     // arrastra aquí tu Boss (inactivo)
    public GameObject bossDoorToDisable;  // opcional: puerta/bloqueador
    public bool activateBossAfterEco = true;

    bool playerInRange;
    bool collected;
    Coroutine routine;

    void Start()
    {
        if (infoPanel != null) infoPanel.SetActive(false);
        if (hintWorldE != null) hintWorldE.SetActive(false);

        // Asegura que el boss esté apagado al inicio (si quieres)
        if (bossToActivate != null && activateBossAfterEco)
            bossToActivate.SetActive(false);
    }

    void Update()
    {
        if (collected) return;

        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            collected = true;

            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(ShowEcoAndConsume());
        }
    }

    IEnumerator ShowEcoAndConsume()
    {
        if (hintWorldE != null) hintWorldE.SetActive(false);

        // Mostrar mensaje del eco
        if (infoPanel != null) infoPanel.SetActive(true);
        if (infoText != null) infoText.text = ecoMessage;

        yield return new WaitForSeconds(showTime);

        if (infoPanel != null) infoPanel.SetActive(false);

        // ✅ Activar boss después de recoger eco
        if (activateBossAfterEco && bossToActivate != null)
            bossToActivate.SetActive(true);

        // ✅ Abrir paso (opcional)
        if (bossDoorToDisable != null)
            bossDoorToDisable.SetActive(false);

        // Destruir eco
        Destroy(gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (hintWorldE != null) hintWorldE.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (hintWorldE != null) hintWorldE.SetActive(false);
        }
    }
}
