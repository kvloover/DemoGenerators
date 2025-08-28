using DemoGenerators.Shared.Attributes;
using DemoGenerators.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DemoGenerators.Tests;

public class DecoratorTest
{
    const string DecoratorSource =
        """
        using Unknown.Domain.Interfaces;

        namespace MyNameSpace.Domain;

        [DemoGenerators.Shared.Attributes.GeneratedDecorator]
        public partial class SessionDecoratorBase: ISession
        {
        }
        """;

    const string InterfaceSource =
        """
        namespace Unknown.Domain.Interfaces;
        public interface ISession
        {
            object Save(object obj);
            void Update(object obj);
            int Delete(string query, object[] values);
        }
        """;

    [Fact]
    public Task DecoratedBase_ShouldBeCreated()
    {
        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => !assembly.IsDynamic && !string.IsNullOrWhiteSpace(assembly.Location))
            .Select(assembly => MetadataReference.CreateFromFile(assembly.Location))
            .Concat([
                MetadataReference.CreateFromFile(typeof(DecoratorGenerator).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(GeneratedDecoratorAttribute).Assembly.Location)
            ]);
        
        var compilation = CSharpCompilation.Create("DemoGenerators.Tests.GeneratedAssembly")
            .AddReferences(references)
            .WithOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddSyntaxTrees(CSharpSyntaxTree.ParseText(InterfaceSource))
            .AddSyntaxTrees(CSharpSyntaxTree.ParseText(DecoratorSource));

        IIncrementalGenerator generator = Activator.CreateInstance<DecoratorGenerator>();

        var driver = CSharpGeneratorDriver.Create(generator);
        var result = driver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out var output,
            out _);

        var diagnostics = output.GetDiagnostics();
        Assert.Empty(diagnostics);
        return Verify(result.GetRunResult());
    }
}