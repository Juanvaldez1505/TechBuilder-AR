using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MotherboardInstaller : MonoBehaviour
{
    public Transform snapPoint;

    public float snapDistance = 0.5f;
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
        float distance =
            Vector3.Distance(
                transform.position,
                snapPoint.position
            );

        // Si está lejos del socket no hace nada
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
                "⚠ Coloca correctamente la Motherboard."
            );

            // Solo cuenta un error al soltarla mal
            EvaluationManager.Instance.InstalacionIncorrecta();
        }
    }

    void Install()
    {
        Debug.Log("INSTALANDO MOTHERBOARD");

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

        Collider col = GetComponent<Collider>();

        if (col != null)
            col.enabled = false;

        Interactuable interact =
            GetComponent<Interactuable>();

        if (interact != null)
            interact.enabled = false;

        if (grab != null)
        {
            grab.enabled = false;
        }

        BuildManager.Instance.motherboardInstalled = true;

        EvaluationManager.Instance.InstalacionCorrecta(25);

        TutorialManager.Instance.MostrarPasoVGA();

        MessageManager.Instance.ShowMessage(
            "✅ Motherboard instalada correctamente."
        );

        Debug.Log(
            "Motherboard instalada correctamente."
        );
    }
}