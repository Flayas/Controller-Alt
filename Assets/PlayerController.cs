using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float vitesse = 5f;
    public float forceSaut = 5f;
    public float sensibilite = 0.1f;
    public Transform cameraTransform;

    private Rigidbody rb;
    private bool auSol;
    private float rotationX;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        Mouse m = Mouse.current;
        if (k == null || m == null) return;

        // Caméra 
        Vector2 souris = m.delta.ReadValue() * sensibilite;
        transform.Rotate(0f, souris.x, 0f);
        rotationX = Mathf.Clamp(rotationX - souris.y, -85f, 85f);
        cameraTransform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

        // dépla
        float x = 0f;
        float z = 0f;
        if (k.wKey.isPressed) z += 1f;
        if (k.sKey.isPressed) z -= 1f;
        if (k.dKey.isPressed) x += 1f;
        if (k.aKey.isPressed) x -= 1f;

        Vector3 dir = (transform.right * x + transform.forward * z).normalized * vitesse;
        rb.linearVelocity = new Vector3(dir.x, rb.linearVelocity.y, dir.z);

        // Saut
        if (k.spaceKey.wasPressedThisFrame && auSol)
        {
            rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
        }

        // Échap
        if (k.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void OnCollisionStay(Collision collision) { auSol = true; }
    void OnCollisionExit(Collision collision) { auSol = false; }
}