using UnityEngine;



public class wheels: MonoBehaviour
{

    public WheelCollider rodaEsquerda;
    public WheelCollider rodaDireita;
    public WheelCollider rodaBechilha; // Roda do nariz ou cauda

    public float forcaFreio = 3000f;
    private bool freioAtivado = false;
    void Update()
    {
        // Exemplo de input para o freio
        if (Input.GetKeyDown(KeyCode.B))
        {
            freioAtivado = true;
        }
        if (Input.GetKeyUp(KeyCode.B))
        {
            freioAtivado = false;
        }
    }

    void FixedUpdate()
    {
        // --- LÓGICA DO MOTOR DO AVIÃO ---
        // (Esta parte você já tem, aplicando força no Rigidbody)
        // rb.AddForce(transform.forward * forcaDoThrottle);


        // --- LÓGICA DAS RODAS PASSIVAS ---

        // Garanta que NUNCA haja torque de motor
        rodaEsquerda.motorTorque = 10f;
        rodaDireita.motorTorque = 10f;
        rodaBechilha.motorTorque = 10f;

        // Aplica o freio apenas quando necessário
        if (freioAtivado)
        {
            rodaEsquerda.brakeTorque = forcaFreio;
            rodaDireita.brakeTorque = forcaFreio;
        }
        else
        {
            rodaEsquerda.brakeTorque = 10f;
            rodaDireita.brakeTorque = 10f;
        }
    }
}
