using System;

namespace Patterns
{
    abstract class Handler
    {
        protected Handler _nextHandler;
        public Handler SetNext(Handler handler)
        {
            _nextHandler = handler;
            return handler;
        }
        public virtual object Handle(object request)
        {
            if (_nextHandler != null) return _nextHandler.Handle(request);
            else return null;
        }
    }

    class ConcreteHandlerA : Handler
    {
        public override object Handle(object request)
        {
            if ((request as string) == "Banana") return $"HandlerA: I'll eat the {request}.\n";
            else return base.Handle(request);
        }
    }

    class ConcreteHandlerB : Handler
    {
        public override object Handle(object request)
        {
            if ((request as string) == "Nut") return $"HandlerB: I'll eat the {request}.\n";
            else return base.Handle(request);
        }
    }
}