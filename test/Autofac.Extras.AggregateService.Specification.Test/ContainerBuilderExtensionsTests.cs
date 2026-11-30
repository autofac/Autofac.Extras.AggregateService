// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Extras.AggregateService.Specification.Test.Stubs;
using NSubstitute;

namespace Autofac.Extras.AggregateService.Specification.Test;

public class ContainerBuilderExtensionsTests
{
    [Fact]
    public void RegisterAggregateService_DifferentLifetimeScopes()
    {
        var builder = new ContainerBuilder();
        builder.RegisterAggregateService(typeof(IAggregateService));
        builder.RegisterType<MyService>()
            .As<IMyService>()
            .InstancePerLifetimeScope();
        var container = builder.Build();

        var rootScope = container.Resolve<IAggregateService>();
        var subScope = container.BeginLifetimeScope().Resolve<IAggregateService>();

        Assert.NotSame(subScope.MyService, rootScope.MyService);
    }

    [Fact]
    public void RegisterAggregateService_InterfaceType()
    {
        var builder = new ContainerBuilder();
        builder.RegisterAggregateService(typeof(IAggregateService));
        var container = builder.Build();

        Assert.True(container.IsRegistered<IAggregateService>());
    }

    [Fact]
    public void RegisterAggregateService_PerDependencyScope()
    {
        var builder = new ContainerBuilder();
        builder.RegisterAggregateService<IAggregateService>();
        builder.RegisterInstance(Substitute.For<IMyService>());
        var container = builder.Build();

        var firstInstance = container.Resolve<IAggregateService>();
        var secondInstance = container.Resolve<IAggregateService>();

        Assert.NotSame(secondInstance, firstInstance);
    }

    [Fact]
    public void RegisterAggregateService_T_InterfaceType()
    {
        var builder = new ContainerBuilder();
        builder.RegisterAggregateService<IAggregateService>();
        var container = builder.Build();

        Assert.True(container.IsRegistered<IAggregateService>());
    }
}
