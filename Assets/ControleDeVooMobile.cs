using UnityEngine;

public class ControleDeVooMobile : MonoBehaviour
{
    // Tornamos esta classe um Singleton simples para as superfícies de controle a acharem fácil
    public static ControleDeVooMobile Instancia { get; private set; }

    public enum FaseTutorial
    {
        ApenasPitch,
        ApenasRoll,
        ApenasYaw,
        VooCompleto
    }

    [Header("Gerenciamento de Fase")]
    public FaseTutorial faseAtual = FaseTutorial.ApenasPitch;

    [Header("Configurações de Voo (Sem Física)")]
    public float velocidadeDeVoo = 20f;
    public float sensibilidadePitch = 60f;
    public float sensibilidadeRoll = 60f;
    public float sensibilidadeYaw = 30f; // Yaw costuma ser mais suave

    // Variáveis públicas para as superfícies de controle lerem (-1 a 1)
    [HideInInspector] public float inputPitchAtual = 0f;
    [HideInInspector] public float inputRollAtual = 0f;
    [HideInInspector] public float inputYawAtual = 0f;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);

        // Ativa o giroscópio do celular
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
    }

    void Update()
    {
        // 1. O Avião anda para frente constantemente (Eixo Z local)
        transform.Translate(Vector3.forward * velocidadeDeVoo * Time.deltaTime);

        // 2. Lendo os sensores do celular (Assumindo celular deitado / Landscape)
        // Usamos Input.acceleration para Pitch e Roll (mais estável para inclinação base)
        float rawPitch = -Input.acceleration.z; // Inclinar para frente/trás
        float rawRoll = Input.acceleration.x;   // Inclinar para os lados

        // Yaw no celular é complexo (girar como um volante ou bússola). 
        // Usamos a rotação do giroscópio no eixo Y gravitacional.
        float rawYaw = Input.gyro.rotationRateUnbiased.y;

        // 3. Aplicando os filtros da Fase do Tutorial
        inputPitchAtual = (faseAtual == FaseTutorial.ApenasPitch || faseAtual == FaseTutorial.VooCompleto) ? Mathf.Clamp(rawPitch * 2f, -1f, 1f) : 0f;
        inputRollAtual = (faseAtual == FaseTutorial.ApenasRoll || faseAtual == FaseTutorial.VooCompleto) ? Mathf.Clamp(rawRoll * 2f, -1f, 1f) : 0f;
        inputYawAtual = (faseAtual == FaseTutorial.ApenasYaw || faseAtual == FaseTutorial.VooCompleto) ? Mathf.Clamp(rawYaw, -1f, 1f) : 0f;

        // 4. Rotacionando o avião no espaço baseado nos inputs liberados
        float rotacaoPitch = inputPitchAtual * sensibilidadePitch * Time.deltaTime;
        float rotacaoRoll = -inputRollAtual * sensibilidadeRoll * Time.deltaTime; // Invertido para o lado certo
        float rotacaoYaw = inputYawAtual * sensibilidadeYaw * Time.deltaTime;

        transform.Rotate(rotacaoPitch, rotacaoYaw, rotacaoRoll, Space.Self);
    }
}