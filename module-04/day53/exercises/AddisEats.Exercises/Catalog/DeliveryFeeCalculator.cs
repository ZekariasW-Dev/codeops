namespace AddisEats.Catalog;

public static class DeliveryFeeCalculator
{
    public static decimal DeliveryFee(string area, bool isVip = false)
    {
        if (isVip)
        {
            return 0m;
        }

        return area switch
        {
            "Bole" => 60m,
            "Kazanchis" => 50m,
            "Piassa" => 70m,
            "Merkato" => 65m,
            _ => 80m
        };
    }
}
