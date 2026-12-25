// Backpack.cs — sac plateau, déchets mis à la même taille
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Backpack : MonoBehaviour
{
    public static Backpack Instance { get; private set; }

    [SerializeField] int capacity = 6;
    [SerializeField] InputActionReference toggleAction;   // TriVRInput/Game/ToggleBag
    [SerializeField] GameObject bagVisual;
    [SerializeField] Transform[] slots;
    [SerializeField] Transform head;                     // Main Camera du rig
    [SerializeField] Vector3 offset = new(0f, -0.45f, 0.55f); // devant, à hauteur de ventre
    [SerializeField] TMP_Text counterText;
    [SerializeField] float slotSize = 0.22f;             // taille max d'un déchet dans le sac (m)

    readonly List<WasteItem> items = new();
    readonly Dictionary<WasteItem, Vector3> originalScale = new();
    readonly Dictionary<WasteItem, float> naturalSize = new();
    public bool IsOpen { get; private set; }
    public bool IsFull => items.Count >= capacity;

    void Awake() { Instance = this; }
    void Start() { SetOpen(false); Refresh(); }

    void OnEnable()
    {
        toggleAction.action.Enable();
        toggleAction.action.performed += OnToggle;
    }
    void OnDisable() => toggleAction.action.performed -= OnToggle;
    void OnToggle(InputAction.CallbackContext _) => SetOpen(!IsOpen);

    public void SetOpen(bool open)
    {
        IsOpen = open;
        if (open) PlaceInFrontOfPlayer();
        bagVisual.SetActive(open);
        counterText.gameObject.SetActive(open);
        foreach (var w in items) w.gameObject.SetActive(open);
    }

    void PlaceInFrontOfPlayer()
    {
        Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        Quaternion yaw = Quaternion.LookRotation(fwd, Vector3.up);
        transform.SetPositionAndRotation(head.position + yaw * offset, yaw);
    }

    public void Add(WasteItem w)
    {
        // mémorise la vraie taille avant de le ranger
        originalScale[w] = w.transform.localScale;
        naturalSize[w] = MaxSize(w);
        items.Add(w);
        w.PutInBag();
        if (GameManager.Instance != null) GameManager.Instance.OnWasteCollected(w);
        Refresh();
        w.gameObject.SetActive(IsOpen);
    }

    public void Remove(WasteItem w)
    {
        items.Remove(w);
        w.transform.SetParent(null, true);
        if (originalScale.TryGetValue(w, out var s)) w.transform.localScale = s;  // reprend sa taille
        originalScale.Remove(w);
        naturalSize.Remove(w);
        Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < items.Count; i++)
        {
            var w = items[i];
            var t = w.transform;
            t.SetParent(slots[i % slots.Length], false);
            t.localRotation = Quaternion.identity;
            float factor = naturalSize[w] > 0.001f ? Mathf.Min(1f, slotSize / naturalSize[w]) : 1f;
            t.localScale = originalScale[w] * factor;
            t.localPosition = Vector3.up * 0.03f;
        }
        counterText.text = $"{items.Count} / {capacity}";
    }

    // plus grande dimension du déchet, en mètres
    static float MaxSize(WasteItem w)
    {
        var rs = w.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return 0f;
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return Mathf.Max(b.size.x, b.size.y, b.size.z);
    }
}