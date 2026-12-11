using UnityEngine;

// À mettre sur chaque emplacement (avec un Collider en "Is Trigger")
public class LanternSlot : MonoBehaviour
{
    public int expectedId;                 // id de la lanterne attendue ici
    public Transform snapPoint;            // position exacte où la lanterne se fixe
    public LanternPuzzleManager manager;

    public bool IsCorrect { get; private set; }
    public Lantern current;

    void OnTriggerStay(Collider other)
    {
        var lantern = other.GetComponentInParent<Lantern>();
        if (lantern == null || current != null || lantern.isHeld) return;

        current = lantern;
        IsCorrect = lantern.id == expectedId;
        print(IsCorrect);

        var rb = lantern.GetComponent<Rigidbody>();
        if (rb != null) {  rb.isKinematic = false; rb.linearVelocity = Vector3.zero; }
        lantern.transform.SetPositionAndRotation(snapPoint.position, snapPoint.rotation);

        manager.CheckPuzzle();
    }

    void OnTriggerExit(Collider other)
    {
        var lantern = other.GetComponentInParent<Lantern>();
        if (lantern != null && lantern == current)
        {
            current = null;
            IsCorrect = false;
        }
    }
}
