using UnityEngine;

public class GerenciadorDeCameras : MonoBehaviour
{
    [Header("Configurações")]
    [Tooltip("A tecla que será usada para trocar de câmera.")]
    public KeyCode teclaDeTroca = KeyCode.Space;

    [Header("Referências")]
    [Tooltip("Adicione todas as câmeras que você quer alternar nesta lista.")]
    public Camera[] cameras;

    // Guarda o índice da câmera que está ativa no momento.
    private int indiceCameraAtual = 0;

    void Start()
    {
        // Garante que, ao iniciar o jogo, apenas a primeira câmera da lista esteja ativa.
        // As outras são desativadas.
        for (int i = 0; i < cameras.Length; i++)
        {
            // Ativa a câmera se o índice dela for o atual, senão desativa.
            cameras[i].gameObject.SetActive(i == indiceCameraAtual);
        }
    }

    void Update()
    {
        // Verifica se a tecla de troca foi pressionada UMA VEZ.
        // GetKeyDown é melhor que GetKey para evitar trocas múltiplas se a tecla for segurada.
        if (Input.GetKeyDown(teclaDeTroca))
        {
            // Incrementa o índice para ir para a próxima câmera.
            indiceCameraAtual++;

            // Se o índice passar do final da lista, ele volta para o início (0).
            // Isso cria um ciclo (loop).
            if (indiceCameraAtual >= cameras.Length)
            {
                indiceCameraAtual = 0;
            }

            // Ativa a nova câmera e desativa as outras.
            TrocarParaCamera(indiceCameraAtual);
        }
    }

    // Função que ativa a câmera do índice escolhido e desativa todas as outras.
    void TrocarParaCamera(int indice)
    {
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].gameObject.SetActive(i == indice);
        }
    }
}