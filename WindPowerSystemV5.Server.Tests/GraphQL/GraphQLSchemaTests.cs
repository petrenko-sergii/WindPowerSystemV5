using HotChocolate;
using HotChocolate.Execution;
using Microsoft.Extensions.DependencyInjection;
using WindPowerSystemV5.Server.Data.GraphQL;
using Xunit.Abstractions;

namespace WindPowerSystemV5.Server.Tests.GraphQL;

public class GraphQLSchemaTests(ITestOutputHelper output)
{
    [Fact]
    public async Task BuildSchema_RegisteredTypes_SchemaIsValid()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddGraphQLServer()
            .AddAuthorization()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddFiltering()
            .AddSorting();
        var provider = services.BuildServiceProvider();

        // Act
        object? schema = null;
        try
        {
            schema = (await provider.GetRequestExecutorAsync()).Schema;
        }
        catch (SchemaException ex)
        {
            foreach (var error in ex.Errors)
            {
                output.WriteLine(error.Message);
                output.WriteLine(string.Join(" | ", error.Extensions.Select(e => $"{e.Key}={e.Value}")));
            }
            throw;
        }

        // Assert
        Assert.NotNull(schema);
    }
}
