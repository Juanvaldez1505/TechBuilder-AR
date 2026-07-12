using UnityEngine;

public class ObjectGrabber : MonoBehaviour
{
    public Camera playerCamera;
    public Transform holdPoint;
    public float grabDistance = 3f;

    private Interactuable heldObject;

    public void ForceDrop()
    {
        if (heldObject == null)
            return;

        heldObject = null;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null)
                TryGrab();
            else
                DropObject();
        }

        if (heldObject != null)
        {
            heldObject.transform.position = holdPoint.position;
            heldObject.transform.rotation = holdPoint.rotation;
        }
    }

    void TryGrab()
    {
        int layerMask = ~LayerMask.GetMask("Player");

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, grabDistance, layerMask))
        {
            Debug.Log("Golpeó: " + hit.collider.name);

            Interactuable obj =
                hit.collider.GetComponent<Interactuable>();

            if (obj != null)
            {
                Debug.Log("Objeto interactuable encontrado");

                heldObject = obj;

                heldObject.rb.isKinematic = true;
                heldObject.transform.SetParent(holdPoint);

                heldObject.transform.localPosition = Vector3.zero;
                heldObject.transform.localRotation = Quaternion.identity;
            }
        }
    }

    void DropObject()
    {
        if (heldObject == null)
            return;

        heldObject.transform.SetParent(null);

        heldObject.rb.isKinematic = false;

        heldObject = null;
    }
}