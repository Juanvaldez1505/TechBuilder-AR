using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    public bool motherboardInstalled = false;
    public bool ram1Installed = false;
    public bool ram2Installed = false;
    public bool vgaInstalled = false;

    void Awake()
    {
        Instance = this;
    }

    public void CheckBuildCompleted()
    {
        if (
            motherboardInstalled &&
            ram1Installed &&
            ram2Installed &&
            vgaInstalled
        )
        {
            EvaluationManager.Instance.MostrarResultadoFinal();
        }
    }
}