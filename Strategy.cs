using System;
using System.Collections.Generic;

namespace Patterns
{
    class Context
    {
        private IStrategy _strategy;
        public Context(IStrategy strategy) => _strategy = strategy;
        public void SetStrategy(IStrategy strategy) => _strategy = strategy;
        public void DoSomeBusinessLogic()
        {
            var result = _strategy.DoAlgorithm(new List<string> { "a", "b", "c", "d", "e" });
            string resultStr = string.Empty;
            foreach (var element in result) resultStr += element + ",";
            Console.WriteLine(resultStr);
        }
    }

    interface IStrategy
    {
        object DoAlgorithm(object data);
    }

    class ConcreteStrategyA : IStrategy
    {
        public object DoAlgorithm(object data)
        {
            var list = data as List<string>;
            list.Sort();
            return list;
        }
    }

    class ConcreteStrategyB : IStrategy
    {
        public object DoAlgorithm(object data)
        {
            var list = data as List<string>;
            list.Sort();
            list.Reverse();
            return list;
        }
    }
}