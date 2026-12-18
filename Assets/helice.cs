using UnityEngine;

public class AnimadorDeHelice : MonoBehaviour
{
    public enum Eixo
    {
        X,
        Y,
        Z
    }

    [Header("Referências")]
    [Tooltip("Arraste para cá o GameObject da sua aeronave que contém o script 'controladordevoo'.")]
    public controladordevoo controladorDeVoo;

    [Header("Configurações de Rotação")]
    [Tooltip("A velocidade de rotação em RPM quando o motor está em 0% de potência (marcha lenta).")]
    public float rpmMinimo = 400f; // <-- NOVA VARIÁVEL

    [Tooltip("A velocidade máxima de rotação em RPM (Rotações Por Minuto) quando o motor está em 100%.")]
    public float rpmMaximo = 2500f;

    [Tooltip("O eixo local em que a hélice deve girar.")]
    public Eixo eixoDeRotacao = Eixo.Z;

    void Update()
    {
        if (controladorDeVoo == null)
        {
            Debug.LogWarning("A referência do 'controladorDeVoo' não foi atribuída no AnimadorDeHelice.");
            return;
        }

        // 1. Pega o valor atual da potência (0.0 a 1.0) do controlador de voo
        float throttleAtual = controladorDeVoo.GetCurrentThrottle();

        // --- MUDANÇA NA LÓGICA DE CÁLCULO ---
        // 2. Calcula o RPM atual. Ele começa no mínimo e aumenta com o acelerador.
        // A função Mathf.Lerp interpola linearmente entre o rpmMinimo e o rpmMaximo usando o throttleAtual como fator.
        float rpmAtual = Mathf.Lerp(rpmMinimo, rpmMaximo, throttleAtual);

        // 3. Converte o RPM atual para graus por segundo
        float grausPorSegundo = rpmAtual * 6f; // (RPM / 60s) * 360deg = RPM * 6

        // 4. Monta o vetor de rotação baseado no eixo escolhido
        Vector3 eixo = Vector3.forward;
        if (eixoDeRotacao == Eixo.X) eixo = Vector3.right;
        if (eixoDeRotacao == Eixo.Y) eixo = Vector3.up;
        
        // 5. Aplica a rotação ao transform deste objeto
        transform.Rotate(eixo * grausPorSegundo * Time.deltaTime);
    }
}