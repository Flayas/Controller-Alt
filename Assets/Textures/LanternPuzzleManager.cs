using UnityEngine;

// À mettre sur un objet vide "PuzzleManager" dans la salle
public class LanternPuzzleManager : MonoBehaviour
{
    public LanternSlot[] slots;     // les 4 emplacements
    public Animator doorAnimator;   // animator de la porte (trigger "Open")
    bool solved;

    public void CheckPuzzle()
    {
        if (solved) return;

        foreach (var slot in slots)
            if (!slot.IsCorrect) return;   // une lanterne mal placée ou absente

        solved = true;
        Debug.Log("Énigme résolue !");
        if (doorAnimator != null) doorAnimator.SetTrigger("Open");
        // Alternative sans animation : porte.SetActive(false);
    }
}
