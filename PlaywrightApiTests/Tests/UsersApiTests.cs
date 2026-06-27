using FluentAssertions;
using NUnit.Framework;
using PlaywrightApiTests.Fixtures;
using PlaywrightApiTests.Helpers;
using PlaywrightApiTests.Models;

namespace PlaywrightApiTests.Tests
{
    /// <summary>
    /// Test suite for /users endpoint.
    /// Covers: schema validation, data integrity, nested resource access.
    /// </summary>
    [TestFixture]
    [Category("Users")]
    public class UsersApiTests : ApiTestBase
    {
        [Test]
        [Description("GET /users should return HTTP 200")]
        public async Task GetAllUsers_ReturnsStatus200()
        {
            var response = await Client.GetAsync("/users");
            await ResponseAssertions.AssertOkAsync(response);
        }

        [Test]
        [Description("GET /users should return exactly 10 users")]
        public async Task GetAllUsers_Returns10Users()
        {
            var response = await Client.GetAsync("/users");
            await ResponseAssertions.AssertArrayCountAsync(response, 10);
        }

        [Test]
        [Description("GET /users — every user must have name, email, username fields")]
        public async Task GetAllUsers_UsersHaveRequiredSchema()
        {
            var users = await Client.GetAsync<List<User>>("/users");

            users.Should().NotBeNullOrEmpty();
            users!.ForEach(u =>
            {
                u.Id.Should().BeGreaterThan(0);
                u.Name.Should().NotBeNullOrWhiteSpace(because: "name is required");
                u.Username.Should().NotBeNullOrWhiteSpace(because: "username is required");
                u.Email.Should().Contain("@", because: "email must be valid format");
            });
        }

        [Test]
        [Description("GET /users/1 should return user with ID 1")]
        public async Task GetUserById_ReturnsCorrectUser()
        {
            var user = await Client.GetAsync<User>("/users/1");

            user.Should().NotBeNull();
            user!.Id.Should().Be(1);
            user.Name.Should().NotBeNullOrWhiteSpace();
            user.Email.Should().Contain("@");
        }

        [Test]
        [Description("GET /users/999 — non-existent user should return HTTP 404")]
        public async Task GetUserById_NonExistentId_Returns404()
        {
            var response = await Client.GetAsync("/users/999");
            await ResponseAssertions.AssertNotFoundAsync(response);
        }

        [Test]
        [Description("GET /users/1/posts — user's posts must all belong to user 1")]
        public async Task GetUserPosts_AllPostsBelongToUser()
        {
            var posts = await Client.GetAsync<List<Post>>("/users/1/posts");

            posts.Should().NotBeNullOrEmpty(because: "user 1 should have posts");
            posts!.ForEach(p =>
                p.UserId.Should().Be(1, because: "all posts must belong to the requested user"));
        }

        [Test]
        [Description("GET /users/1/todos — todos must all belong to user 1")]
        public async Task GetUserTodos_AllTodosBelongToUser()
        {
            var todos = await Client.GetAsync<List<Todo>>("/users/1/todos");

            todos.Should().NotBeNullOrEmpty();
            todos!.ForEach(t =>
                t.UserId.Should().Be(1, because: "all todos must belong to user 1"));
        }

        [Test]
        [Description("GET /users — all email addresses must contain @ and a domain")]
        public async Task GetAllUsers_AllEmailsAreValid()
        {
            var users = await Client.GetAsync<List<User>>("/users");

            users!.ForEach(u =>
            {
                u.Email.Should().Contain("@");
                var parts = u.Email.Split('@');
                parts.Length.Should().Be(2, because: "email must have exactly one @ symbol");
                parts[1].Should().Contain(".", because: "email domain must contain a dot");
            });
        }
    }
}
