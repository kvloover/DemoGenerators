using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using DemoGenerators.SourceGenerators.Extensions;
using DemoGenerators.SourceGenerators.Helpers;
using DemoGenerators.SourceGenerators.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DemoGenerators.SourceGenerators;

[Generator]
public class DecoratorGenerator : IIncrementalGenerator
{
    private string DecoratorAttribute 
        => "DemoGenerators.Shared.Attributes.GeneratedDecoratorAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var classDeclarations = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                fullyQualifiedMetadataName: DecoratorAttribute,
                predicate: static (s, _) => true,
                transform: static (ctx, _) => GetTargetForGeneration(ctx))
            .Where(static m => m is not null);

        context.RegisterSourceOutput(
            classDeclarations.Collect(),
            GenerateOutput
        );
    }

    private static DecoratedClassData GetTargetForGeneration(GeneratorAttributeSyntaxContext context)
    {
        var classDeclaration = context.TargetNode as ClassDeclarationSyntax;
        if (classDeclaration is null)
            return null;

        var className = context.TargetSymbol.Name;
        var typed = context.TargetSymbol as INamedTypeSymbol;
        var interfaces = typed.Interfaces;

        var namespaceString = classDeclaration.Parent switch
        {
            NamespaceDeclarationSyntax ns => ns.Name.ToString(),
            FileScopedNamespaceDeclarationSyntax fs => fs.Name.ToString(),
            _ => string.Empty
        };

        var usings = classDeclaration.SyntaxTree.GetRoot()
            .DescendantNodes()
            .OfType<UsingDirectiveSyntax>()
            .Select(x => x.ToString())
            .ToEquatableArray();

        var interfaceData = interfaces
            .Select(interfaceSymbol =>
                new InterfaceData(
                    interfaceSymbol.Name,
                    CreatePropertyData(interfaceSymbol).ToEquatableArray(),
                    CreateMethodData(interfaceSymbol).ToEquatableArray()
                ))
            .ToEquatableArray();

        return new DecoratedClassData(className, namespaceString, usings, interfaceData);
    }

    private static IEnumerable<PropertyData> CreatePropertyData(INamedTypeSymbol interfaceSymbol)
    {
        var properties = GetInterfaceProperties(interfaceSymbol);

        return properties
            .Select(property =>
                new PropertyData(
                    property.Name,
                    property.Type.ToDisplayString(SymbolDisplayOptions.MinimalFormat),
                    property.GetMethod != null,
                    property.SetMethod != null
                ));
    }

    private static IEnumerable<MethodData> CreateMethodData(INamedTypeSymbol interfaceSymbol)
    {
        var methods = GetInterfaceMembers(interfaceSymbol);

        return methods
            .Select(method =>
                new MethodData(
                    GetAccessModifier(method),
                    method.Name,
                    method.ReturnType.ToDisplayString(SymbolDisplayOptions.MinimalFormat),
                    GetParameterData(method),
                    GetGenericParameters(method)
                ));
    }

    private static IEnumerable<IPropertySymbol> GetInterfaceProperties(INamedTypeSymbol interfaceSymbol)
    {
        var properties = interfaceSymbol.GetMembers()
            .Where(member => member is IPropertySymbol && member.DeclaredAccessibility == Accessibility.Public)
            .Select(m => m as IPropertySymbol)
            .ToList();

        if (!interfaceSymbol.Interfaces.Any())
            return properties;

        foreach (var inheritedInterface in interfaceSymbol.Interfaces)
            properties.AddRange(GetInterfaceProperties(inheritedInterface));

        return properties;
    }

    private static IEnumerable<IMethodSymbol> GetInterfaceMembers(INamedTypeSymbol interfaceSymbol)
    {
        var members = interfaceSymbol.GetMembers();
        var methods = members
            .Where(member => member is IMethodSymbol
                             && !((member as IMethodSymbol).AssociatedSymbol is IPropertySymbol))
            .Select(m => m as IMethodSymbol)
            .ToList();

        if (!interfaceSymbol.Interfaces.Any())
            return methods;

        foreach (var inheritedInterface in interfaceSymbol.Interfaces)
            methods.AddRange(GetInterfaceMembers(inheritedInterface));

        return methods;
    }

    private static string GetAccessModifier(IMethodSymbol method)
        => (method.ReturnType.DeclaredAccessibility != Accessibility.NotApplicable
                ? method.ReturnType.DeclaredAccessibility
                : Accessibility.Public
            ).ToString().ToLower();

    private static EquatableArray<MethodParameterData> GetParameterData(IMethodSymbol method)
        => method.Parameters
            .Select(p => new MethodParameterData(p.Type.ToDisplayString(SymbolDisplayOptions.MinimalFormat), p.Name))
            .ToEquatableArray();

    private static EquatableArray<MethodGenericTypeParameterData> GetGenericParameters(IMethodSymbol method)
        => method.IsGenericMethod
            ? method.TypeParameters
                .Select(t => new MethodGenericTypeParameterData(
                    t.Name,
                    t.HasReferenceTypeConstraint,
                    t.HasValueTypeConstraint,
                    t.HasConstructorConstraint,
                    t.ConstraintTypes.Select(i => i.Name).ToEquatableArray()
                ))
                .ToEquatableArray()
            : Enumerable.Empty<MethodGenericTypeParameterData>().ToEquatableArray();

    private static void GenerateOutput(SourceProductionContext context, ImmutableArray<DecoratedClassData> classData)
    {
        foreach (var data in classData)
            GenerateOutputForClass(context, data);
    }

    private static void GenerateOutputForClass(SourceProductionContext context, DecoratedClassData classData)
    {
        var sb = new StringBuilder();
        sb.AppendLine("// <auto-generated/>");
        sb.AppendLine($"// Generated at {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        sb.AppendLine("#nullable enable");

        var uniqueUsings = classData.Using
            .Where(u => !string.IsNullOrEmpty(u) && !string.IsNullOrWhiteSpace(u))
            .Distinct(StringComparer.InvariantCultureIgnoreCase);

        var interfaceDataDictionary = new Dictionary<InterfaceData, string>();
        foreach (InterfaceData interfaceData in classData.InterfaceData)
        {
            var varName = $"{char.ToLower(interfaceData.Name[1])}{interfaceData.Name.Substring(2)}";
            interfaceDataDictionary.Add(interfaceData, varName);
        }
        
        foreach (var usingStatement in uniqueUsings)
            sb.AppendLine($"{usingStatement}");

        sb.AppendLine();
        sb.AppendLine($"namespace {classData.NameSpace};");
        sb.AppendLine();

        sb.AppendLine($"public partial class {classData.Name}");
        sb.AppendLine("{");

        OutputConstructorAndArgs(classData, interfaceDataDictionary, sb);

        foreach (var interfacePair in interfaceDataDictionary)
        {
            foreach (PropertyData propertyData in interfacePair.Key.PropertyData)
            {
                sb.AppendLine();
                sb.AppendLine($"    public virtual {propertyData.Type} {propertyData.Name}");
                sb.AppendLine("    {");
                if (propertyData.Getter)
                    sb.AppendLine($"        get => _{interfacePair.Value}.{propertyData.Name};");
                if (propertyData.Setter)
                    sb.AppendLine($"        set => _{interfacePair.Value}.{propertyData.Name} = value;");
                sb.AppendLine("    }");
            }
        }

        foreach (var interfacePair in interfaceDataDictionary)
        {
            foreach (MethodData methodData in interfacePair.Key.MethodData)
            {
                var genericTypes = methodData.GenericTypes.Count > 0
                    ? $"<{string.Join(", ", methodData.GenericTypes.Select(i => i.Name))}>"
                    : string.Empty;

                sb.AppendLine();
                OutputMethodSignature(methodData, genericTypes, sb); // public void ...
                OutputGenericTypeConstraints(methodData, sb); // Where T: ...
                OutputMethodCall(interfacePair, methodData, genericTypes, sb); // => _interface.method();
            }
        }

        sb.AppendLine("}");

        context.AddSource(
            $"{classData.Name}.g.cs",
            sb.FormatCode()
        );
    }

    private static void OutputMethodSignature(
        MethodData m, string genericTypes, StringBuilder sb)
    {
        sb.AppendLine(
            $"{m.AccessModifier} virtual {m.ReturnType} {m.Name}{genericTypes}({OutputMethodArguments(m)})"
        );
    }

    private static void OutputMethodCall(
        KeyValuePair<InterfaceData, string> ifPair, MethodData m, string genericTypes, StringBuilder sb)
    {
        sb.AppendLine(
            $"=> _{ifPair.Value}.{m.Name}{genericTypes}({OutputMethodArguments(m, true)});"
        );
    }

    private static string OutputMethodArguments(MethodData m, bool call = false)
        => string.Join(", ", m.Parameters.Select(i => call ? i.Name : $"{i.Type} {i.Name}"));

    private static void OutputGenericTypeConstraints(MethodData methodData, StringBuilder sb)
    {
        foreach (MethodGenericTypeParameterData genericType in methodData.GenericTypes)
        {
            var constraints = new List<string>();
            if (genericType.HasReferenceTypeConstraint)
                constraints.Add("class");
            if (genericType.HasValueTypeConstraint)
                constraints.Add("struct");
            if (genericType.HasConstructorConstraint)
                constraints.Add("new()");
            if (genericType.ConstraintTypes.Count > 0)
                constraints.AddRange(genericType.ConstraintTypes);

            if (constraints.Count == 0) continue;

            sb.AppendLine($"    where {genericType.Name} : {string.Join(", ", constraints)}");
        }
    }

    private static void OutputConstructorAndArgs(DecoratedClassData classData,
        Dictionary<InterfaceData, string> interfaceDataDictionary,
        StringBuilder sb)
    {
        foreach (var pair in interfaceDataDictionary)
            sb.AppendLine($"    private readonly {pair.Key.Name} _{pair.Value};");

        sb.AppendLine(
            $"    public {classData.Name}({string.Join(", ", interfaceDataDictionary.Select(x => $"{x.Key.Name} {x.Value}"))})");
        sb.AppendLine("    {");
        foreach (var pair in interfaceDataDictionary)
            sb.AppendLine($"        _{pair.Value} = {pair.Value};");
        sb.AppendLine("    }");
        sb.AppendLine();
    }

    // public int Id
    // {
    //     get => _test.Id;
    //     set => _test.Id = value;
    // }
}