using System;
using System.Collections.Generic;

namespace Patterns
{
    class Flyweight
    {
        private object _sharedState;
        public Flyweight(object car) => _sharedState = car;
        public void Operation(object uniqueState) => Console.WriteLine($"Flyweight: Displaying shared {_sharedState} and unique {uniqueState} state.");
    }

    class FlyweightFactory
    {
        private List<Tuple<Flyweight, string>> flyweights = new List<Tuple<Flyweight, string>>();

        public FlyweightFactory(params object[] args)
        {
            foreach (var elem in args) flyweights.Add(new Tuple<Flyweight, string>(new Flyweight(elem), elem.ToString()));
        }

        public Flyweight GetFlyweight(object sharedState)
        {
            string key = sharedState.ToString();
            foreach (var tuple in flyweights)
            {
                if (tuple.Item2 == key) return tuple.Item1;
            }
            return new Flyweight(sharedState);
        }
    }
}