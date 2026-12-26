namespace UniSatCom.Retailer.IntegrationTests;

public sealed class SkipIfMissingPostgreSqlFactAttribute : FactAttribute
{
    public SkipIfMissingPostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("UNISATCOM_TEST_POSTGRES_CONNECTION")))
            Skip = "Set UNISATCOM_TEST_POSTGRES_CONNECTION to the isolated unisatcom_test database on loopback port 55434.";
    }
}
