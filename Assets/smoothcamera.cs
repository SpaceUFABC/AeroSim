using UnityEngine;

public class SmoothFollowCamera : MonoBehaviour
{
    [Header("Alvo")]
    [Tooltip("O objeto que a câmara deve seguir (o seu avião).")]
    public Transform target;

    [Header("Configurações de Posição")]
    [Tooltip("A distância que a câmara tentará manter do avião (atrás, acima, etc.).")]
    public Vector3 positionOffset = new Vector3(0f, 4f, -10f);
    [Tooltip("A 'folga' da câmara. Valores maiores = mais lento e com mais folga.")]
    public float followSmoothTime = 0.3f;

    [Header("Configurações de Rotação")]
    [Tooltip("A velocidade com que a câmara se vira para olhar para o avião.")]
    public float rotationSmoothTime = 0.1f;

    // Variáveis privadas para os cálculos de suavização
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 lookAtPoint;
    private Vector3 lookAtVelocity = Vector3.zero;

    void FixedUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Alvo da câmara não definido!");
            return;
        }

        // --- LÓGICA DE POSIÇÃO ---
        // Calcula a posição ideal da câmara, levando em conta a rotação do avião.
        Vector3 targetPosition = target.position + (target.rotation * positionOffset);

        // Move suavemente a câmara da sua posição atual para a posição ideal.
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, followSmoothTime);

        // --- LÓGICA DE ROTAÇÃO ---
        // A câmara não olha diretamente para o centro do avião, mas sim para um ponto
        // que também se move suavemente. Isto evita movimentos bruscos.
        lookAtPoint = Vector3.SmoothDamp(lookAtPoint, target.position, ref lookAtVelocity, rotationSmoothTime);

        // Vira a câmara para olhar para o ponto suavizado.
        transform.LookAt(lookAtPoint);
    }
}