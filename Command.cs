using System;

namespace Patterns
{
    interface ICommand
    {
        void Execute();
    }

    class Receiver
    {
        public void DoSomething(string a) => Console.WriteLine($"Receiver: Working on ({a}.)");
    }

    class SimpleCommand : ICommand
    {
        private string _payload;
        public SimpleCommand(string payload) => _payload = payload;
        public void Execute() => Console.WriteLine($"SimpleCommand: Printing ({_payload})");
    }

    class ComplexCommand : ICommand
    {
        private Receiver _receiver;
        private string _a;
        public ComplexCommand(Receiver receiver, string a)
        {
            _receiver = receiver;
            _a = a;
        }
        public void Execute() => _receiver.DoSomething(_a);
    }

    class Invoker
    {
        private ICommand _onStart;
        public void SetOnStart(ICommand command) => _onStart = command;
        public void DoSomethingImportant() => _onStart.Execute();
    }
}