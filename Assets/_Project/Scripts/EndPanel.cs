// EndPanel.cs — version simplifiée : désactive tout seul les manettes et le déplacement
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPanel : MonoBehaviour
{
    [SerializeField] GameObject panel;       // le Canvas enfant (EndCanvas)
    [SerializeField] TMP_Text resultText;
    [SerializeField] GameObject locomotion;  // XR Origin (XR Rig) > Locomotion

    void Awake() => panel.SetActive(false);

    public void Show(ScoreResult r)
    {
        // Le joueur ne peut plus ramasser, ouvrir le sac ni se déplacer
        foreach (var p in FindObjectsByType<WastePuller>()) p.enabled = false;
        if (Backpack.Instance != null) { Backpack.Instance.SetOpen(false); Backpack.Instance.enabled = false; }
        if (locomotion != null) locomotion.SetActive(false);

        resultText.text =
$@"<size=140%><b>Partie terminée !</b></size>

Déchets récupérés : {r.collected} / {r.total} ({r.PercentCollected:0} %)
Bien triés : {r.good}   +{r.pointsTri}
Déchets difficiles bien triés : {r.goodDifficult}   +{r.bonusDifficiles}
Mal triés : {r.bad}   {r.malus}

Bonus :
Poubelles triées à 100 % : {r.perfectBins}   +{r.bonusPoubelles}
Tous les déchets jetés : +{r.bonusToutJete}
Aucune erreur de tri : +{r.bonusToutesParfaites}

<size=160%><b>SCORE FINAL : {r.final}</b></size>";

        panel.SetActive(true);
    }

    public void Replay() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}