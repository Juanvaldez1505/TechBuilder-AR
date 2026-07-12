using TMPro;
using UnityEngine;

public class ResultPanelManager : MonoBehaviour
{
    public static ResultPanelManager Instance;

    public GameObject panel;

    public TMP_Text scoreText;
    public TMP_Text tiempoText;
    public TMP_Text erroresText;
    public TMP_Text intentosText;

    void Awake()
    {
        Instance = this;

        panel.SetActive(false);
    }

    public void MostrarResultado(
        int score,
        int errores,
        int intentos,
        float tiempo
    )
    {
        panel.SetActive(true);

        int minutos =
            Mathf.FloorToInt(tiempo / 60);

        int segundos =
            Mathf.FloorToInt(tiempo % 60);

        scoreText.text =
            "Calificación: " + score + "%";

        tiempoText.text =
            "Tiempo: " +
            minutos.ToString("00") +
            ":" +
            segundos.ToString("00");

        erroresText.text =
            "Errores: " + errores;

        intentosText.text =
            "Intentos: " + intentos;
    }
}