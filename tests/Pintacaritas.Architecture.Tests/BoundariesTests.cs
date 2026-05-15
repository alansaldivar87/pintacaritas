using System.Reflection;
using NetArchTest.Rules;
using Pintacaritas.SharedKernel;

namespace Pintacaritas.Architecture.Tests;

public sealed class BoundariesTests
{
    private static readonly Assembly SharedKernel = typeof(Money).Assembly;

    [Fact]
    public void SharedKernel_Does_Not_Reference_EntityFrameworkCore()
    {
        var result = Types.InAssembly(SharedKernel)
            .Should()
            .NotHaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }

    [Fact]
    public void SharedKernel_Does_Not_Reference_Polly_Or_Http()
    {
        var result = Types.InAssembly(SharedKernel)
            .Should()
            .NotHaveDependencyOnAny("Polly", "System.Net.Http")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }

    [Fact]
    public void SharedKernel_Does_Not_Reference_AspNetCore()
    {
        var result = Types.InAssembly(SharedKernel)
            .Should()
            .NotHaveDependencyOn("Microsoft.AspNetCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }

    [Fact]
    public void ValueObjects_Are_Sealed()
    {
        var result = Types.InAssembly(SharedKernel)
            .That()
            .Inherit(typeof(Pintacaritas.SharedKernel.Domain.ValueObject))
            .And()
            .AreNotAbstract()
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }
}
