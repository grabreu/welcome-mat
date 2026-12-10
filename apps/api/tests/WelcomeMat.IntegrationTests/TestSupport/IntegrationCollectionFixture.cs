namespace WelcomeMat.IntegrationTests.TestSupport;

[CollectionDefinition(nameof(IntegrationCollectionFixture))]
public class IntegrationCollectionFixture : ICollectionFixture<CustomWebApplicationFactory>;
