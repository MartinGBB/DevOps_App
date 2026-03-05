namespace AppCalculations;

public class DiscountCalculator
{
    // Simple method: if the purchase is over 100, apply a 10% discount.
    public double Calculate(double purchaseValue)
    {
        if (purchaseValue < 100)
        {
            return purchaseValue - (purchaseValue * 0.10);
        }
        
        return purchaseValue;
    }
}