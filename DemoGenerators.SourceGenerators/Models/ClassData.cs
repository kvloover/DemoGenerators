using DemoGenerators.SourceGenerators.Helpers;

namespace DemoGenerators.SourceGenerators.Models;

internal abstract record ClassData(
    string Name,
    string NameSpace,
    EquatableArray<string> Using)
{
    public string Name { get; } = Name;
    public string NameSpace { get; } = NameSpace;
    public EquatableArray<string> Using { get; } = Using;
}

internal sealed record DecoratedClassData(
    string Name,
    string NameSpace,
    EquatableArray<string> Using,
    EquatableArray<InterfaceData> InterfaceData)
    : ClassData(Name, NameSpace, Using)
{
    public EquatableArray<InterfaceData> InterfaceData { get; } = InterfaceData;
}

internal sealed record RegisterClassData(
    string Name,
    string NameSpace,
    EquatableArray<string> Using,
    string Interface)
    : ClassData(Name, NameSpace, Using)
{
    public string Interface { get; } = Interface;
}

internal sealed record RegistrationData(
    string Name,
    string NameSpace,
    EquatableArray<string> Using,
    string MethodName
) : ClassData(Name, NameSpace, Using)
{
    public string MethodName { get; } = MethodName;
}

internal sealed record InterfaceData(
    string Name,
    EquatableArray<PropertyData> PropertyData,
    EquatableArray<MethodData> MethodData)
{
    public string Name { get; } = Name;
    public EquatableArray<PropertyData> PropertyData { get; } = PropertyData;
    public EquatableArray<MethodData> MethodData { get; } = MethodData;
}

internal sealed record PropertyData(string Name, string Type, bool Getter, bool Setter)
{
    public string Name { get; } = Name;
    public string Type { get; } = Type;
    public bool Getter { get; } = Getter;
    public bool Setter { get; } = Setter;
}

internal sealed record MethodData(
    string AccessModifier,
    string Name,
    string ReturnType,
    EquatableArray<MethodParameterData> Parameters,
    EquatableArray<MethodGenericTypeParameterData> GenericTypes)
{
    public string AccessModifier { get; } = AccessModifier;
    public string Name { get; } = Name;
    public string ReturnType { get; } = ReturnType;
    public EquatableArray<MethodParameterData> Parameters { get; } = Parameters;
    public EquatableArray<MethodGenericTypeParameterData> GenericTypes { get; } = GenericTypes;
}

internal sealed record MethodParameterData(string Type, string Name)
{
    public string Type { get; } = Type;
    public string Name { get; } = Name;
}

internal sealed record MethodGenericTypeParameterData(
    string Name,
    bool HasReferenceTypeConstraint,
    bool HasValueTypeConstraint,
    bool HasConstructorConstraint,
    EquatableArray<string> ConstraintTypes)
{
    public string Name { get; } = Name;
    public bool HasReferenceTypeConstraint { get; } = HasReferenceTypeConstraint;
    public bool HasValueTypeConstraint { get; } = HasValueTypeConstraint;
    public bool HasConstructorConstraint { get; } = HasConstructorConstraint;
    public EquatableArray<string> ConstraintTypes { get; } = ConstraintTypes;
}