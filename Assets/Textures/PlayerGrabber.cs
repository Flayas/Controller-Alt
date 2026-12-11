using UnityEngine;

// À mettre sur la caméra du joueur
public class PlayerGrabber : MonoBehaviour
{
    public float grabDistance = 3f;
    public KeyCode grabKey = KeyCode.E;
    public Transform holdPoint;     // objet vide enfant de la caméra, ~1.5 m devant

    Lantern held;
    Rigidbody heldRb;

    void Update()
    {
        if (!Input.GetKeyDown(grabKey)) return;

        if (held == null) TryGrab();
        else Drop();
    }

    void LateUpdate()
    {
        if (held != null)
            held.transform.SetPositionAndRotation(holdPoint.position, holdPoint.rotation);
    }

    void TryGrab()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, grabDistance))
        {
            var lantern = hit.collider.GetComponentInParent<Lantern>();
            if (lantern == null) return;

            held = lantern;
            held.isHeld = true;
            heldRb = held.GetComponent<Rigidbody>();
            if (heldRb != null) heldRb.isKinematic = true;
        }
    }

    void Drop()
    {
        held.isHeld = false;
        if (heldRb != null) heldRb.isKinematic = false;   // elle retombe (ou s'aimante si elle est dans un emplacement)
        held = null;
        heldRb = null;
    }
}
