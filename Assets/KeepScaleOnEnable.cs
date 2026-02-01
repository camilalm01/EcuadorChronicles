using UnityEngine;

public class KeepScaleOnEnable : MonoBehaviour
{
    [SerializeField] Vector3 desiredScale;

    void Awake()
    {
        // Guarda el scale que tú dejaste en la escena
        desiredScale = transform.localScale;
    }

    void OnEnable()
    {
        // Cuando se active, lo fuerza al scale correcto
        transform.localScale = desiredScale;
    }
}
