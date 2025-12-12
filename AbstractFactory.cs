using System;

namespace Patterns
{
    interface IChair { void Sit(); }
    interface ITable { void Eat(); }

    class WoodChair : IChair { public void Sit() => Console.WriteLine("Wood Chair"); }
    class WoodTable : ITable { public void Eat() => Console.WriteLine("Wood Table"); }

    class MetalChair : IChair { public void Sit() => Console.WriteLine("Metal Chair"); }
    class MetalTable : ITable { public void Eat() => Console.WriteLine("Metal Table"); }

    interface IFurnitureFactory
    {
        IChair CreateChair();
        ITable CreateTable();
    }

    class WoodFactory : IFurnitureFactory
    {
        public IChair CreateChair() => new WoodChair();
        public ITable CreateTable() => new WoodTable();
    }

    class MetalFactory : IFurnitureFactory
    {
        public IChair CreateChair() => new MetalChair();
        public ITable CreateTable() => new MetalTable();
    }
}