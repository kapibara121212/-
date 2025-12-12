using System;

namespace Patterns
{
    abstract class ComponentBase
    {
        public abstract string Operation();
    }

    class ConcreteComponent : ComponentBase
    {
        public override string Operation() => "ConcreteComponent";
    }

    abstract class Decorator : ComponentBase
    {
        protected ComponentBase _component;
        public Decorator(ComponentBase component) => _component = component;
        public override string Operation() => _component != null ? _component.Operation() : string.Empty;
    }

    class ConcreteDecoratorA : Decorator
    {
        public ConcreteDecoratorA(ComponentBase comp) : base(comp) { }
        public override string Operation() => $"ConcreteDecoratorA({base.Operation()})";
    }
}