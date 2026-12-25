// WastePuller.cs — visée en cône + diagnostic
using UnityEngine;
using UnityEngine.InputSystem;

public class WastePuller : MonoBehaviour
{
    [SerializeField] InputActionReference trigger;
    [SerializeField] Transform hand;
    [SerializeField] Transform rayOrigin;
    [SerializeField] float maxDistance = 8f;
    [SerializeField] float aimAngle = 20f;
    [SerializeField] float pullSpeed = 3f;
    [SerializeField] float collectDistance = 0.3f;
    [SerializeField] LayerMask hitMask = ~0;

    WasteItem target;
    Rigidbody targetRb;
    bool wasPressed;
    float releaseTimer;

    void Update()
    {
        if (trigger == null || trigger.action == null) { Debug.LogWarning($"{name} : champ Trigger vide"); return; }
        bool pressed = trigger.action.ReadValue<float>() > 0.5f;

        if (target == null)
        {
            if (!pressed) { wasPressed = false; return; }
            bool justPressed = !wasPressed; wasPressed = true;

            if (Backpack.Instance != null && Backpack.Instance.IsFull)
            {
                if (Feedback.Instance != null) Feedback.Instance.ShowInfo("Sac plein ! Va vider ton sac dans les poubelles.");
                return;
            }
            var w = FindBestTarget(justPressed);
            if (w != null)
            {
                target = w;
                targetRb = w.GetComponent<Rigidbody>();
                w.StartPull();
            }
            return;
        }

        if (!pressed)
        {
            releaseTimer += Time.deltaTime;
            if (releaseTimer > 0.25f) { target.CancelPull(); target = null; wasPressed = false; }
            return;
        }
        releaseTimer = 0f;

        Vector3 toHand = hand.position - target.transform.position;
        if (toHand.magnitude < collectDistance)
        {
            if (Backpack.Instance != null) Backpack.Instance.Add(target);
            target = null;
            return;
        }
        targetRb.linearVelocity = toHand.normalized * pullSpeed;
    }

    WasteItem FindBestTarget(bool log)
    {
        var o = rayOrigin != null ? rayOrigin : transform;
        WasteItem best = null;
        float bestScore = float.MaxValue;
        string report = "";
        foreach (var w in FindObjectsByType<WasteItem>())
        {
            if (w.State != WasteState.AuSol) continue;
            var r = w.GetComponentInChildren<Renderer>();
            Vector3 p = r != null ? r.bounds.center : w.transform.position;
            Vector3 dir = p - o.position;
            float dist = dir.magnitude;
            float angle = Vector3.Angle(o.forward, dir);
            float perp = Vector3.Cross(o.forward, dir).magnitude;   // distance entre le déchet et le rayon (m)
            string why = "";
            if (dist > maxDistance) why = "trop loin";
            else if (Vector3.Dot(o.forward, dir) <= 0) why = "derrière";
            else if (angle > aimAngle && perp > 0.7f) why = "hors du cône";
            else if (Physics.Linecast(o.position, p, out var hit, hitMask, QueryTriggerInteraction.Ignore)
                     && hit.collider.GetComponentInParent<WasteItem>() != w
                     && (hit.point - p).magnitude > 0.5f)
                why = "caché par " + hit.collider.name;
            if (log) report += $"\n  {w.name} : {dist:0.0} m, {angle:0}°, à {perp:0.00} m du rayon  {(why == "" ? "OK" : why)}";
            if (why == "" && perp < bestScore) { best = w; bestScore = perp; }
        }
        if (log) Debug.Log($"{name} → choisi : {(best ? best.name : "aucun")}{report}");
        return best;
    }
}