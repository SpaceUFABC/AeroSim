using UnityEngine;

public class SuperficieDeControle : MonoBehaviour
{
    public enum TipoDeInput { Pitch, Roll, Yaw }
    public enum Eixo { X, Y, Z }

    [Header("Referência Obrigatória")]
    [Tooltip("Arraste o cérebro do avião para cá. A superfície lerá o input filtrado dele.")]
    public controladordevoo cerebro;

    [Header("Configuração da Superfície")]
    public TipoDeInput tipoDeInput;
    public Eixo eixoDeRotacao = Eixo.X;
    public float anguloMaximo = 25f;
    public bool inverter = false;
    public float velocidadeDeMovimento = 10f;

    private Quaternion rotinaInicial;
    private float anguloAtual = 0f;

    void Awake()
    {
        rotinaInicial = transform.localRotation;
    }

    void LateUpdate()
    {
        // Verifica se esquecemos de linkar o cérebro
        if (cerebro == null)
        {
            Debug.LogWarning("Superfície de controle sem Cérebro! Arraste o controlador de voo para o inspetor.", this);
            return;
        }

        // 1. Pega o valor já FILTRADO pelo cérebro do avião
        float rawInput = 0f;
        switch (tipoDeInput)
        {
            case TipoDeInput.Pitch:
                rawInput = cerebro.PitchOutput;
                break;
            case TipoDeInput.Roll:
                rawInput = cerebro.RollOutput;
                break;
            case TipoDeInput.Yaw:
                rawInput = cerebro.YawOutput;
                break;
        }

        if (inverter) rawInput *= -1;

        // 2. Calcula o ângulo alvo e aplica a mesma lógica sua
        float anguloAlvo = rawInput * anguloMaximo;
        anguloAtual = Mathf.LerpAngle(anguloAtual, anguloAlvo, Time.deltaTime * velocidadeDeMovimento);

        Quaternion rotacaoDeDeflexao = Quaternion.identity;
        switch (eixoDeRotacao)
        {
            case Eixo.X: rotacaoDeDeflexao = Quaternion.Euler(anguloAtual, 0f, 0f); break;
            case Eixo.Y: rotacaoDeDeflexao = Quaternion.Euler(0f, anguloAtual, 0f); break;
            case Eixo.Z: rotacaoDeDeflexao = Quaternion.Euler(0f, 0f, anguloAtual); break;
        }

        transform.localRotation = rotinaInicial * rotacaoDeDeflexao;
    }
}