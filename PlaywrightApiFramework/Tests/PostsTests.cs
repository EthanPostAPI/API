using NUnit.Framework;
using PlaywrightApiFramework.Clients;
using PlaywrightApiFramework.Helpers;
using PlaywrightApiFramework.Models;

namespace PlaywrightApiFramework.Tests;

[TestFixture]
[Category("Posts")]
public class PostsTests : BaseTest
{
    private static Post NewPost(int userId = 1) => new()
    {
        UserId = userId,
        Title  = "Automated Test Post",
        Body   = "Created by Playwright API framework."
    };

    // -------------------------------------------------------------------------
    // GET /posts
    // -------------------------------------------------------------------------

    [Test]
    public async Task GetAllPosts_Returns200AndHundredItems()
    {
        var response = await Api.GetAsync("/posts");

        response.ShouldHaveStatus(200);

        var posts = await ApiClient.DeserializeAsync<List<Post>>(response);

        Assert.That(posts, Has.Count.EqualTo(100),
            "JSONPlaceholder always returns 100 posts.");
    }

    // -------------------------------------------------------------------------
    // POST /posts
    // -------------------------------------------------------------------------

    [Test]
    public async Task CreatePost_ValidPayload_Returns201WithId()
    {
        var response = await Api.PostAsync("/posts", NewPost());

        response.ShouldHaveStatus(201);

        var created = await ApiClient.DeserializeAsync<Post>(response);

        Assert.That(created.Id,    Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Automated Test Post"));
    }

    // -------------------------------------------------------------------------
    // PUT /posts/{id}
    // -------------------------------------------------------------------------

    [Test]
    public async Task UpdatePost_ValidPayload_Returns200WithUpdatedData()
    {
        var updated = NewPost() with { Title = "Updated Title" };
        var response = await Api.PutAsync("/posts/1", updated);

        response.ShouldHaveStatus(200);

        var post = await ApiClient.DeserializeAsync<Post>(response);

        Assert.That(post.Title, Is.EqualTo("Updated Title"));
    }

    // -------------------------------------------------------------------------
    // PATCH /posts/{id}
    // -------------------------------------------------------------------------

    [Test]
    public async Task PatchPost_TitleOnly_Returns200()
    {
        var patch    = new { title = "Patched Title" };
        var response = await Api.PatchAsync("/posts/1", patch);

        response.ShouldHaveStatus(200);

        var post = await ApiClient.DeserializeAsync<Post>(response);

        Assert.That(post.Title, Is.EqualTo("Patched Title"));
    }

    // -------------------------------------------------------------------------
    // DELETE /posts/{id}
    // -------------------------------------------------------------------------

    [Test]
    public async Task DeletePost_ExistingId_Returns200()
    {
        var response = await Api.DeleteAsync("/posts/1");

        response.ShouldHaveStatus(200);
    }
}
