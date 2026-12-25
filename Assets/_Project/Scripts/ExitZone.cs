// ExitZone.cs — la sortie ne compte qu'après être entré dans l'école
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ExitZone : MonoBehaviour
{
    [SerializeField] Transform head;          // Main Camera du rig
    [SerializeField] EndPanel endPanel;
    [SerializeField] Collider insideZone;     // zone dans le hall : "le joueur est bien entré"
    Collider zone;
    bool armed;                               // vrai une fois le joueur entré

    void Awake() => zone = GetComponent<Collider>();

    void Update()
    {
        if (GameManager.Instance.IsOver) return;
        if (!armed && insideZone != null && insideZone.bounds.Contains(head.position))
        {
            armed = true;
            if (Feedback.Instance != null)
                Feedback.Instance.ShowInfo("C'est parti ! Ramasse les déchets et trie-les.", 4f);
        }
        if (armed && zone.bounds.Contains(head.position))
            endPanel.Show(GameManager.Instance.EndGame());
    }
}