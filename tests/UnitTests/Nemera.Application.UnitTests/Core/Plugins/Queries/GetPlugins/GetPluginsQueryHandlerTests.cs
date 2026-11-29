#region ========================================================================= USING =====================================================================================
using Nemera.Application.Common.DataAccess.Entities.Plugins;
using Nemera.Application.Common.DataAccess.Repositories.Plugins;
using Nemera.Application.Common.DataAccess.UoW;
using Nemera.Application.Common.DTO.Filtering;
using Nemera.Application.Common.Infrastructure.Plugins;
using Nemera.Application.Core.Plugins.Queries.GetPlugins;
using Nemera.Application.Fixtures.Common.DataAccess.Entities.Plugins;
using Nemera.Application.Fixtures.Common.DTO.Pagination;
using Nemera.Application.Fixtures.Core.Plugins.Queries.GetPlugins;
using Nemera.Contracts.Responses.Plugins;
using Nemera.Domain.Common.Primitives;
using NSubstitute;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
#endregion

namespace Nemera.Application.UnitTests.Core.Plugins.Queries.GetPlugins;

/// <summary>
/// Contains unit tests for the <see cref="GetPluginsQueryHandler"/> class.
/// </summary>
[ExcludeFromCodeCoverage]
public class GetPluginsQueryHandlerTests
{
    private readonly IUnitOfWork _mockUnitOfWork;
    private readonly IPluginRepository _mockPluginRepository;
    private readonly IPluginManager _mockPluginManager;
    private readonly GetPluginsQueryHandler _sut;
    private readonly GetPluginsQueryFixture _getPluginsQueryFixture = new();
    private readonly PluginEntityFixture _pluginEntityFixture = new();
    private readonly PaginatedResultDtoFixture<PluginEntity> _paginatedResultDtoFixture = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="GetPluginsQueryHandlerTests"/> class.
    /// </summary>
    public GetPluginsQueryHandlerTests()
    {
        _mockUnitOfWork = Substitute.For<IUnitOfWork>();
        _mockUnitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(Result.Success);
        _mockPluginRepository = Substitute.For<IPluginRepository>();
        _mockUnitOfWork.PluginRepository.Returns(_mockPluginRepository);
        _mockPluginManager = Substitute.For<IPluginManager>();
        _sut = new GetPluginsQueryHandler(_mockUnitOfWork, _mockPluginManager);
    }

    [Fact]
    public async Task HandleAsync_WhenCalled_ShouldReturnAllDetectedPlugins()
    {
        // Arrange
        List<PluginEntity> plugins = [_pluginEntityFixture.Create(), _pluginEntityFixture.Create()];
        _mockPluginRepository.GetAllAsync<BaseFilterDto>(cancellationToken: Arg.Any<CancellationToken>())
            .Returns(Result.From(_paginatedResultDtoFixture.Create(data: plugins, currentPage: 1, perPage: plugins.Count, count: plugins.Count, numberOfPages: 1)));

        // Act
        Result<IReadOnlyList<PluginResponse>> result = await _sut.HandleAsync(_getPluginsQueryFixture.Create(), CancellationToken.None);

        // Assert
        Assert.False(result.IsFailure);
        Assert.Equal(2, result.Value.Count);
        Assert.Equal(plugins[0].Name, result.Value[0].Name);
        Assert.Equal(plugins[0].Id, result.Value[0].Id);
    }

    [Fact]
    public async Task HandleAsync_WhenPluginIsOfficial_ShouldReturnItAsOfficial()
    {
        // Arrange
        PluginEntity plugin = _pluginEntityFixture.Create();
        _mockPluginRepository.GetAllAsync<BaseFilterDto>(cancellationToken: Arg.Any<CancellationToken>())
            .Returns(Result.From(_paginatedResultDtoFixture.Create(data: [plugin], currentPage: 1, perPage: 1, count: 1, numberOfPages: 1)));
        _mockPluginManager.IsOfficial(plugin.Id).Returns(true);

        // Act
        Result<IReadOnlyList<PluginResponse>> result = await _sut.HandleAsync(_getPluginsQueryFixture.Create(), CancellationToken.None);

        // Assert
        Assert.False(result.IsFailure);
        PluginResponse response = Assert.Single(result.Value);
        Assert.True(response.IsOfficial);
    }

    [Fact]
    public async Task HandleAsync_WhenPluginIsNotOfficial_ShouldReturnItAsNotOfficial()
    {
        // Arrange
        PluginEntity plugin = _pluginEntityFixture.Create();
        _mockPluginRepository.GetAllAsync<BaseFilterDto>(cancellationToken: Arg.Any<CancellationToken>())
            .Returns(Result.From(_paginatedResultDtoFixture.Create(data: [plugin], currentPage: 1, perPage: 1, count: 1, numberOfPages: 1)));
        _mockPluginManager.IsOfficial(plugin.Id).Returns(false);

        // Act
        Result<IReadOnlyList<PluginResponse>> result = await _sut.HandleAsync(_getPluginsQueryFixture.Create(), CancellationToken.None);

        // Assert
        Assert.False(result.IsFailure);
        PluginResponse response = Assert.Single(result.Value);
        Assert.False(response.IsOfficial);
    }

    [Fact]
    public async Task HandleAsync_WhenRepositoryReturnsError_ShouldReturnError()
    {
        // Arrange
        _mockPluginRepository.GetAllAsync<BaseFilterDto>(cancellationToken: Arg.Any<CancellationToken>())
            .Returns(Error.Failure(description: "Failed to get plugins"));

        // Act
        Result<IReadOnlyList<PluginResponse>> result = await _sut.HandleAsync(_getPluginsQueryFixture.Create(), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }
}
