using System;
using System.Collections.Generic;
using System.Threading;

namespace Patterns
{
    interface IObserver
    {
        void Update(ISubject subject);
    }

    interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    class Subject : ISubject
    {
        public int State { get; set; } = -0;
        private List<IObserver> _observers = new List<IObserver>();

        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);
        public void Notify()
        {
            foreach (var observer in _observers) observer.Update(this);
        }
        public void SomeBusinessLogic()
        {
            State = new Random().Next(0, 10);
            Notify();
        }
    }

    class ConcreteObserverA : IObserver
    {
        public void Update(ISubject subject)
        {
            if ((subject as Subject).State < 3) Console.WriteLine("ConcreteObserverA: Reacted to the event.");
        }
    }
}