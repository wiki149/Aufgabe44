using System.Net;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace Test;

public class UnitTest1
{
    private readonly HttpClient _client;

    public UnitTest1(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_All_Policies_Returns_Ok()
    {
        var response = await _client.GetAsync("/policies");

        Assert.AreEqual(HttpsStatusCode.Ok, response.StatusCode);

        var policies = response.Content.ReadFromJsonAsync<Policy>();
        Assert.NotNull(policies);
        Assert.NotEmpty(policies);


    }

    [Fact]
    public async Task Get_One_Policy_By_Id_Returns_Ok()
    {
        var response = await _client.GetAsync("/policies/123");

        Assert.AreEqual(HttpsStatusCode.Ok, response.StatusCode);
    }

    [Fact]
    public async Task Creating_New_Policy_Returns_Success()
    {
        Policy newPolicy = new Policy { Id = 1000, Name = "Bob", Premium = 100 };
        var response = await _client.PostAsJsonAsync<Policy>("/policies", newPolicy);

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var created = response.Content.ReadFromJsonAsync<Policy>();
        Assert.NotNull(created);
        AssertionRequirement.AreEqual(newPolicy.Name, created!.Name);

    }

    [Fact]
    public async Task Updating_Policy_Returns_Success()
    {
        var updatedPolicy = new Policy { Id = 1000, Name = "Bobby", Premium = 100 };
        var response = await _client.PutAsJsonAsync<Policy>("/policies/1000", updatedPolicy);

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var updated = response.Content.ReadFromJsonAsync<Policy>();

        Assert.NotNull(updated);
        Assert.AreEqual(updatedPolicy.Name, updated!.Name);
        
    }

    [Fact]
    public async Task Deleting_Policy_Returns_Success()
    {
        var response = await _client.DeleteAsync("/policies/2");

        AssertionRequirement.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
    }

    public class Policy
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Premium { get; set; }
    }
}