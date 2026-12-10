using UnityEngine;
using System.Collections;

public class Porte : MonoBehaviour
{
    public float angle = 90f;   // mets -90 si elle s'ouvre dans le mauvais sens
    public float duree = 1f;    // durée de l'ouverture en secondes

    private bool ouverte;

    public void Ouvrir()
    {
        if (ouverte) return;
        ouverte = true;
        StartCoroutine(Pivoter());
    }

    IEnumerator Pivoter()
    {
        Quaternion depart = transform.rotation;
        Quaternion arrivee = depart * Quaternion.Euler(0f, angle, 0f);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duree;
            transform.rotation = Quaternion.Slerp(depart, arrivee, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
    }
}