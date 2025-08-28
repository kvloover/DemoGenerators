using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DemoGenerators.SourceGenerators.Extensions;

public static class StringBuilderExtensions
{
    // TODO: replace with indent aware appendline implementation
    public static string FormatCode(this StringBuilder code)
    {
        var tree = CSharpSyntaxTree.ParseText(code.ToString());
        var root = tree.GetRoot().NormalizeWhitespace();
        var ret = root.ToFullString();
        return ret;
    }
}