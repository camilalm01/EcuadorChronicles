using UnityEngine;
using TMPro;
using System.Collections;

public class NarratorTriggerE : MonoBehaviour
{
    [Header("Dialog UI (Screen Space UI)")]
    public GameObject narratorPanel;          // Panel del Canvas normal (Overlay)
    public TextMeshProUGUI narratorText;      // Texto del panel

    [Header("World Hint (E)")]
    public GameObject hintWorldE;             // HintCanvas_E (World Space) o HintText_E

    [Header("Narration")]
    [TextArea(3, 6)]
    public string message;
    public float showTime = 4f;
    public KeyCode interactKey = KeyCode.E;

    bool playerInRange;
    Coroutine routine;

    void Start()
    {
        if (narratorPanel != null) narratorPanel.SetActive(false);
        if (hintWorldE != null) hintWorldE.SetActive(false);
    }

    void Update()
    {
        if (!playerInRange) return;

        // Siempre se puede apretar E mientras esté en rango
        if (Input.GetKeyDown(interactKey))
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(ShowDialog());
        }
    }

    IEnumerator ShowDialog()
    {
        narratorPanel.SetActive(true);
        narratorText.text = message;

        yield return new WaitForSeconds(showTime);

        narratorPanel.SetActive(false);
        routine = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        if (hintWorldE != null) hintWorldE.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        if (hintWorldE != null) hintWorldE.SetActive(false);

        if (routine != null) StopCoroutine(routine);
        if (narratorPanel != null) narratorPanel.SetActive(false);
        routine = null;
    }
}
