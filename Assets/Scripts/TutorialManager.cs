using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    public TMP_Text tutorialText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        MostrarPasoMotherboard();
    }

    // Actualiza el checklist
    private void ActualizarChecklist()
    {
        tutorialText.text =
            "🔧 ENSAMBLAJE DE PC\n\n" +

            (BuildManager.Instance.motherboardInstalled ? "✔" : "⬜") +
            " Motherboard\n" +

            (BuildManager.Instance.vgaInstalled ? "✔" : "⬜") +
            " Tarjeta Gráfica\n" +

            (BuildManager.Instance.ram1Installed ? "✔" : "⬜") +
            " RAM 1\n" +

            (BuildManager.Instance.ram2Installed ? "✔" : "⬜") +
            " RAM 2\n\n" +

            "Progreso: " +
            EvaluationManager.Instance.score +
            "%";
    }

    public void MostrarPasoMotherboard()
    {
        ActualizarChecklist();
    }

    public void MostrarPasoVGA()
    {
        ActualizarChecklist();
    }

    public void MostrarPasoRAM()
    {
        ActualizarChecklist();
    }

    public void MostrarUltimaRAM()
    {
        ActualizarChecklist();
    }

    public void MostrarCompletado()
    {
        tutorialText.text =
            "🎉 ENSAMBLAJE COMPLETADO\n\n" +

            "✔ Motherboard\n" +
            "✔ Tarjeta Gráfica\n" +
            "✔ RAM 1\n" +
            "✔ RAM 2\n\n" +

            "Calificación: " +
            EvaluationManager.Instance.score +
            "%";
    }
}