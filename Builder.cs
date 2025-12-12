using System;
using System.Collections.Generic;

namespace Patterns
{
    class House
    {
        public List<string> parts = new List<string>();
    }

    interface IBuilder
    {
        void BuildWalls();
        void BuildRoof();
        House GetResult();
    }

    class ConcreteBuilder : IBuilder
    {
        private House _house = new House();
        public void BuildWalls() => _house.parts.Add("Walls");
        public void BuildRoof() => _house.parts.Add("Roof");
        public House GetResult() => _house;
    }

    class Director
    {
        public void Construct(IBuilder builder)
        {
            builder.BuildWalls();
            builder.BuildRoof();
        }
    }
}