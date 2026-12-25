public enum BinType { Jaune, Verte, Grise, Compost }

public static class BinNames
{
    public static string Of(BinType t) => t switch
    {
        BinType.Jaune   => "la poubelle jaune (plastique, carton, métal)",
        BinType.Verte   => "la poubelle verte (verre)",
        BinType.Grise   => "la poubelle grise (ordures ménagères)",
        BinType.Compost => "le compost (déchets organiques)",
        _ => t.ToString()
    };
}