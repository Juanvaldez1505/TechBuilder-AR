using TMPro;
using UnityEngine;

public class AssistanceHUDManager : MonoBehaviour
{
    public static AssistanceHUDManager Instance;

    [Header("Referencias")]
    public GameObject helpPanel;

    public TMP_Text helpTitle;
    public TMP_Text helpDescription;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        OcultarAyuda();
    }

    void Update()
    {
        if (HelpManager.Instance == null)
            return;

        if (HelpManager.Instance.mostrarAyuda)
        {
            MostrarAyuda(
                HelpManager.Instance.ObtenerPiezaActual()
            );
        }
        else
        {
            OcultarAyuda();
        }
    }

    public void MostrarAyuda(string pieza)
    {
        helpPanel.SetActive(true);

        helpTitle.text =
            "💡 Asistencia Inteligente";

        switch (pieza)
        {
            case "Motherboard":

                helpDescription.text =
                    "Parece que estás teniendo dificultades instalando la Motherboard.\n\nPuedes consultar una guía interactiva para continuar.";

                break;

            case "VGA":

                helpDescription.text =
                    "Parece que estás teniendo dificultades instalando la Tarjeta Gráfica.\n\nPuedes consultar una guía interactiva para continuar.";

                break;

            case "RAM1":

                helpDescription.text =
                    "Parece que estás teniendo dificultades instalando la Memoria RAM.\n\nPuedes consultar una guía interactiva para continuar.";

                break;

            case "RAM2":

                helpDescription.text =
                    "Parece que estás teniendo dificultades instalando la segunda Memoria RAM.\n\nPuedes consultar una guía interactiva para continuar.";

                break;
        }
    }

    public void OcultarAyuda()
    {
        helpPanel.SetActive(false);
    }
}