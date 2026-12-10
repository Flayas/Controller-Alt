using UnityEngine;
using UnityEngine.InputSystem;

public class Interaction : MonoBehaviour
{
    public Transform cameraTransform;
    public float distance = 3f;
    public float rayon = 0.2f;

    private bool aLaCle;
    private string message = "";
    private float finMessage;

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null || !k.eKey.wasPressedThisFrame) return;

        if (Physics.SphereCast(cameraTransform.position, rayon, cameraTransform.forward, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Collide))
        {
            GameObject cle = TrouverTag(hit.collider.transform, "Cle");
            GameObject porteObj = TrouverTag(hit.collider.transform, "Porte");

            if (cle != null)
            {
                aLaCle = true;
                Destroy(cle);
                Afficher("Tu as récupéré la clé");
            }
            else if (porteObj != null)
            {
                if (aLaCle)
                {
                    Porte porte = porteObj.GetComponentInParent<Porte>();
                    if (porte != null) porte.Ouvrir();
                    else Debug.LogWarning("Le script Porte est manquant sur la porte ou son pivot");
                }
                else
                {
                    Afficher("Il te faut la clé");
                }
            }
        }
    }

    GameObject TrouverTag(Transform t, string tag)
    {
        while (t != null)
        {
            if (t.CompareTag(tag)) return t.gameObject;
            t = t.parent;
        }
        return null;
    }

    void Afficher(string texte)
    {
        message = texte;
        finMessage = Time.time + 2f;
    }

    void OnGUI()
    {
        if (Time.time < finMessage)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 32;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(0, Screen.height * 0.7f, Screen.width, 60), message, style);
        }
    }
}