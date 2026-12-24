namespace Session05.Practical
{
    // Interface = a contract: every insurable object must calculate its own insurance.
    // The call is always the same (CalculateInsurance()), but each class uses its own formula
    public interface IInsurable
    {
        decimal CalculateInsurance();
    }
}
