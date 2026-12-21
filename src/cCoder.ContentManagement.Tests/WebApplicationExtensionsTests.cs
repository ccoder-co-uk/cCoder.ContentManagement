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

public sealed partial class WebApplicationExtensionsTests
{
    [Fact]
    public void StartContentManagementHostedServices_InitialisesContentManagementCaches()
    {
        // Given
        Mock<ICommonObjectCache> commonObjectCache = new();
        Mock<IMetadataCache> metadataCache = new();
        Mock<IMetadataTypeCache> metadataTypeCache = new();

        metadataTypeCache
            .Setup(expression: cache => cache.Contains(scope: "ContentManagement"))
            .Returns(value: true);

        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Services.AddSingleton(implementationInstance: commonObjectCache.Object);
        builder.Services.AddSingleton(implementationInstance: metadataCache.Object);
        builder.Services.AddSingleton(implementationInstance: metadataTypeCache.Object);

        using WebApplication app = builder.Build();

        // When
        app.StartContentManagementHostedServices();

        // Then
        commonObjectCache.Verify(
            expression: cache => cache.Refresh(),
            times: Times.Once);

        metadataCache.Verify(
            expression: cache => cache.Rebuild(),
            times: Times.Once);
    }
}