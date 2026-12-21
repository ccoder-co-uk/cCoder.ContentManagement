// ---------------------------------------------------------------
// Copyright (c) Paul.Ward@ccoder.co.uk
// ---------------------------------------------------------------

using cCoder.ContentManagement.Exposures.Caching;
using cCoder.Data.Exposures;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace cCoder.ContentManagement.Tests;

public sealed class WebApplicationExtensionsTests
{
    [Fact]
    public void StartContentManagementHostedServices_InitialisesContentManagementCaches()
    {
        // Given
        Mock<ICommonObjectCache> commonObjectCache = new();
        Mock<IMetadataCache> metadataCache = new();
        Mock<IMetadataTypeCache> metadataTypeCache = new();

        metadataTypeCache
            .Setup(cache => cache.Contains("ContentManagement"))
            .Returns(true);

        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Services.AddSingleton(commonObjectCache.Object);
        builder.Services.AddSingleton(metadataCache.Object);
        builder.Services.AddSingleton(metadataTypeCache.Object);

        using WebApplication app = builder.Build();

        // When
        app.StartContentManagementHostedServices();

        // Then
        commonObjectCache.Verify(
            cache => cache.Refresh(),
            Times.Once);

        metadataCache.Verify(
            cache => cache.Rebuild(),
            Times.Once);
    }
}
