// GameManager.cs
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public const int PtsBon = 50, PtsDifficile = 10, PtsRate = -20,
                     PtsPoubelleParfaite = 50, PtsToutJete = 100, PtsToutesParfaites = 100;

    public int TotalWaste { get; private set; }
    public int Good { get; private set; }
    public int GoodDifficult { get; private set; }
    public int Bad { get; private set; }
    public bool IsOver { get; private set; }
    public int Collected => collected.Count;
    public int Thrown => Good + Bad;

    readonly HashSet<WasteItem> collected = new();
    TrashBin[] bins;

    readonly Dictionary<BinType, int> expectedPerBin = new();

    public void RegisterSpawnedType(BinType t)
    {
        expectedPerBin.TryGetValue(t, out var n);
        expectedPerBin[t] = n + 1;
    }

    void Awake() { Instance = this; }
    void Start() { bins = FindObjectsByType<TrashBin>(); }

    public void RegisterSpawned(int count) => TotalWaste = count;

    public void OnWasteCollected(WasteItem w)
    {
        if (!collected.Add(w)) return; // déjà compté (re-ramassé après une chute)
        if (Collected == TotalWaste)
            Feedback.Instance.ShowInfo(
                "Tu as récupéré tous les déchets ! Trie-les, puis tu peux sortir de l'école.", 5f);
    }

    public void OnWasteThrown(WasteItem w, bool ok)
    {
        if (ok)
        {
            Good++;
            if (w.data.isDifficult) GoodDifficult++;
            Feedback.Instance.ShowGood(w.data, PtsBon + (w.data.isDifficult ? PtsDifficile : 0));
        }
        else
        {
            Bad++;
            Feedback.Instance.ShowBad(w.data);
        }
    }

    public ScoreResult EndGame()
    {
        IsOver = true;
        var r = new ScoreResult
        {
            total = TotalWaste, collected = Collected,
            good = Good, goodDifficult = GoodDifficult, bad = Bad
        };
        foreach (var b in bins)
        {
            expectedPerBin.TryGetValue(b.type, out var exp);
            if (b.IsPerfect(exp)) r.perfectBins++;
        }
        r.allThrown = Thrown == TotalWaste;
        r.allBinsPerfect = Bad == 0 && Good > 0;   // aucune erreur nulle part
        r.Compute();
        return r;
    }
}

[System.Serializable]
public class ScoreResult
{
    public int total, collected, good, goodDifficult, bad, perfectBins;
    public bool allThrown, allBinsPerfect;
    public int pointsTri, bonusDifficiles, malus, bonusPoubelles,
               bonusToutJete, bonusToutesParfaites, final;

    public float PercentCollected => total == 0 ? 0 : 100f * collected / total;

    public void Compute()
    {
        pointsTri            = good * GameManager.PtsBon;
        bonusDifficiles      = goodDifficult * GameManager.PtsDifficile;
        malus                = bad * GameManager.PtsRate; // négatif
        bonusPoubelles       = perfectBins * GameManager.PtsPoubelleParfaite;
        bonusToutJete        = allThrown ? GameManager.PtsToutJete : 0;
        bonusToutesParfaites = allBinsPerfect ? GameManager.PtsToutesParfaites : 0;
        final = pointsTri + bonusDifficiles + malus + bonusPoubelles
              + bonusToutJete + bonusToutesParfaites;
    }
}