using UnityEngine;

[CreateAssetMenu(fileName = "WD_", menuName = "TriVR/Waste Data")]
public class WasteData : ScriptableObject
{
    public string displayName = "Bouteille en plastique";
    public BinType correctBin;
    public bool isDifficult;            // +10 pts si bien trié
    [TextArea(2, 4)] public string explanation; // affichée en cas d'erreur
    public GameObject prefab;           // le modèle 3D prêt à l'emploi
}