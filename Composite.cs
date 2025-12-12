using System;
using System.Collections.Generic;

namespace Patterns
{
    abstract class Component
    {
        public abstract string Operation();
        public virtual void Add(Component component) { }
        public virtual void Remove(Component component) { }
        public virtual bool IsComposite() => true;
    }

    class Leaf : Component
    {
        public override string Operation() => "Leaf";
        public override bool IsComposite() => false;
    }

    class Composite : Component
    {
        protected List<Component> _children = new List<Component>();

        public override void Add(Component component) => _children.Add(component);
        public override void Remove(Component component) => _children.Remove(component);

        public override string Operation()
        {
            int i = 0;
            string result = "Branch(";
            foreach (Component component in _children)
            {
                result += component.Operation();
                if (i != _children.Count - 1) result += "+";
                i++;
            }
            return result + ")";
        }
    }
}