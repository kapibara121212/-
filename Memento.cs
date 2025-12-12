using System;
using System.Collections.Generic;
using System.Linq;

namespace Patterns
{
    class Originator
    {
        private string _state;
        public Originator(string state) => _state = state;
        public void DoSomething() => _state = GenerateRandomString(30);
        public IMemento Save() => new ConcreteMemento(_state);
        public void Restore(IMemento memento) => _state = memento.GetState();
        private string GenerateRandomString(int length) => "random_string";
    }

    interface IMemento
    {
        string GetName();
        string GetState();
        DateTime GetDate();
    }

    class ConcreteMemento : IMemento
    {
        private string _state;
        private DateTime _date;
        public ConcreteMemento(string state)
        {
            _state = state;
            _date = DateTime.Now;
        }
        public string GetState() => _state;
        public string GetName() => $"{_date} / ({_state.Substring(0, 9)})...";
        public DateTime GetDate() => _date;
    }

    class Caretaker
    {
        private List<IMemento> _mementos = new List<IMemento>();
        private Originator _originator;
        public Caretaker(Originator originator) => _originator = originator;
        public void Backup() => _mementos.Add(_originator.Save());
        public void Undo()
        {
            if (_mementos.Count == 0) return;
            var memento = _mementos.Last();
            _mementos.Remove(memento);
            _originator.Restore(memento);
        }
    }
}