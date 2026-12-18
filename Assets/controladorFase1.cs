using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Necessário para carregar a próxima fase/cena
using TMPro;

public class FlightDemoManager : MonoBehaviour
{
    [System.Serializable]
    public class StepData
    {
        public string title;              // Ex: "Pitch (Arfagem)"
        public string controlSurface;     // Ex: "Profundor (Elevator)"
        [TextArea(3, 6)]
        public string description;        // Explicação
        public string animatorStateName;  // Estado no Animator (ex: "Pitch", "Idle")
    }

    [Header("Referência do Avião")]
    [Tooltip("Arraste aqui o GameObject do avião com o Animator")]
    [SerializeField] private Animator planeAnimator;

    [Header("Elementos de Interface (UI) - Textos")]
    [SerializeField] private TMP_Text txtTitle;
    [SerializeField] private TMP_Text txtControlSurface;
    [SerializeField] private TMP_Text txtDescription;
    [SerializeField] private TMP_Text txtStepCounter; // Opcional: exibe "1 / 4"

    [Header("Elementos de Interface (UI) - Botões")]
    [SerializeField] private Button btnPrevious;
    [SerializeField] private Button btnNext;
    [SerializeField] private Button btnStartPhase; // Botão de "Começar" que surge no final

    [Header("Configurações da Próxima Fase")]
    [Tooltip("Nome exato da cena que será carregada ao clicar em Começar")]
    [SerializeField] private string nextSceneName = "NomeDaSuaProximaCena";

    [Header("Etapas da Demonstração")]
    [SerializeField]
    private StepData[] demoSteps = new StepData[]
    {
        new StepData
        {
            title = "Pitch (Arfagem)",
            controlSurface = "Profundor (Elevator)",
            description = "Movimento em torno do eixo transversal. Faz o nariz do avião apontar para cima ou para baixo.",
            animatorStateName = "Pitch"
        },
        new StepData
        {
            title = "Roll (Rolagem / Bancagem)",
            controlSurface = "Ailerons",
            description = "Movimento em torno do eixo longitudinal. Inclina as asas para a esquerda ou direita através do movimento oposto dos ailerons.",
            animatorStateName = "Roll"
        },
        new StepData
        {
            title = "Yaw (Guinada)",
            controlSurface = "Leme de Direção (Rudder)",
            description = "Movimento em torno do eixo vertical. Altera a direção da proa (nariz) para a esquerda ou direita.",
            animatorStateName = "Yaw"
        },
        new StepData
        {
            title = "Tudo Pronto!",
            controlSurface = "Controles Integrados",
            description = "Você conheceu os três eixos fundamentais de voo e suas superfícies de controle. Clique abaixo para iniciar a missão.",
            animatorStateName = "Idle" // Nome de uma animação neutra/voo reto (ou deixe vazio se não tiver)
        }
    };

    private int currentIndex = 0;

    private void Start()
    {
        // Vincula cliques dos botões
        if (btnNext != null) btnNext.onClick.AddListener(NextStep);
        if (btnPrevious != null) btnPrevious.onClick.AddListener(PreviousStep);
        if (btnStartPhase != null) btnStartPhase.onClick.AddListener(StartNextPhase);

        // Aplica o primeiro passo
        ApplyStep(currentIndex);
    }

    public void NextStep()
    {
        if (currentIndex < demoSteps.Length - 1)
        {
            currentIndex++;
            ApplyStep(currentIndex);
        }
    }

    public void PreviousStep()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            ApplyStep(currentIndex);
        }
    }

    // Chamado ao clicar no botão "Começar"
    public void StartNextPhase()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("O nome da próxima cena não foi configurado no FlightDemoManager!");
        }
    }

    private void ApplyStep(int index)
    {
        if (demoSteps == null || demoSteps.Length == 0) return;

        StepData step = demoSteps[index];
        bool isLastStep = (index == demoSteps.Length - 1);

        // 1. Atualiza textos
        if (txtTitle != null) txtTitle.text = step.title;
        if (txtControlSurface != null) txtControlSurface.text = $"Superfície: {step.controlSurface}";
        if (txtDescription != null) txtDescription.text = step.description;
        if (txtStepCounter != null) txtStepCounter.text = $"{index + 1} / {demoSteps.Length}";

        // 2. Transição da Animação
        if (planeAnimator != null && !string.IsNullOrEmpty(step.animatorStateName))
        {
            planeAnimator.CrossFade(step.animatorStateName, 0.25f);
        }

        // 3. Controle dos Botões
        // Botão de Voltar: ativo em qualquer etapa exceto na primeira
        if (btnPrevious != null)
        {
            btnPrevious.interactable = (index > 0);
        }

        // Se for a última etapa, esconde "Avançar" e mostra "Começar"
        if (btnNext != null)
        {
            btnNext.gameObject.SetActive(!isLastStep);
        }

        if (btnStartPhase != null)
        {
            btnStartPhase.gameObject.SetActive(isLastStep);
        }
    }
}