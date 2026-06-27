using FluentAssertions;
using NUnit.Framework;
using PlaywrightApiTests.Fixtures;
using PlaywrightApiTests.Helpers;
using PlaywrightApiTests.Models;

namespace PlaywrightApiTests.Tests
{
    /// <summary>
    /// Test suite for /comments endpoint.
    /// Covers: list retrieval, schema validation, filtering by postId, edge cases.
    /// </summary>
    [TestFixture]
    [Category("Comments")]
    public class CommentsApiTests : ApiTestBase
    {
        [Test]
        [Description("GET /comments should return HTTP 200")]
        public async Task GetAllComments_ReturnsStatus200()
        {
            var response = await Client.GetAsync("/comments");
            await ResponseAssertions.AssertOkAsync(response);
        }

        [Test]
        [Description("GET /comments should return exactly 500 comments")]
        public async Task GetAllComments_Returns500Comments()
        {
            var response = await Client.GetAsync("/comments");
            await ResponseAssertions.AssertArrayCountAsync(response, 500);
        }

        [Test]
        [Description("GET /comments response must have Content-Type: application/json")]
        public async Task GetAllComments_ContentTypeIsJson()
        {
            var response = await Client.GetAsync("/comments");
            await ResponseAssertions.AssertContentTypeJsonAsync(response);
        }

        [Test]
        [Description("GET /comments — every comment must have id, postId, name, email, body")]
        public async Task GetAllComments_CommentsHaveRequiredSchema()
        {
            var comments = await Client.GetAsync<List<Comment>>("/comments");

            comments.Should().NotBeNullOrEmpty();
            comments!.ForEach(c =>
            {
                c.Id.Should().BeGreaterThan(0, because: "id must be a positive integer");
                c.PostId.Should().BeGreaterThan(0, because: "postId must reference a valid post");
                c.Name.Should().NotBeNullOrWhiteSpace(because: "name must not be blank");
                c.Email.Should().Contain("@", because: "email must be a valid format");
                c.Body.Should().NotBeNullOrWhiteSpace(because: "body must not be blank");
            });
        }

        [Test]
        [Description("GET /comments/1 should return comment with ID 1")]
        public async Task GetCommentById_ReturnsCorrectComment()
        {
            var comment = await Client.GetAsync<Comment>("/comments/1");

            comment.Should().NotBeNull();
            comment!.Id.Should().Be(1);
            comment.PostId.Should().BeGreaterThan(0);
            comment.Email.Should().Contain("@");
        }

        [Test]
        [Description("GET /comments/9999 — non-existent comment should return HTTP 404")]
        public async Task GetCommentById_NonExistentId_Returns404()
        {
            var response = await Client.GetAsync("/comments/9999");
            await ResponseAssertions.AssertNotFoundAsync(response);
        }

        [Test]
        [Description("GET /comments?postId=1 — all returned comments must belong to post 1")]
        public async Task GetCommentsByPostId_ReturnsOnlyFilteredComments()
        {
            var comments = await Client.GetAsync<List<Comment>>("/comments?postId=1");

            comments.Should().NotBeNullOrEmpty(because: "post 1 should have comments");
            comments!.ForEach(c =>
                c.PostId.Should().Be(1, because: "filter postId=1 must only return comments for post 1"));
        }

        [Test]
        [Description("GET /comments?postId=1 — every comment email must be valid format")]
        public async Task GetCommentsByPostId_AllEmailsAreValid()
        {
            var comments = await Client.GetAsync<List<Comment>>("/comments?postId=1");

            comments!.ForEach(c =>
            {
                c.Email.Should().Contain("@");
                var parts = c.Email.Split('@');
                parts[1].Should().Contain(".", because: "email domain must contain a dot");
            });
        }

        [Test]
        [Description("GET /comments — postId values must be between 1 and 100")]
        public async Task GetAllComments_PostIdValuesAreWithinRange()
        {
            var comments = await Client.GetAsync<List<Comment>>("/comments");

            comments!.ForEach(c =>
                c.PostId.Should().BeInRange(1, 100,
                    because: "postId must reference a valid post (1–100)"));
        }
    }
}
