using System;

namespace Patterns
{
    interface IImplementation
    {
        string OperationImplementation();
    }

    class ConcreteImplementationA : IImplementation
    {
        public string OperationImplementation() => "Result A";
    }

    class ConcreteImplementationB : IImplementation
    {
        public string OperationImplementation() => "Result B";
    }

    class Abstraction
    {
        protected IImplementation _implementation;
        public Abstraction(IImplementation implementation) => _implementation = implementation;
        public virtual string Operation() => "Abstract: " + _implementation.OperationImplementation();
    }
}