// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Extras.AggregateService.Specification.Test.Stubs;
using NSubstitute;

namespace Autofac.Extras.AggregateService.Specification.Test;

public class CreateInstanceTests
{
    private static IContainer CreateContainer()
    {
        var builder = new ContainerBuilder();
        builder.RegisterInstance(Substitute.For<IMyService>());
        return builder.Build();
    }

    public interface INestedAggregateService
    {
        IMyService MyService
        {
            get;
        }
    }

    [Fact]
    public void CreateInstanceReturnsAggregateForInterfaceType()
    {
        using var container = CreateContainer();
        var instance = AggregateServiceGenerator.CreateInstance(typeof(IAggregateService), container);
        Assert.IsAssignableFrom<IAggregateService>(instance);
    }

    [Fact]
    public void CreateInstanceReturnsAggregateForNestedInterfaceType()
    {
        using var container = CreateContainer();

        var instance = AggregateServiceGenerator.CreateInstance(typeof(INestedAggregateService), container);

        var aggregateService = Assert.IsAssignableFrom<INestedAggregateService>(instance);
        Assert.NotNull(aggregateService.MyService);
    }

    [Fact]
    public void GenericCreateInstanceReturnsAggregateForInterfaceType()
    {
        using var container = CreateContainer();
        var instance = AggregateServiceGenerator.CreateInstance<IAggregateService>(container);
        Assert.IsAssignableFrom<IAggregateService>(instance);
    }
}
