using System.Collections;
using TMPro;
using UnityEngine;

public class Feedback : MonoBehaviour
{
    public static Feedback Instance { get; private set; }

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text pointsText, messageText;
    [SerializeField] Transform head;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip goodClip, badClip;
    [SerializeField] float distance = 1.2f;

    Coroutine hideRoutine;
    float lastInfoTime = -10f;

    void Awake() { Instance = this; panel.SetActive(false); }

    public void ShowGood(WasteData d, int points)
    {
        string bonus = d.isDifficult ? " (bonus déchet difficile +10)" : "";
        Show($"+{points}", $"Bravo ! {d.displayName} va bien dans {BinNames.Of(d.correctBin)}.{bonus}",
             Color.green, 2.5f);
        Play(goodClip);
    }

    public void ShowBad(WasteData d)
    {
        Show("-20", $"Raté ! {d.displayName} va dans {BinNames.Of(d.correctBin)}.\n{d.explanation}",
             Color.red, 6f); // plus long : le joueur doit lire l'explication
        Play(badClip);
    }

    public void ShowInfo(string msg, float duration = 3f)
    {
        if (Time.time - lastInfoTime < 3f) return; // évite de répéter en boucle
        lastInfoTime = Time.time;
        Show("", msg, Color.white, duration);
    }

    void Show(string pts, string msg, Color color, float duration)
    {
        Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        transform.SetPositionAndRotation(head.position + fwd * distance, Quaternion.LookRotation(fwd));
        pointsText.text = pts;
        pointsText.color = color;
        messageText.text = msg;
        panel.SetActive(true);
        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfter(duration));
    }

    IEnumerator HideAfter(float t) { yield return new WaitForSeconds(t); panel.SetActive(false); }
    void Play(AudioClip c) { if (audioSource && c) audioSource.PlayOneShot(c); }
}