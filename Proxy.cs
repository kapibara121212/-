using System;

namespace Patterns
{
    interface ISubject
    {
        void Request();
    }

    class RealSubject : ISubject
    {
        public void Request() => Console.WriteLine("RealSubject: Handling Request.");
    }

    class Proxy : ISubject
    {
        private RealSubject _realSubject;

        public Proxy(RealSubject realSubject) => _realSubject = realSubject;

        public void Request()
        {
            if (CheckAccess())
            {
                _realSubject.Request();
                LogAccess();
            }
        }

        public bool CheckAccess() => true;
        public void LogAccess() => Console.WriteLine("Proxy: Logging the time of request.");
    }
}