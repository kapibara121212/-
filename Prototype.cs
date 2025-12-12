using System;

namespace Patterns
{
    class Person
    {
        public int Age;
        public string Name;

        public Person ShallowCopy()
        {
            return (Person)this.MemberwiseClone();
        }
    }
}