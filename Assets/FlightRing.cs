using UnityEngine;

public class FlightRing : MonoBehaviour
{
    [Header("Referência do Objeto Principal")]
    [Tooltip("Arraste o GameObject do avião aqui pelo Inspector")]
    public GameObject targetAirplane;

    [Header("Comportamento")]
    [SerializeField] private bool disableColliderAfterTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se o objeto que atravessou a argola é o avião referenciado
        if (other.gameObject == targetAirplane)
        {
            AdvanceToNextPhase();
        }
    }

    private void AdvanceToNextPhase()
    {
        // Log que simula o sistema futuro de transição de fase
        Debug.Log($"[FASE CONCLUÍDA] O avião '{targetAirplane.name}' atravessou a argola com sucesso. Disparando próxima fase...");

        // Evita que o evento seja disparado mais de uma vez
        if (disableColliderAfterTrigger)
        {
            Collider ringCollider = GetComponent<Collider>();
            if (ringCollider != null)
            {
                ringCollider.enabled = false;
            }
        }
    }
}