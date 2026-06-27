using FluentAssertions;
using NUnit.Framework;
using PlaywrightApiTests.Fixtures;
using PlaywrightApiTests.Helpers;
using PlaywrightApiTests.Models;

namespace PlaywrightApiTests.Tests
{
    /// <summary>
    /// Test suite for /todos endpoint.
    /// Covers: list retrieval, schema, completion status, filtering, edge cases.
    /// </summary>
    [TestFixture]
    [Category("Todos")]
    public class TodosApiTests : ApiTestBase
    {
        [Test]
        [Description("GET /todos should return HTTP 200")]
        public async Task GetAllTodos_ReturnsStatus200()
        {
            var response = await Client.GetAsync("/todos");
            await ResponseAssertions.AssertOkAsync(response);
        }

        [Test]
        [Description("GET /todos should return exactly 200 todos")]
        public async Task GetAllTodos_Returns200Todos()
        {
            var response = await Client.GetAsync("/todos");
            await ResponseAssertions.AssertArrayCountAsync(response, 200);
        }

        [Test]
        [Description("GET /todos — every todo must have id, userId, title, completed fields")]
        public async Task GetAllTodos_TodosHaveRequiredSchema()
        {
            var todos = await Client.GetAsync<List<Todo>>("/todos");

            todos.Should().NotBeNullOrEmpty();
            todos!.ForEach(t =>
            {
                t.Id.Should().BeGreaterThan(0);
                t.UserId.Should().BeGreaterThan(0);
                t.Title.Should().NotBeNullOrWhiteSpace(because: "title must not be blank");
                // completed is a bool — no null check needed, just ensure it deserialises
            });
        }

        [Test]
        [Description("GET /todos/1 should return todo with ID 1")]
        public async Task GetTodoById_ReturnsCorrectTodo()
        {
            var todo = await Client.GetAsync<Todo>("/todos/1");

            todo.Should().NotBeNull();
            todo!.Id.Should().Be(1);
            todo.UserId.Should().BeGreaterThan(0);
            todo.Title.Should().NotBeNullOrWhiteSpace();
        }

        [Test]
        [Description("GET /todos/9999 — non-existent todo should return HTTP 404")]
        public async Task GetTodoById_NonExistentId_Returns404()
        {
            var response = await Client.GetAsync("/todos/9999");
            await ResponseAssertions.AssertNotFoundAsync(response);
        }

        [Test]
        [Description("GET /todos?completed=true — all returned todos must be completed")]
        public async Task GetTodosByCompleted_True_ReturnsOnlyCompletedTodos()
        {
            var todos = await Client.GetAsync<List<Todo>>("/todos?completed=true");

            todos.Should().NotBeNullOrEmpty();
            todos!.ForEach(t =>
                t.Completed.Should().BeTrue(because: "filter completed=true must only return completed todos"));
        }

        [Test]
        [Description("GET /todos?completed=false — all returned todos must be incomplete")]
        public async Task GetTodosByCompleted_False_ReturnsOnlyIncompleteTodos()
        {
            var todos = await Client.GetAsync<List<Todo>>("/todos?completed=false");

            todos.Should().NotBeNullOrEmpty();
            todos!.ForEach(t =>
                t.Completed.Should().BeFalse(because: "filter completed=false must only return incomplete todos"));
        }

        [Test]
        [Description("GET /todos?userId=1 — all returned todos must belong to user 1")]
        public async Task GetTodosByUserId_ReturnsOnlyUserTodos()
        {
            var todos = await Client.GetAsync<List<Todo>>("/todos?userId=1");

            todos.Should().NotBeNullOrEmpty();
            todos!.ForEach(t =>
                t.UserId.Should().Be(1, because: "filter userId=1 must only return todos for user 1"));
        }

        [Test]
        [Description("GET /todos — dataset must contain both completed and incomplete todos")]
        public async Task GetAllTodos_ContainsBothCompletedAndIncompleteTodos()
        {
            var todos = await Client.GetAsync<List<Todo>>("/todos");

            var completed   = todos!.Count(t => t.Completed);
            var incomplete  = todos.Count(t => !t.Completed);

            completed.Should().BeGreaterThan(0, because: "there should be some completed todos");
            incomplete.Should().BeGreaterThan(0, because: "there should be some incomplete todos");
        }
    }
}
