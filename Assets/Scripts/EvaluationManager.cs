using UnityEngine;

public class EvaluationManager : MonoBehaviour
{
    public static EvaluationManager Instance;

    //==========================
    // Evaluación
    //==========================

    public int score = 0;
    public int errores = 0;
    public int intentos = 0;

    //==========================
    // Progreso
    //==========================

    public int piezasInstaladas = 0;

    public const int TOTAL_PIEZAS = 4;

    //==========================
    // Tiempo
    //==========================

    private float tiempoInicio;
    private float tiempoFinal;
    private bool cronometroActivo = true;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        tiempoInicio = Time.time;
        cronometroActivo = true;
    }

    //==================================================
    // INSTALACIÓN DE UNA PIEZA
    //==================================================

    public void PiezaInstalada(int puntos)
    {
        piezasInstaladas++;

        score += puntos;

        // Si ya terminó el ensamblaje detener cronómetro
        if (piezasInstaladas >= TOTAL_PIEZAS)
        {
            DetenerCronometro();
        }
    }

    //==================================================
    // INSTALACIÓN CORRECTA
    //==================================================

    public void InstalacionCorrecta(int puntos)
    {
        intentos++;

        PiezaInstalada(puntos);

        Debug.Log("✅ Instalación correcta");
    }

    //==================================================
    // INSTALACIÓN INCORRECTA
    //==================================================

    public void InstalacionIncorrecta()
    {
        intentos++;
        errores++;

        Debug.Log("❌ Instalación incorrecta");
    }

    //==================================================
    // ERRORES MANUALES
    //==================================================

    public void AddError()
    {
        errores++;
    }

    //==================================================
    // INTENTOS MANUALES
    //==================================================

    public void AddIntento()
    {
        intentos++;
    }

    //==================================================
    // PROGRESO
    //==================================================

    public int GetProgress()
    {
        return Mathf.RoundToInt(
            (float)piezasInstaladas /
            TOTAL_PIEZAS * 100f
        );
    }

    //==================================================
    // TIEMPO
    //==================================================

    public float GetTiempo()
    {
        if (cronometroActivo)
            return Time.time - tiempoInicio;

        return tiempoFinal;
    }

    //==================================================
    // DETENER CRONÓMETRO
    //==================================================

    public void DetenerCronometro()
    {
        if (!cronometroActivo)
            return;

        tiempoFinal = Time.time - tiempoInicio;
        cronometroActivo = false;
    }

    //==================================================
    // RESULTADO FINAL
    //==================================================

    public void MostrarResultadoFinal()
    {
        float tiempoTotal = GetTiempo();

        ResultPanelManager.Instance.MostrarResultado(
            score,
            errores,
            intentos,
            tiempoTotal
        );

        int minutos = Mathf.FloorToInt(tiempoTotal / 60);
        int segundos = Mathf.FloorToInt(tiempoTotal % 60);

        Debug.Log(
            "\n╔══════════════════╗" +
            "\n ENSAMBLAJE COMPLETADO" +
            "\n╠══════════════════╣" +
            "\n Tiempo: " + minutos + ":" + segundos +
            "\n Errores: " + errores +
            "\n Intentos: " + intentos +
            "\n Nota: " + score + "%" +
            "\n Progreso: " + GetProgress() + "%" +
            "\n╚══════════════════╝"
        );
    }
}