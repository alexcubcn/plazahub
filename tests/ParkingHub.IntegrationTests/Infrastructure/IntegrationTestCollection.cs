using Xunit;

namespace ParkingHub.IntegrationTests.Infrastructure;

[CollectionDefinition("Integration")]
public class IntegrationTestCollection : ICollectionFixture<ParkingHubWebApplicationFactory> { }
