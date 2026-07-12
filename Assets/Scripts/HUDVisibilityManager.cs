using UnityEngine;

public class HUDVisibilityManager : MonoBehaviour
{
    [Header("Referencias")]
    public Transform head;
    public Transform leftHand;

    [Tooltip("Arrastra aquí TechBuilderHUD")]
    public GameObject techBuilderHUD;

    [Header("Configuración")]
    public float alturaParaMostrar = 0.15f;

    private bool visible = false;
    private Transform pinchPoint;

    void Start()
    {
        pinchPoint = leftHand.Find("Pinch Point Stabilized");

        if (techBuilderHUD != null)
            techBuilderHUD.SetActive(false);
    }

    void Update()
    {
        if (pinchPoint == null || techBuilderHUD == null)
            return;

        bool mostrar =
            pinchPoint.position.y >
            head.position.y - alturaParaMostrar;

        if (mostrar != visible)
        {
            visible = mostrar;
            techBuilderHUD.SetActive(visible);
        }
    }
}