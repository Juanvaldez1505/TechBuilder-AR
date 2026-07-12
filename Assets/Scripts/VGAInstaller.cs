using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VGAInstaller : MonoBehaviour
{
    public Transform snapPoint;

    public float snapDistance = 0.30f;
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
        // Primero debe estar instalada la Motherboard
        if (!BuildManager.Instance.motherboardInstalled)
        {
            MessageManager.Instance.ShowMessage(
                "❌ Primero instala la Motherboard."
            );
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            snapPoint.position
        );

        // Si está lejos del socket, no hace nada
        if (distance > snapDistance)
            return;

        float angle = Quaternion.Angle(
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
                "⚠ Coloca correctamente la Tarjeta Gráfica."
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

        BuildManager.Instance.vgaInstalled = true;

        EvaluationManager.Instance.InstalacionCorrecta(25);

        TutorialManager.Instance.MostrarPasoRAM();

        MessageManager.Instance.ShowMessage(
            "✅ Tarjeta Gráfica instalada correctamente."
        );

        Debug.Log("VGA instalada correctamente.");
    }
}