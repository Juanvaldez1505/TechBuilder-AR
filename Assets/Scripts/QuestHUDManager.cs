using TMPro;
using UnityEngine;

public class QuestHUDManager : MonoBehaviour
{
    public static QuestHUDManager Instance;

    [Header("Textos")]
    public TMP_Text scoreText;
    public TMP_Text tiempoText;
    public TMP_Text erroresText;
    public TMP_Text progresoText;
    public TMP_Text siguientePasoText;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (EvaluationManager.Instance == null)
            return;

        ActualizarHUD();
    }

    void ActualizarHUD()
    {
        //=========================
        // SCORE
        //=========================

        scoreText.text =
            "⭐ Score: " +
            EvaluationManager.Instance.score + "%";

        //=========================
        // TIEMPO
        //=========================

        float tiempo =
            EvaluationManager.Instance.GetTiempo();

        int minutos =
            Mathf.FloorToInt(tiempo / 60);

        int segundos =
            Mathf.FloorToInt(tiempo % 60);

        tiempoText.text =
            "⏱ Tiempo: " +
            minutos.ToString("00") +
            ":" +
            segundos.ToString("00");

        //=========================
        // ERRORES
        //=========================

        erroresText.text =
            "❌ Errores: " +
            EvaluationManager.Instance.errores;

        //=========================
        // PROGRESO
        //=========================

        progresoText.text =
            "📦 Progreso: " +
            EvaluationManager.Instance.GetProgress() +
            "%";

        //=========================
        // SIGUIENTE PASO
        //=========================

        if (!BuildManager.Instance.motherboardInstalled)
        {
            siguientePasoText.text =
                "➡ Instalar Motherboard";
        }
        else if (!BuildManager.Instance.vgaInstalled)
        {
            siguientePasoText.text =
                "➡ Instalar Tarjeta Gráfica";
        }
        else if (!BuildManager.Instance.ram1Installed)
        {
            siguientePasoText.text =
                "➡ Instalar RAM 1";
        }
        else if (!BuildManager.Instance.ram2Installed)
        {
            siguientePasoText.text =
                "➡ Instalar RAM 2";
        }
        else
        {
            siguientePasoText.text =
                "✅ Ensamblaje terminado";
        }
    }
}