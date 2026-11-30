// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Extras.AggregateService.Test.Stubs;

namespace Autofac.Extras.AggregateService.Test;

public class ContainerBuilderExtensionsTests
{
    [Fact]
    public void RegisterAggregateService_DeeplyNestedOpenGeneric()
    {
        var builder = new ContainerBuilder();

        // while
        // builder.RegisterAggregateService(typeof(IOpenGenericAggregateWithTypeParameter<IOpenGeneric<>>));
        // is not syntactical legal, the following however is.
        var myTrickyType = typeof(IOpenGenericAggregateWithTypeParameter<>).MakeGenericType(typeof(IOpenGeneric<>));

        var action = new Action(() => builder.RegisterAggregateService(myTrickyType));
        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void RegisterAggregateService_NonInterfaceType()
    {
        var builder = new ContainerBuilder();
        Assert.Throws<ArgumentException>(() => builder.RegisterAggregateService(typeof(MyService)));
    }

    [Fact]
    public void RegisterAggregateService_NullInterfaceType()
    {
        var builder = new ContainerBuilder();
        Assert.Throws<ArgumentNullException>(() => builder.RegisterAggregateService(null!));
    }

    [Fact]
    public void RegisterAggregateService_T_NonInterfaceType()
    {
        var builder = new ContainerBuilder();
        Assert.Throws<ArgumentException>(() => builder.RegisterAggregateService<MyService>());
    }
}
