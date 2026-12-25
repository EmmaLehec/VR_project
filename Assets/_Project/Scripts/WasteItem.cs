// WasteItem.cs
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public enum WasteState { AuSol, Attire, DansLeSac, EnMain, Jete }

[RequireComponent(typeof(Rigidbody))]
public class WasteItem : MonoBehaviour
{
    public WasteData data;
    public WasteState State { get; private set; } = WasteState.AuSol;

    Rigidbody rb;
    XRGrabInteractable grab;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();
        SetGrabbable(false); // au sol : on ne le prend pas à la main
        grab.selectEntered.AddListener(_ => OnTakenFromBag());
        grab.selectExited.AddListener(_ => OnReleased());
    }

    void SetGrabbable(bool on)
    {
        // "Default" existe toujours et toutes les manettes l'acceptent
        grab.interactionLayers = on ? InteractionLayerMask.GetMask("Default") : 0;
        Debug.Log($"{name} saisissable : {on}");
    }

    public void StartPull()  { State = WasteState.Attire; rb.useGravity = false; }
    public void CancelPull() { State = WasteState.AuSol;  rb.useGravity = true;  }

    public void PutInBag()
    {
        State = WasteState.DansLeSac;
        rb.isKinematic = true;
        rb.useGravity = false;
        SetGrabbable(true);
    }

    void OnTakenFromBag()
    {
        if (State == WasteState.DansLeSac) Backpack.Instance.Remove(this);
        State = WasteState.EnMain;
    }

    void OnReleased()
    {
        // Lâché ou lancé : s'il ne finit pas dans une poubelle,
        // il redevient un déchet au sol à ramasser.
        State = WasteState.AuSol;
        rb.isKinematic = false;
        rb.useGravity = true;
        SetGrabbable(false);
    }

    public void MarkThrown()
    {
        State = WasteState.Jete;
        gameObject.SetActive(false); // ne peut plus être récupéré
    }
}