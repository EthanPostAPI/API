using NUnit.Framework;
using PlaywrightApiFramework.Clients;
using PlaywrightApiFramework.Helpers;
using PlaywrightApiFramework.Models;

namespace PlaywrightApiFramework.Tests;

[TestFixture]
[Category("Users")]
public class UsersTests : BaseTest
{
    // -------------------------------------------------------------------------
    // GET /users
    // -------------------------------------------------------------------------

    [Test]
    public async Task GetAllUsers_Returns200AndNonEmptyList()
    {
        var response = await Api.GetAsync("/users");

        response.ShouldHaveStatus(200)
                .ShouldHaveHeader("content-type", "application/json");

        var users = await ApiClient.DeserializeAsync<List<User>>(response);

        Assert.That(users, Is.Not.Empty);
        Assert.That(users.All(u => u.Id > 0 && !string.IsNullOrEmpty(u.Email)), Is.True,
            "Every user should have a positive Id and a non-empty email.");
    }

    // -------------------------------------------------------------------------
    // GET /users/{id}
    // -------------------------------------------------------------------------

    [Test]
    [TestCase(1)]
    [TestCase(5)]
    public async Task GetUserById_ValidId_Returns200WithCorrectUser(int userId)
    {
        var response = await Api.GetAsync($"/users/{userId}");

        response.ShouldHaveStatus(200);

        var user = await ApiClient.DeserializeAsync<User>(response);

        Assert.That(user.Id,    Is.EqualTo(userId));
        Assert.That(user.Name,  Is.Not.Empty);
        Assert.That(user.Email, Does.Contain("@"));
    }

    [Test]
    public async Task GetUserById_InvalidId_Returns404()
    {
        var response = await Api.GetAsync("/users/99999");

        response.ShouldHaveStatus(404);
    }

    // -------------------------------------------------------------------------
    // GET /users with query filter
    // -------------------------------------------------------------------------

    [Test]
    public async Task GetUsers_WithUsernameFilter_ReturnsMatchingUsers()
    {
        var response = await Api.GetAsync("/users", new Dictionary<string, object>
        {
            ["username"] = "Bret"
        });

        response.ShouldHaveStatus(200);

        var users = await ApiClient.DeserializeAsync<List<User>>(response);

        Assert.That(users, Has.Count.EqualTo(1));
        Assert.That(users[0].Username, Is.EqualTo("Bret"));
    }
}
