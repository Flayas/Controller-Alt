using UnityEngine;

public class Teleporteur : MonoBehaviour
{
    public Transform destination;
    public bool copierRotation = true; // le joueur regarde dans la direction de la destination

    void OnTriggerEnter(Collider other)
    {
        PlayerController joueur = other.GetComponentInParent<PlayerController>();
        if (joueur == null || destination == null) return;

        Rigidbody rb = joueur.GetComponent<Rigidbody>();

        // On coupe la vitesse pour ne pas garder l'élan après la téléportation
        rb.linearVelocity = Vector3.zero;

        rb.position = destination.position;
        joueur.transform.position = destination.position;

        if (copierRotation)
        {
            Quaternion rot = Quaternion.Euler(0f, destination.eulerAngles.y, 0f);
            rb.rotation = rot;
            joueur.transform.rotation = rot;
        }

        Physics.SyncTransforms();
    }
}