namespace Test.E2E;

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>, ICollectionFixture<E2EWebApplicationFactory>{}