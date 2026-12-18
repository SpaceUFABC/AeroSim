using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    [Header("Alvo")]
    [Tooltip("O objeto que a câmara deve seguir (o seu avião).")]
    public Transform target;

    [Header("Configurações")]
    [Tooltip("A distância que a câmara tentará manter do avião.")]
    public Vector3 offset = new Vector3(0f, 5f, -12f);
    [Tooltip("A velocidade de seguimento. Valores maiores = mais rápido.")]
    public float followSpeed = 5f;

    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Alvo da câmara não definido!");
            return;
        }

        // Calcula a posição ideal da câmara (sem se importar com a rotação do avião)
        Vector3 targetPosition = target.position + offset;

        // Move suavemente a câmara usando Lerp (Interpolação Linear)
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

        // A "magia" acontece aqui:
        // A câmara olha para o alvo, mas o segundo parâmetro (Vector3.up) força
        // a câmara a manter o horizonte sempre nivelado.
        transform.LookAt(target, Vector3.up);
    }
}