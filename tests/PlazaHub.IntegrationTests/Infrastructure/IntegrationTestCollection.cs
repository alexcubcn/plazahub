using Xunit;

namespace PlazaHub.IntegrationTests.Infrastructure;

[CollectionDefinition("Integration")]
public class IntegrationTestCollection : ICollectionFixture<PlazaHubWebApplicationFactory> { }
