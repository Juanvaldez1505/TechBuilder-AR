using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RAM1Installer : MonoBehaviour
{
    public Transform snapPoint;

    public float snapDistance = 0.20f;
    public float rotationTolerance = 180f;

    private bool installed = false;

    private Rigidbody rb;
    private XRGrabInteractable grab;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        grab = GetComponent<XRGrabInteractable>();

        if (grab != null)
        {
            grab.selectExited.AddListener(OnReleased);
        }
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (installed)
            return;

        RevisarInstalacion();
    }

    void RevisarInstalacion()
    {
        // Primero debe estar instalada la VGA
        if (!BuildManager.Instance.vgaInstalled)
        {
            MessageManager.Instance.ShowMessage(
                "❌ Primero instala la Tarjeta Gráfica."
            );

            return;
        }

        float distance =
            Vector3.Distance(
                transform.position,
                snapPoint.position
            );

        // Si está lejos del socket, no hace nada
        if (distance > snapDistance)
            return;

        float angle =
            Quaternion.Angle(
                transform.rotation,
                snapPoint.rotation
            );

        if (angle <= rotationTolerance)
        {
            Install();
        }
        else
        {
            MessageManager.Instance.ShowMessage(
                "⚠ Coloca correctamente la Memoria RAM."
            );

            // Solo cuenta un error cuando la suelta mal
            EvaluationManager.Instance.InstalacionIncorrecta();
        }
    }

    void Install()
    {
        installed = true;

        transform.position = snapPoint.position;
        transform.rotation = snapPoint.rotation;

        transform.SetParent(snapPoint);

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        if (grab != null)
            grab.enabled = false;

        BuildManager.Instance.ram1Installed = true;

        EvaluationManager.Instance.InstalacionCorrecta(25);

        MessageManager.Instance.ShowMessage(
            "✅ Memoria RAM instalada correctamente."
        );

        if (BuildManager.Instance.ram2Installed)
        {
            TutorialManager.Instance.MostrarCompletado();
            BuildManager.Instance.CheckBuildCompleted();
        }
        else
        {
            TutorialManager.Instance.MostrarUltimaRAM();
        }

        Debug.Log("RAM 1 instalada correctamente.");
    }
}