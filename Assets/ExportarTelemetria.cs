using UnityEngine;
using System.IO;
using System.Text;

[RequireComponent(typeof(controladordevoo))]
public class ExportadorTelemetria : MonoBehaviour
{
    [Header("Configurações de Exportação")]
    public string nomeDoArquivo = "DadosDeVoo.csv";
    public float intervaloDeGravacao = 0.1f; // Grava 10 vezes por segundo
    public bool gravando = false;

    private controladordevoo controlador;
    private float tempoUltimaGravacao = 0f;
    private StringBuilder dadosCsv;
    private string caminhoDoArquivo;

    void Start()
    {
        controlador = GetComponent<controladordevoo>();
        caminhoDoArquivo = Path.Combine(Application.dataPath, nomeDoArquivo);
        dadosCsv = new StringBuilder();

        // Adicionamos Cd e Força de Arrasto no final do cabeçalho
        dadosCsv.AppendLine("Tempo(s);Velocidade(m/s);AngleOfAttack(deg);LiftCoefficient(Cl);LiftForce(N);DragCoefficient(Cd);DragForce(N)");

        Debug.Log("Pronto para gravar telemetria em: " + caminhoDoArquivo);
    }

    void GravarLinha()
    {
        float tempo = Time.time;
        float vel = controlador.GetComponent<Rigidbody>().velocity.magnitude;
        float alpha = controlador.GetAngleOfAttack();
        float cl = controlador.wingLiftCurve.Evaluate(alpha);
        float liftN = controlador.GetLiftForce();

        // Puxando os novos dados de arrasto
        float cd = controlador.GetDragCoefficient();
        float dragN = controlador.GetDragForce();

        var culturaBR = new System.Globalization.CultureInfo("pt-BR");

        // Montamos a linha adicionando as duas novas variáveis no final
        string linha = $"{tempo.ToString("F3", culturaBR)};" +
                       $"{vel.ToString("F3", culturaBR)};" +
                       $"{alpha.ToString("F3", culturaBR)};" +
                       $"{cl.ToString("F3", culturaBR)};" +
                       $"{liftN.ToString("F3", culturaBR)};" +
                       $"{cd.ToString("F3", culturaBR)};" +
                       $"{dragN.ToString("F3", culturaBR)}";

        dadosCsv.AppendLine(linha);
    }

    void Update()
    {
        // Pressione a tecla 'T' para iniciar/parar a gravação
        if (Input.GetKeyDown(KeyCode.T))
        {
            gravando = !gravando;
            Debug.Log(gravando ? "Gravação Iniciada!" : "Gravação Pausada.");

            if (!gravando)
            {
                SalvarArquivo();
            }
        }
    }

    void FixedUpdate()
    {
        if (gravando && Time.time >= tempoUltimaGravacao + intervaloDeGravacao)
        {
            GravarLinha();
            tempoUltimaGravacao = Time.time;
        }
    }

    

    void SalvarArquivo()
    {
        File.WriteAllText(caminhoDoArquivo, dadosCsv.ToString());
        Debug.Log("Arquivo CSV salvo com sucesso em: " + caminhoDoArquivo);
    }

    void OnApplicationQuit()
    {
        // Garante que os dados sejam salvos se você fechar o jogo esquecendo de pausar
        if (dadosCsv != null && dadosCsv.Length > 0)
        {
            SalvarArquivo();
        }
    }
}