using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class controladordevoo : MonoBehaviour
{
    // --- NOVO SISTEMA DE FASES ---
    public enum FaseDoJogo
    {
        TutorialPitch,
        TutorialRoll,
        TutorialYaw,
        Pouso,
        VooLivre
    }

    [Header("Gerenciador de Fases")]
    public FaseDoJogo faseAtual = FaseDoJogo.VooLivre;
    public float velocidadeInicialTutorial = 25f;

    public float PitchOutput { get; private set; }
    public float RollOutput { get; private set; }
    public float YawOutput { get; private set; }

    [Header("Input Mobile (Giroscópio)")]
    public bool usarGiroscopio = true;
    public float maxTiltAngle = 45f;

    [Header("Ajustes Finos de Controle")]
    [Tooltip("Inverte o Pitch (útil se inclinar pra frente está subindo o bico).")]
    public bool inverterPitch = true;

    [Tooltip("Inverte o Roll caso o avião dobre para o lado oposto ao celular.")]
    public bool inverterRoll = true;

    [Range(0.1f, 5f), Tooltip("Sensibilidade do Roll.")]
    public float sensibilidadeRoll = 1.5f;

    [Range(0.1f, 5f), Tooltip("Sensibilidade do Pitch.")]
    public float sensibilidadePitch = 1.0f;

    private Quaternion calibracaoGyro;
    private bool gyroAtivo;

    [Header("Referências")]
    public UIManager uiManager;

    [Header("Física e Estabilidade")]
    public Transform centerOfMass;

    [Header("Pontos de Aplicação Aerodinâmica")]
    public Transform leftWing;
    public Transform rightWing;
    public Transform horizontalStabilizer;
    public Transform verticalStabilizer;
    public Transform engineTransform;

    [Header("Parâmetros da Aeronave")]
    public float wingArea = 16.0f;
    public float stabilizerArea = 4.0f;
    public float verticalStabilizerArea = 3.0f;
    public float trimAngle = 0f;
    public float stabilizerIncidence = 0f;

    [Header("Coeficientes Aerodinâmicos (Curvas)")]
    public AnimationCurve wingLiftCurve;
    public AnimationCurve dragCoefficientCurve;
    public AnimationCurve symmetricAirfoilCurve;

    [Header("Parâmetros do Motor")]
    public float maxThrust = 250f;

    [Header("Deflexão das Superfícies de Controle")]
    public float maxElevatorDeflection = 15f;
    public float maxAileronDeflection = 20f;
    public float maxRudderDeflection = 10f;

    [Header("Debug Visual")]
    public bool showDebugRays = true;
    public float debugRayScale = 100f;

    private Rigidbody rb;
    private float airDensity = 1.225f;

    private float pitchInput, rollInput, yawInput, currentThrottle;

    [Header("Valores em Tempo Real (Debug)")]
    [SerializeField] private float speed;
    [SerializeField] private float mainAoA;

    private float totalLiftForce;
    private float totalDragForce;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        AplicarVelocidadeInicialTutorial();

        if (centerOfMass != null)
        {
            rb.centerOfMass = centerOfMass.localPosition;
        }
        else
        {
            Debug.LogError("Defina o Centro de Massa (CoM)! Sem ele o avião será instável.");
        }

        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
            gyroAtivo = true;
            CalibrarGiroscopio();
        }
        else
        {
            Debug.LogWarning("Dispositivo não possui giroscópio! Caindo de volta para teclado.");
            usarGiroscopio = false;
        }
    }

    public void AplicarVelocidadeInicialTutorial()
    {
        if (faseAtual == FaseDoJogo.TutorialPitch ||
            faseAtual == FaseDoJogo.TutorialRoll ||
            faseAtual == FaseDoJogo.TutorialYaw)
        {
            rb.velocity = transform.forward * velocidadeInicialTutorial;
        }
    }

    void Update()
    {
        float rawThrottle = (uiManager != null) ? uiManager.ThrottleValue : 0f;
        float rawPitch = 0f, rawRoll = 0f, rawYaw = 0f;

        if (usarGiroscopio && gyroAtivo)
        {
            Quaternion gyroAtual = Input.gyro.attitude;
            Quaternion diferenca = Quaternion.Inverse(calibracaoGyro) * gyroAtual;
            Vector3 angulos = diferenca.eulerAngles;

            // Mapeamento correto dos eixos Euler
            float anguloPitch = NormalizeAngle(angulos.x);
            float anguloRoll = NormalizeAngle(angulos.z); // Z = Rolagem lateral das mãos
            float anguloYaw = NormalizeAngle(angulos.y);  // Y = Guinada

            rawPitch = Mathf.Clamp((anguloPitch / maxTiltAngle) * sensibilidadePitch, -1f, 1f);
            rawRoll = Mathf.Clamp((anguloRoll / maxTiltAngle) * sensibilidadeRoll, -1f, 1f);
            rawYaw = Mathf.Clamp(anguloYaw / maxTiltAngle, -1f, 1f);

            if (inverterPitch) rawPitch = -rawPitch;
            if (inverterRoll) rawRoll = -rawRoll;
        }
        else
        {
            rawPitch = Input.GetAxis("Vertical");
            rawRoll = Input.GetAxis("Horizontal");
            rawYaw = Input.GetAxis("Yaw");
        }

        ProcessarFase(rawPitch, rawRoll, rawYaw, rawThrottle);

        if (Input.GetKey(KeyCode.UpArrow)) { trimAngle -= 0.5f * Time.deltaTime; }
        if (Input.GetKey(KeyCode.DownArrow)) { trimAngle += 0.5f * Time.deltaTime; }
    }

    public void CalibrarGiroscopio()
    {
        if (gyroAtivo)
        {
            calibracaoGyro = Input.gyro.attitude;
        }
    }

    private void ProcessarFase(float p, float r, float y, float t)
    {
        PitchOutput = 0f;
        RollOutput = 0f;
        YawOutput = 0f;
        currentThrottle = t;

        switch (faseAtual)
        {
            case FaseDoJogo.TutorialPitch:
                PitchOutput = p;
                currentThrottle = 1f;
                break;
            case FaseDoJogo.TutorialRoll:
                RollOutput = r;
                currentThrottle = 1f;
                break;
            case FaseDoJogo.TutorialYaw:
                YawOutput = y;
                currentThrottle = 1f;
                break;
            case FaseDoJogo.Pouso:
            case FaseDoJogo.VooLivre:
                PitchOutput = p;
                RollOutput = r;
                YawOutput = y;
                currentThrottle = t;
                break;
        }

        pitchInput = PitchOutput;
        rollInput = RollOutput;
        yawInput = YawOutput;
    }

    void FixedUpdate()
    {
        speed = rb.velocity.magnitude;

        totalLiftForce = 0f;
        totalDragForce = 0f;

        if (engineTransform != null)
        {
            Vector3 thrustForce = transform.forward * maxThrust * currentThrottle;
            rb.AddForceAtPosition(thrustForce, engineTransform.position);
        }

        if (speed < 0.5f) return;

        float dynamicPressure = 0.5f * airDensity * speed * speed;

        // Asas
        CalcularForcaAsa(leftWing, true, dynamicPressure);
        CalcularForcaAsa(rightWing, false, dynamicPressure);

        // Estabilizadores
        CalcularEstabilizadorHorizontal(dynamicPressure);
        CalcularEstabilizadorVertical(dynamicPressure);
    }

    private void CalcularForcaAsa(Transform wingPos, bool isLeftWing, float dynamicPressure)
    {
        if (wingPos == null) return;

        Vector3 wingVelocity = rb.GetPointVelocity(wingPos.position);
        Vector3 localWingVelocity = transform.InverseTransformDirection(wingVelocity);

        float aoa = Mathf.Atan2(-localWingVelocity.y, localWingVelocity.z) * Mathf.Rad2Deg;

        float aileronDeflection = (isLeftWing ? rollInput : -rollInput) * maxAileronDeflection;
        float effectiveAoA = aoa + aileronDeflection;

        if (isLeftWing) mainAoA = aoa;

        Vector3 liftDirection = Vector3.Cross(wingVelocity.normalized, transform.right).normalized;

        float cl = wingLiftCurve.Evaluate(effectiveAoA);
        float cd = dragCoefficientCurve.Evaluate(effectiveAoA);

        float area = wingArea / 2f;
        Vector3 lift = liftDirection * cl * dynamicPressure * area;
        Vector3 drag = -wingVelocity.normalized * cd * dynamicPressure * area;

        totalLiftForce += lift.magnitude;
        totalDragForce += drag.magnitude;

        rb.AddForceAtPosition(lift + drag, wingPos.position);
    }

    private void CalcularEstabilizadorHorizontal(float dynamicPressure)
    {
        if (horizontalStabilizer == null) return;

        Vector3 tailVelocity = rb.GetPointVelocity(horizontalStabilizer.position);
        Vector3 localTailVelocity = transform.InverseTransformDirection(tailVelocity);

        float stabilizerAoA = Mathf.Atan2(-localTailVelocity.y, localTailVelocity.z) * Mathf.Rad2Deg;

        float elevatorDeflection = pitchInput * maxElevatorDeflection;
        float effectiveAoA = stabilizerAoA + trimAngle + stabilizerIncidence + elevatorDeflection;

        Vector3 tailLiftDirection = Vector3.Cross(tailVelocity.normalized, transform.right).normalized;

        float cl = symmetricAirfoilCurve.Evaluate(effectiveAoA);
        float cd = dragCoefficientCurve.Evaluate(Mathf.Abs(effectiveAoA));

        Vector3 lift = tailLiftDirection * cl * dynamicPressure * stabilizerArea;
        Vector3 drag = -tailVelocity.normalized * cd * dynamicPressure * stabilizerArea;

        rb.AddForceAtPosition(lift + drag, horizontalStabilizer.position);
    }

    private void CalcularEstabilizadorVertical(float dynamicPressure)
    {
        if (verticalStabilizer == null) return;

        Vector3 vertVelocity = rb.GetPointVelocity(verticalStabilizer.position);
        Vector3 localVertVelocity = transform.InverseTransformDirection(vertVelocity);

        float sideslipAngle = Mathf.Atan2(localVertVelocity.x, localVertVelocity.z) * Mathf.Rad2Deg;

        float rudderDeflection = yawInput * maxRudderDeflection;
        float effectiveAoA = sideslipAngle + rudderDeflection;

        float cl = symmetricAirfoilCurve.Evaluate(effectiveAoA);
        float cd = dragCoefficientCurve.Evaluate(Mathf.Abs(effectiveAoA));

        Vector3 sideForce = -transform.right * cl * dynamicPressure * verticalStabilizerArea;
        Vector3 drag = -vertVelocity.normalized * cd * dynamicPressure * verticalStabilizerArea;

        rb.AddForceAtPosition(sideForce + drag, verticalStabilizer.position);
    }

    private float NormalizeAngle(float angle)
    {
        if (angle > 180) return angle - 360f;
        return angle;
    }

    public float GetCurrentThrottle() => currentThrottle;
    public float GetAngleOfAttack() => mainAoA;
    public float GetLiftForce() => totalLiftForce;
    public float GetDragCoefficient() => dragCoefficientCurve.Evaluate(mainAoA);
    public float GetDragForce() => totalDragForce;
}