using TMPro;
using UnityEngine;
using UnityEngine.UI;

//=================================================
// ESTADOS DEL HUD
//=================================================

public enum EstadoHUD
{
    Informacion,
    Exito,
    Advertencia,
    Error
}

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("Textos")]
    public TMP_Text scoreText;
    public TMP_Text timeText;
    public TMP_Text errorsText;
    public TMP_Text attemptsText;
    public TMP_Text stepText;
    public TMP_Text progressText;
    public TMP_Text nextText;

    [Header("Estado")]
    public TMP_Text statusText;

    [Header("Barra")]
    public Image progressFill;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        RefreshHUD();

        CambiarEstado(
            "Esperando iniciar...",
            EstadoHUD.Informacion
        );
    }

    void Update()
    {
        ActualizarTiempo();
    }

    //=================================================
    // ACTUALIZA TODO EL HUD
    //=================================================

    public void RefreshHUD()
    {
        if (EvaluationManager.Instance == null)
            return;

        ActualizarScore();
        ActualizarErrores();
        ActualizarIntentos();
        ActualizarProgreso();
        ActualizarPaso();
        ActualizarSiguientePaso();
    }

    //=================================================
    // SCORE
    //=================================================

    void ActualizarScore()
    {
        scoreText.text =
            EvaluationManager.Instance.score + "%";
    }

    //=================================================
    // TIEMPO
    //=================================================

    void ActualizarTiempo()
    {
        float tiempo =
            EvaluationManager.Instance.GetTiempo();

        int minutos =
            Mathf.FloorToInt(tiempo / 60);

        int segundos =
            Mathf.FloorToInt(tiempo % 60);

        timeText.text =
            minutos.ToString("00") +
            ":" +
            segundos.ToString("00");
    }

    //=================================================
    // ERRORES
    //=================================================

    void ActualizarErrores()
    {
        errorsText.text =
            EvaluationManager.Instance.errores.ToString();
    }

    //=================================================
    // INTENTOS
    //=================================================

    void ActualizarIntentos()
    {
        attemptsText.text =
            EvaluationManager.Instance.intentos.ToString();
    }

    //=================================================
    // PROGRESO
    //=================================================

    void ActualizarProgreso()
    {
        float porcentaje =
            EvaluationManager.Instance.GetProgress() / 100f;

        progressFill.fillAmount = porcentaje;

        progressText.text =
            EvaluationManager.Instance.GetProgress() + "%";
    }

    //=================================================
    // PASO
    //=================================================

    void ActualizarPaso()
    {
        stepText.text =
            EvaluationManager.Instance.piezasInstaladas +
            " de " +
            EvaluationManager.TOTAL_PIEZAS;
    }

    //=================================================
    // SIGUIENTE PASO
    //=================================================

    void ActualizarSiguientePaso()
    {
        if (!BuildManager.Instance.motherboardInstalled)
            nextText.text = "Instalar Motherboard";

        else if (!BuildManager.Instance.ram1Installed)
            nextText.text = "Instalar RAM 1";

        else if (!BuildManager.Instance.ram2Installed)
            nextText.text = "Instalar RAM 2";

        else if (!BuildManager.Instance.vgaInstalled)
            nextText.text = "Instalar Tarjeta Gráfica";

        else
            nextText.text = "Ensamblaje completado";
    }

    //=================================================
    // ESTADO DEL ENSAMBLE
    //=================================================

    public void CambiarEstado(string mensaje, EstadoHUD estado)
    {
        if (statusText == null)
            return;

        statusText.text = mensaje;

        switch (estado)
        {
            case EstadoHUD.Informacion:

                statusText.color =
                    new Color32(
                        120,
                        220,
                        255,
                        255
                    );

                break;

            case EstadoHUD.Exito:

                statusText.color =
                    new Color32(
                        60,
                        255,
                        120,
                        255
                    );

                break;

            case EstadoHUD.Advertencia:

                statusText.color =
                    new Color32(
                        255,
                        210,
                        0,
                        255
                    );

                break;

            case EstadoHUD.Error:

                statusText.color =
                    new Color32(
                        255,
                        70,
                        70,
                        255
                    );

                break;
        }
    }
}