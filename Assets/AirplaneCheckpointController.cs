using UnityEngine;
using System.Collections.Generic;

public class CheckpointSystem : MonoBehaviour
{
    [Header("Configuração dos Checkpoints")]
    [Tooltip("Arraste os GameObjects das argolas aqui na ordem.")]
    public List<GameObject> checkpoints;

    [Header("Configuração de Tempo")]
    [Tooltip("Tempo em segundos por argola")]
    public float tempoPorArgola = 10f;
    [Tooltip("Tempo extra somado no início da fase")]
    public float tempoExtraInicial = 20f; // Já com os +20s adicionados!

    [Header("Referências")]
    public UIManager uiManager;

    private int currentCheckpointIndex = 0;
    private int score = 0;
    private float timeRemaining;
    private bool isPhaseActive = false;

    void Start()
    {
        if (uiManager == null)
            uiManager = FindObjectOfType<UIManager>();

        if (checkpoints == null || checkpoints.Count == 0)
        {
            Debug.LogError("Erro: A lista de checkpoints está vazia!");
            return;
        }

        // Tempo total inicial (inclui o tempo extra)
        timeRemaining = (checkpoints.Count * tempoPorArgola) + tempoExtraInicial;
        isPhaseActive = false;

        foreach (GameObject cp in checkpoints)
        {
            if (cp != null) cp.SetActive(false);
        }
        checkpoints[0].SetActive(true);

        if (uiManager != null)
        {
            uiManager.UpdateCheckpoints(score, checkpoints.Count);
            uiManager.UpdateTimer(timeRemaining);
        }
    }

    public void IniciarFase()
    {
        isPhaseActive = true;
    }

    void Update()
    {
        if (!isPhaseActive) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            isPhaseActive = false;

            if (uiManager != null)
            {
                uiManager.UpdateTimer(0f);
                uiManager.TriggerMissionFailed();
            }
            return;
        }

        if (uiManager != null)
        {
            uiManager.UpdateTimer(timeRemaining);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isPhaseActive) return;

        if (other.gameObject == checkpoints[currentCheckpointIndex])
        {
            CollectCheckpoint();
        }
    }

    private void CollectCheckpoint()
    {
        checkpoints[currentCheckpointIndex].SetActive(false);
        score++;

        if (uiManager != null)
            uiManager.UpdateCheckpoints(score, checkpoints.Count);

        currentCheckpointIndex++;

        // Se ainda há argolas para coletar
        if (currentCheckpointIndex < checkpoints.Count)
        {
            checkpoints[currentCheckpointIndex].SetActive(true);
        }
        // Se pegou todas as argolas: VITÓRIA!
        else
        {
            isPhaseActive = false;
            Debug.Log("Fase Concluída com sucesso! Todas as argolas coletadas.");

            if (uiManager != null)
            {
                uiManager.TriggerMissionSuccess();
            }
        }
    }
}