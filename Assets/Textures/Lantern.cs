using UnityEngine;

// À mettre sur chaque lanterne (qui doit avoir un Rigidbody + Collider)
public class Lantern : MonoBehaviour
{
    [Tooltip("Identifiant unique : 0, 1, 2, 3")]
    public int id;

    [HideInInspector] public bool isHeld;
}
