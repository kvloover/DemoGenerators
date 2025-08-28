namespace DemoGenerators.Shared.Attributes;

[global::System.AttributeUsage(AttributeTargets.Class)]
public class RegisterDecoratorAttribute<T> : global::System.Attribute
    where T : class
{
}