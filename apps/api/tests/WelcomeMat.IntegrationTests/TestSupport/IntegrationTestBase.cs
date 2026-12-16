namespace WelcomeMat.IntegrationTests.TestSupport;

[Collection(nameof(IntegrationCollectionFixture))]
public abstract class IntegrationTestBase(CustomWebApplicationFactory factory) : IAsyncLifetime
{
    protected CustomWebApplicationFactory Factory => factory;

    public ValueTask InitializeAsync()
    {
        return factory.ResetStateAsync();
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
