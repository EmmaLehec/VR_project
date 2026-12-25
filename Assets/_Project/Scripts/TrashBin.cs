// TrashBin.cs — sur l'objet Zone (le trigger)
using UnityEngine;

public class TrashBin : MonoBehaviour
{
    public BinType type;
    public int Correct { get; private set; }
    public int Wrong { get; private set; }
    public bool IsPerfect(int expected) => expected > 0 && Wrong == 0 && Correct == expected;

    // Stay plutôt qu'Enter : marche aussi si le joueur lâche le déchet
    // alors qu'il est déjà dans la zone.
    void OnTriggerStay(Collider other)
    {
        var w = other.GetComponentInParent<WasteItem>();
        if (w == null || w.State != WasteState.AuSol) return; // encore en main ou dans le sac

        bool ok = w.data.correctBin == type;
        if (ok) Correct++; else Wrong++;
        GameManager.Instance.OnWasteThrown(w, ok);
        w.MarkThrown();
    }
}