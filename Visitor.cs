using System;
using System.Collections.Generic;

namespace Patterns
{
    interface IComponent
    {
        void Accept(IVisitor visitor);
    }

    class ConcreteComponentA : IComponent
    {
        public void Accept(IVisitor visitor) => visitor.VisitConcreteComponentA(this);
        public string ExclusiveMethodOfConcreteComponentA() => "A";
    }

    class ConcreteComponentB : IComponent
    {
        public void Accept(IVisitor visitor) => visitor.VisitConcreteComponentB(this);
        public string ExclusiveMethodOfConcreteComponentB() => "B";
    }

    interface IVisitor
    {
        void VisitConcreteComponentA(ConcreteComponentA element);
        void VisitConcreteComponentB(ConcreteComponentB element);
    }

    class ConcreteVisitor1 : IVisitor
    {
        public void VisitConcreteComponentA(ConcreteComponentA element) => Console.WriteLine(element.ExclusiveMethodOfConcreteComponentA() + " + ConcreteVisitor1");
        public void VisitConcreteComponentB(ConcreteComponentB element) => Console.WriteLine(element.ExclusiveMethodOfConcreteComponentB() + " + ConcreteVisitor1");
    }
}