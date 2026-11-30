// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Extras.AggregateService.Specification.Test.Stubs;

public interface ISubService : ISuperService
{
    ISomeOtherDependency SomeOtherDependency
    {
        get;
    }
}
