using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Painéis de UI")]
    [Tooltip("Painel de briefing inicial / pausado")]
    public GameObject preFlightPanel;
    [Tooltip("HUD durante o voo (controles, telemetria, botão de reset)")]
    public GameObject gameplayPanel;

    [Header("Telas/Imagens de Fim de Missão")]
    [Tooltip("GameObject inteiro da imagem de falha")]
    public GameObject failImageObject;

    [Tooltip("GameObject inteiro da imagem de sucesso / vitória")]
    public GameObject successImageObject;

    [Header("UI Inicial (Pré-Voo)")]
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI objectiveText;
    public Button startFlightButton;
    public Button menuButton;

    [Header("Navegação de Cenas")]
    [Tooltip("Nome da cena do menu / demonstração anterior")]
    [SerializeField] private string previousSceneName = "NomeDaCenaDemonstracao";

    [Tooltip("Nome da próxima fase carregada após a vitória (ou menu)")]
    [SerializeField] private string nextSceneName = "NomeDaProximaFase";

    [Header("Controles em Jogo")]
    public Slider throttleSlider;
    public Button resetButton;
    public Button calibrateGyroButton;

    [Header("Referências aos Textos de Voo")]
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI alturaText;
    public TextMeshProUGUI checkpointText;

    [Header("Referência do Avião")]
    public GameObject Aviao;

    private float altura;
    private Rigidbody planeRb;
    private controladordevoo flightController;
    private CheckpointSystem checkpointSystem;
    private bool isMissionEnded = false;

    // Otimização de Garbage Collector (GC): atualiza textos a cada 0.1s em vez de todo frame
    private float uiUpdateTimer = 0f;

    public float ThrottleValue => throttleSlider != null ? throttleSlider.value : 0f;

    private void Awake()
    {
        // Garante 60 FPS estáveis em celulares
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;

        Time.timeScale = 1f;

        if (Aviao != null)
        {
            planeRb = Aviao.GetComponent<Rigidbody>();
            flightController = Aviao.GetComponent<controladordevoo>();
            checkpointSystem = Aviao.GetComponent<CheckpointSystem>();
        }
    }

    private void Start()
    {
        // 1. Textos da tela inicial
        if (instructionText != null)
            instructionText.text = "Use a alavanca para acelerar";

        if (objectiveText != null)
            objectiveText.text = "Decole a aeronave e colete as argolas antes do tempo acabar";

        // 2. Registra botões
        if (startFlightButton != null)
            startFlightButton.onClick.AddListener(StartFlight);

        if (menuButton != null)
            menuButton.onClick.AddListener(GoToPreviousScene);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetPhase);

        if (calibrateGyroButton != null)
            calibrateGyroButton.onClick.AddListener(CalibrateGyroscope);

        // 3. Inicia no estado de preparação
        EnterPreFlightState();
    }

    private void Update()
    {
        if (gameplayPanel != null && gameplayPanel.activeSelf && Aviao != null && !isMissionEnded)
        {
            uiUpdateTimer += Time.unscaledDeltaTime;
            if (uiUpdateTimer >= 0.1f) // 10 atualizações por segundo (economiza CPU/RAM no celular)
            {
                AtualizarTelemetriaEmTempoReal();
                uiUpdateTimer = 0f;
            }
        }
    }

    private void AtualizarTelemetriaEmTempoReal()
    {
        altura = Aviao.transform.position.y;
        if (alturaText != null)
            alturaText.text = $"Altura: {altura:F1} m";

        if (planeRb != null && speedText != null)
        {
            float speedKmh = planeRb.velocity.magnitude * 3.6f;
            speedText.text = $"Ground Speed: {speedKmh:F1} Km/h";
        }
    }

    public void EnterPreFlightState()
    {
        if (preFlightPanel != null) preFlightPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (failImageObject != null) failImageObject.SetActive(false);
        if (successImageObject != null) successImageObject.SetActive(false);

        Time.timeScale = 0f;
    }

    public void StartFlight()
    {
        if (preFlightPanel != null) preFlightPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(true);
        if (failImageObject != null) failImageObject.SetActive(false);
        if (successImageObject != null) successImageObject.SetActive(false);

        Time.timeScale = 1f;
        CalibrateGyroscope();

        // Inicia o cronômetro oficialmente
        if (checkpointSystem != null)
        {
            checkpointSystem.IniciarFase();
        }
    }

    /// <summary>
    /// Chamado quando o tempo acaba
    /// </summary>
    public void TriggerMissionFailed()
    {
        if (isMissionEnded) return;
        isMissionEnded = true;

        // Oculta a HUD de voo e mostra a imagem de falha
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (failImageObject != null) failImageObject.SetActive(true);

        // Aguarda 5 segundos sem travar o tempo e reseta a fase
        StartCoroutine(WaitAndResetRoutine());
    }

    private IEnumerator WaitAndResetRoutine()
    {
        yield return new WaitForSeconds(5f);
        ResetPhase();
    }

    /// <summary>
    /// Chamado pelo CheckpointSystem quando todas as argolas são coletadas
    /// </summary>
    public void TriggerMissionSuccess()
    {
        if (isMissionEnded) return;
        isMissionEnded = true;

        // Oculta a HUD de voo e mostra a imagem de sucesso
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (successImageObject != null) successImageObject.SetActive(true);

        // Aguarda 5 segundos voando livremente antes de ir para a próxima fase/menu
        StartCoroutine(WaitAndSuccessRoutine());
    }

    private IEnumerator WaitAndSuccessRoutine()
    {
        yield return new WaitForSeconds(5f);

        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // Se não informou uma próxima fase, volta para o menu/demonstração
            GoToPreviousScene();
        }
    }

    public void ResetPhase()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void GoToPreviousScene()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(previousSceneName))
        {
            SceneManager.LoadScene(previousSceneName);
        }
        else
        {
            Debug.LogWarning("Nome da cena anterior não configurado no UIManager!");
        }
    }

    public void CalibrateGyroscope()
    {
        if (flightController != null)
        {
            flightController.CalibrarGiroscopio();
        }
        else if (Aviao != null)
        {
            flightController = Aviao.GetComponent<controladordevoo>();
            if (flightController != null)
                flightController.CalibrarGiroscopio();
        }
    }

    public void UpdateTimer(float timeRemaining)
    {
        if (timerText != null)
        {
            timerText.text = $"Tempo: {timeRemaining:F1}s";
        }
    }

    public void UpdateCheckpoints(int coletados, int total)
    {
        if (checkpointText != null)
        {
            checkpointText.text = $"Argolas: {coletados} / {total}";
        }
    }
}