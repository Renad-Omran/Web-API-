using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;
using WebApplication1.Helper;
using WebApplication1.Repositories;
using WebApplication1.Results;
using WebApplication1.Services;

namespace WebApplication1.Tests;

[TestClass]
public sealed class CategoryServiceTests
{
    [TestMethod]
    public void SuccessResult_SetsSuccessStateAndEmptyError()
    {
        var result = Result.Success();

        Assert.IsTrue(result.IsSuccess);
        Assert.IsFalse(result.IsFailure);
        Assert.AreEqual(string.Empty, result.Error);
    }

    [TestMethod]
    public void FailureResult_SetsFailureStateAndError()
    {
        var result = Result.Failure("Something went wrong.");

        Assert.IsFalse(result.IsSuccess);
        Assert.IsTrue(result.IsFailure);
        Assert.AreEqual("Something went wrong.", result.Error);
    }

    [TestMethod]
    public void GenericSuccessResult_StoresValue()
    {
        var result = GenericResult<int>.Success(42);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(42, result.Value);
    }

    [TestMethod]
    public void GenericFailureResult_StoresErrorAndDefaultValue()
    {
        var result = GenericResult<string>.Failure("Category not found.");

        Assert.IsTrue(result.IsFailure);
        Assert.AreEqual("Category not found.", result.Error);
        Assert.IsNull(result.Value);
    }

    [TestMethod]
    public void PaginatedList_CapsPageSizeAtMaximum()
    {
        var page = new PaginatedList<Category> { PageSize = 100 };

        Assert.AreEqual(20, page.PageSize);
    }

    [TestMethod]
    public void PaginatedList_UsesExpectedDefaultsAndStoresData()
    {
        var categories = new[] { new Category { Id = 1, Name = "Books" } };
        var page = new PaginatedList<Category> { Data = categories };

        Assert.AreEqual(1, page.PageNumber);
        Assert.AreEqual(10, page.PageSize);
        Assert.AreEqual(1, page.Data!.Count());
        Assert.AreEqual("Books", page.Data.Single().Name);
    }

    [TestMethod]
    public async Task GetByIdAsync_WhenCategoryDoesNotExist_ReturnsFailure()
    {
        var repository = new FakeCategoryRepository { Category = null };
        var service = CreateService(repository);

        var result = await service.GetByIdAsync(7);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.IsFailure);
        Assert.AreEqual("Category with Id = 7 is not found.", result.Error);
    }

    [TestMethod]
    public async Task GetByIdAsync_WhenCategoryExists_MapsCategoryResponse()
    {
        var repository = new FakeCategoryRepository
        {
            Category = new Category { Id = 3, Name = "Games" }
        };
        var service = CreateService(repository);

        var result = await service.GetByIdAsync(3);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(3, result.Value.Id);
        Assert.AreEqual("Games", result.Value.Name);
    }

    [TestMethod]
    public async Task CreateAsync_DelegatesToRepository()
    {
        var repository = new FakeCategoryRepository();
        var service = CreateService(repository);
        var category = new Category { Id = 4, Name = "Music" };

        var created = await service.CreateAsync(category);

        Assert.AreSame(category, created);
        Assert.AreSame(category, repository.CreatedCategory);
    }

    [TestMethod]
    public async Task DeleteAsync_ReturnsRepositoryResult()
    {
        var repository = new FakeCategoryRepository { DeleteResult = true };
        var service = CreateService(repository);

        var deleted = await service.DeleteAsync(9);

        Assert.IsTrue(deleted);
        Assert.AreEqual(9, repository.DeletedId);
    }

    private static CategoryService CreateService(FakeCategoryRepository repository)
    {
        var mapperConfiguration = new MapperConfiguration(
            configuration => configuration.AddProfile<CategoryProfile>(),
            NullLoggerFactory.Instance);

        return new CategoryService(repository, mapperConfiguration.CreateMapper());
    }

    private sealed class FakeCategoryRepository : IGenericRepositroy<Category>
    {
        public Category? Category { get; init; }
        public Category? CreatedCategory { get; private set; }
        public int DeletedId { get; private set; }
        public bool DeleteResult { get; init; }

        public Task<IEnumerable<Category>> GetAllAsync()
            => Task.FromResult<IEnumerable<Category>>(Array.Empty<Category>());

        public Task<Category> GetByIdAsync(int id)
            => Task.FromResult(Category!);

        public Task<Category> CreateAsync(Category entity)
        {
            CreatedCategory = entity;
            return Task.FromResult(entity);
        }

        public Task<bool> UpdateAsync(Category entity)
            => Task.FromResult(true);

        public Task<bool> DeleteAsync(int id)
        {
            DeletedId = id;
            return Task.FromResult(DeleteResult);
        }
    }
}
