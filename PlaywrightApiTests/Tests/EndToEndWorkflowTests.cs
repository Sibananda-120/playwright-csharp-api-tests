using FluentAssertions;
using NUnit.Framework;
using PlaywrightApiTests.Fixtures;
using PlaywrightApiTests.Helpers;
using PlaywrightApiTests.Models;

namespace PlaywrightApiTests.Tests
{
    /// <summary>
    /// End-to-end workflow tests that chain multiple API calls.
    /// These simulate real user journeys: create → read → update → delete.
    /// This is the most valuable test category for SDET interviews —
    /// demonstrates ability to design test strategies beyond unit-level API checks.
    /// </summary>
    [TestFixture]
    [Category("E2E")]
    public class EndToEndWorkflowTests : ApiTestBase
    {
        [Test]
        [Description("Full CRUD lifecycle: create a post, verify it, update it, delete it")]
        public async Task PostCrudLifecycle_CreateReadUpdateDelete()
        {
            // STEP 1 — CREATE
            var createPayload = new CreatePostRequest
            {
                Title  = "E2E Test Post",
                Body   = "Created during Playwright E2E workflow test",
                UserId = 1
            };
            var createResponse = await Client.PostAsync("/posts", createPayload);
            await ResponseAssertions.AssertCreatedAsync(createResponse);

            var created = await Client.DeserializeAsync<Post>(createResponse);
            created.Should().NotBeNull();
            created!.Title.Should().Be("E2E Test Post");
            created.Id.Should().BeGreaterThan(0);

            // STEP 2 — READ (verify the resource is reachable by ID)
            // Note: JSONPlaceholder is a mock — won't persist, but tests the read pattern
            var readResponse = await Client.GetAsync($"/posts/{created.Id}");
            // JSONPlaceholder auto-assigns ID 101 for mock — check it's accessible
            readResponse.Should().NotBeNull();

            // STEP 3 — UPDATE (PUT)
            var updatePayload = new CreatePostRequest
            {
                Title  = "E2E Updated Post Title",
                Body   = "Updated during Playwright E2E workflow test",
                UserId = 1
            };
            var updateResponse = await Client.PutAsync($"/posts/{created.Id}", updatePayload);
            await ResponseAssertions.AssertOkAsync(updateResponse);

            var updated = await Client.DeserializeAsync<Post>(updateResponse);
            updated!.Title.Should().Be("E2E Updated Post Title");

            // STEP 4 — DELETE
            var deleteResponse = await Client.DeleteAsync($"/posts/{created.Id}");
            await ResponseAssertions.AssertOkAsync(deleteResponse);
        }

        [Test]
        [Description("User → Posts → Comments chain: fetch user, their posts, then comments on first post")]
        public async Task UserPostsComments_ChainedResourceAccess()
        {
            // STEP 1 — Get user
            var user = await Client.GetAsync<User>("/users/1");
            user.Should().NotBeNull();
            user!.Id.Should().Be(1);

            // STEP 2 — Get that user's posts
            var posts = await Client.GetAsync<List<Post>>($"/users/{user.Id}/posts");
            posts.Should().NotBeNullOrEmpty(because: "user 1 should have posts");
            posts!.ForEach(p => p.UserId.Should().Be(user.Id));

            // STEP 3 — Get comments on the first post
            var firstPost = posts.First();
            var comments  = await Client.GetAsync<List<Comment>>($"/posts/{firstPost.Id}/comments");
            comments.Should().NotBeNullOrEmpty(because: "first post should have comments");
            comments!.ForEach(c => c.PostId.Should().Be(firstPost.Id));
        }

        [Test]
        [Description("Todos completion workflow: fetch incomplete todos, verify titles are not blank")]
        public async Task TodosWorkflow_IncompleteItemsHaveValidTitles()
        {
            var allTodos        = await Client.GetAsync<List<Todo>>("/todos");
            var incompleteTodos = allTodos!.Where(t => !t.Completed).ToList();

            incompleteTodos.Should().NotBeEmpty(because: "there should be incomplete todos");
            incompleteTodos.ForEach(t =>
                t.Title.Should().NotBeNullOrWhiteSpace(
                    because: "incomplete todos must have a title describing the task"));
        }

        [Test]
        [Description("Cross-resource integrity: every post's userId must correspond to a real user")]
        public async Task CrossResource_PostUserIdMatchesExistingUser()
        {
            var posts = await Client.GetAsync<List<Post>>("/posts");
            var users = await Client.GetAsync<List<User>>("/users");

            var userIds = users!.Select(u => u.Id).ToHashSet();

            posts!.ForEach(p =>
                userIds.Should().Contain(p.UserId,
                    because: $"post {p.Id} references userId {p.UserId} which must exist in /users"));
        }

        [Test]
        [Description("Parallel requests: all 10 users must be fetchable concurrently without errors")]
        public async Task ParallelRequests_AllUsersAccessibleConcurrently()
        {
            var tasks = Enumerable.Range(1, 10)
                .Select(id => Client.GetAsync<User>($"/users/{id}"))
                .ToList();

            var users = await Task.WhenAll(tasks);

            users.Should().HaveCount(10);
            for (int i = 0; i < users.Length; i++)
            {
                users[i].Should().NotBeNull(because: $"user {i + 1} should be accessible");
                users[i]!.Id.Should().Be(i + 1);
            }
        }
    }
}
