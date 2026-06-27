using FluentAssertions;
using NUnit.Framework;
using PlaywrightApiTests.Fixtures;
using PlaywrightApiTests.Helpers;
using PlaywrightApiTests.Models;

namespace PlaywrightApiTests.Tests
{
    /// <summary>
    /// Test suite for /posts endpoint.
    /// Covers: happy path, schema validation, CRUD operations,
    /// edge cases, and error path scenarios.
    /// </summary>
    [TestFixture]
    [Category("Posts")]
    public class PostsApiTests : ApiTestBase
    {
        // ── GET ALL POSTS ─────────────────────────────────────────────────────

        [Test]
        [Description("GET /posts should return HTTP 200")]
        public async Task GetAllPosts_ReturnsStatus200()
        {
            var response = await Client.GetAsync("/posts");
            await ResponseAssertions.AssertOkAsync(response);
        }

        [Test]
        [Description("GET /posts should return exactly 100 posts")]
        public async Task GetAllPosts_Returns100Posts()
        {
            var response = await Client.GetAsync("/posts");
            await ResponseAssertions.AssertArrayCountAsync(response, 100);
        }

        [Test]
        [Description("GET /posts response must include Content-Type: application/json")]
        public async Task GetAllPosts_ContentTypeIsJson()
        {
            var response = await Client.GetAsync("/posts");
            await ResponseAssertions.AssertContentTypeJsonAsync(response);
        }

        [Test]
        [Description("GET /posts — each post must contain id, userId, title, body fields")]
        public async Task GetAllPosts_PostsHaveRequiredSchema()
        {
            var posts = await Client.GetAsync<List<Post>>("/posts");

            posts.Should().NotBeNullOrEmpty();
            posts!.ForEach(p =>
            {
                p.Id.Should().BeGreaterThan(0, because: "id must be a positive integer");
                p.UserId.Should().BeGreaterThan(0, because: "userId must be a positive integer");
                p.Title.Should().NotBeNullOrWhiteSpace(because: "title must not be blank");
                p.Body.Should().NotBeNullOrWhiteSpace(because: "body must not be blank");
            });
        }

        // ── GET SINGLE POST ───────────────────────────────────────────────────

        [Test]
        [Description("GET /posts/1 should return the correct post")]
        public async Task GetPostById_ReturnsCorrectPost()
        {
            var post = await Client.GetAsync<Post>("/posts/1");

            post.Should().NotBeNull();
            post!.Id.Should().Be(1);
            post.UserId.Should().BeGreaterThan(0);
            post.Title.Should().NotBeNullOrWhiteSpace();
        }

        [Test]
        [Description("GET /posts/999 — non-existent ID should return HTTP 404")]
        public async Task GetPostById_NonExistentId_Returns404()
        {
            var response = await Client.GetAsync("/posts/999");
            await ResponseAssertions.AssertNotFoundAsync(response);
        }

        [Test]
        [Description("GET /posts/1/comments should return comments for post 1")]
        public async Task GetPostComments_ReturnsCommentsForPost()
        {
            var comments = await Client.GetAsync<List<Comment>>("/posts/1/comments");

            comments.Should().NotBeNullOrEmpty();
            comments!.ForEach(c =>
            {
                c.PostId.Should().Be(1, because: "all comments must belong to post 1");
                c.Email.Should().Contain("@", because: "email must be a valid format");
            });
        }

        // ── POST - CREATE ─────────────────────────────────────────────────────

        [Test]
        [Description("POST /posts should create a new post and return HTTP 201")]
        public async Task CreatePost_ReturnsStatus201()
        {
            var payload = new CreatePostRequest
            {
                Title  = "Playwright C# API Test Automation",
                Body   = "Automated via Playwright with NUnit and FluentAssertions",
                UserId = 1
            };

            var response = await Client.PostAsync("/posts", payload);
            await ResponseAssertions.AssertCreatedAsync(response);
        }

        [Test]
        [Description("POST /posts — response body must echo back title and body")]
        public async Task CreatePost_ResponseBodyMatchesPayload()
        {
            var payload = new CreatePostRequest
            {
                Title  = "Test Post Title",
                Body   = "Test post body content",
                UserId = 1
            };

            var created = await Client.PostAsync<Post>("/posts", payload);

            created.Should().NotBeNull();
            created!.Title.Should().Be(payload.Title);
            created.Body.Should().Be(payload.Body);
            created.UserId.Should().Be(payload.UserId);
            created.Id.Should().BeGreaterThan(0, because: "server must assign a new ID");
        }

        // ── PUT - FULL UPDATE ─────────────────────────────────────────────────

        [Test]
        [Description("PUT /posts/1 should fully update a post and return HTTP 200")]
        public async Task UpdatePost_Put_ReturnsStatus200()
        {
            var payload = new CreatePostRequest
            {
                Title  = "Updated Post Title",
                Body   = "Updated post body",
                UserId = 1
            };

            var response = await Client.PutAsync("/posts/1", payload);
            await ResponseAssertions.AssertOkAsync(response);
        }

        [Test]
        [Description("PUT /posts/1 response body must reflect updated values")]
        public async Task UpdatePost_Put_ResponseBodyReflectsUpdate()
        {
            var payload = new CreatePostRequest
            {
                Title  = "PUT Updated Title",
                Body   = "PUT Updated Body",
                UserId = 1
            };

            var response = await Client.PutAsync("/posts/1", payload);
            var updated  = await Client.DeserializeAsync<Post>(response);

            updated.Should().NotBeNull();
            updated!.Title.Should().Be("PUT Updated Title");
            updated.Body.Should().Be("PUT Updated Body");
            updated.Id.Should().Be(1);
        }

        // ── PATCH - PARTIAL UPDATE ────────────────────────────────────────────

        [Test]
        [Description("PATCH /posts/1 should partially update a post and return HTTP 200")]
        public async Task UpdatePost_Patch_ReturnsStatus200()
        {
            var payload = new { title = "Patched Title Only" };

            var response = await Client.PatchAsync("/posts/1", payload);
            await ResponseAssertions.AssertOkAsync(response);
        }

        // ── DELETE ────────────────────────────────────────────────────────────

        [Test]
        [Description("DELETE /posts/1 should return HTTP 200")]
        public async Task DeletePost_ReturnsStatus200()
        {
            var response = await Client.DeleteAsync("/posts/1");
            await ResponseAssertions.AssertOkAsync(response);
        }

        // ── FILTER / QUERY ────────────────────────────────────────────────────

        [Test]
        [Description("GET /posts?userId=1 should return only posts belonging to user 1")]
        public async Task GetPostsByUserId_ReturnsFilteredPosts()
        {
            var posts = await Client.GetAsync<List<Post>>("/posts?userId=1");

            posts.Should().NotBeNullOrEmpty();
            posts!.ForEach(p =>
                p.UserId.Should().Be(1, because: "filter userId=1 must return only user 1's posts"));
        }
    }
}
