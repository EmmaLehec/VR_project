// Door.cs
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class Door : MonoBehaviour
{
    [SerializeField] Transform hinge;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float duration = 0.6f;
    bool open;
    Coroutine anim;
    Quaternion closedRot;

    void Awake() =>
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => Toggle());

    void Start() { if (hinge != null) closedRot = hinge.localRotation; }

    public void Init(Transform h, float angle) { hinge = h; openAngle = angle; closedRot = h.localRotation; }

    void Toggle()
    {
        if (hinge == null) return;
        open = !open;
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Rotate(open ? openAngle : 0f));
    }

    IEnumerator Rotate(float target)
    {
        Quaternion from = hinge.localRotation, to = closedRot * Quaternion.Euler(0, target, 0);
        for (float t = 0; t < 1f; t += Time.deltaTime / duration)
        {
            hinge.localRotation = Quaternion.Slerp(from, to, t);
            yield return null;
        }
        hinge.localRotation = to;
    }
}