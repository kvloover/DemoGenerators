using System;
using System.Collections.Generic;
using System.Linq;
using DemoGenerators.SourceGenerators.Helpers;

namespace DemoGenerators.SourceGenerators.Extensions;

internal static class EnumerableExtensions
{
    internal static EquatableArray<T> ToEquatableArray<T>(this IEnumerable<T> array)
        where T : IEquatable<T>
        => new EquatableArray<T>(array.ToArray());
    // => array switch 
    // {
    //     EquatableArray<T> equatableArray => equatableArray,
    //     T[] nativeArray => new EquatableArray<T>(nativeArray),
    //     _ => new EquatableArray<T>(array.ToArray())
    // };
}