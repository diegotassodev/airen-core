using Airen.Admin.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Testcontainers.MySql;
namespace Airen.Admin.Tests.Integracao.Fixture;

[CollectionDefinition("CollectionFixture")]
public class CollectionFixture : ICollectionFixture<MySqlFixture>{}