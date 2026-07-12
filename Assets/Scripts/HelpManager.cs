using UnityEngine;

public class HelpManager : MonoBehaviour
{
    public static HelpManager Instance;

    [Header("Configuración")]
    public int erroresParaMostrarAyuda = 3;

    [HideInInspector]
    public bool mostrarAyuda = false;

    private int motherboardErrores;
    private int vgaErrores;
    private int ram1Errores;
    private int ram2Errores;

    private string piezaActual = "";

    void Awake()
    {
        Instance = this;
    }

    public void RegistrarError(string pieza)
    {
        piezaActual = pieza;

        switch (pieza)
        {
            case "Motherboard":
                motherboardErrores++;

                if (motherboardErrores >= erroresParaMostrarAyuda)
                    ActivarAyuda();

                break;

            case "VGA":
                vgaErrores++;

                if (vgaErrores >= erroresParaMostrarAyuda)
                    ActivarAyuda();

                break;

            case "RAM1":
                ram1Errores++;

                if (ram1Errores >= erroresParaMostrarAyuda)
                    ActivarAyuda();

                break;

            case "RAM2":
                ram2Errores++;

                if (ram2Errores >= erroresParaMostrarAyuda)
                    ActivarAyuda();

                break;
        }

        Debug.Log(
            "Errores " +
            pieza +
            ": " +
            ObtenerErroresActuales()
        );
    }

    void ActivarAyuda()
    {
        if (mostrarAyuda)
            return;

        mostrarAyuda = true;

        MessageManager.Instance.ShowMessage(
            "💡 Has realizado varios intentos.\nSe ha desbloqueado un video de ayuda."
        );

        Debug.Log("AYUDA DESBLOQUEADA");
    }

    public void ReiniciarErrores(string pieza)
    {
        switch (pieza)
        {
            case "Motherboard":
                motherboardErrores = 0;
                break;

            case "VGA":
                vgaErrores = 0;
                break;

            case "RAM1":
                ram1Errores = 0;
                break;

            case "RAM2":
                ram2Errores = 0;
                break;
        }

        mostrarAyuda = false;
    }

    public int ObtenerErroresActuales()
    {
        switch (piezaActual)
        {
            case "Motherboard":
                return motherboardErrores;

            case "VGA":
                return vgaErrores;

            case "RAM1":
                return ram1Errores;

            case "RAM2":
                return ram2Errores;
        }

        return 0;
    }

    public string ObtenerPiezaActual()
    {
        return piezaActual;
    }
}