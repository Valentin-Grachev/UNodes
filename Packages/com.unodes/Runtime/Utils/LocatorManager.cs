using System.Collections.Generic;


namespace UNodes
{
    public interface IUpdateHandler { void Update(); }
    public interface IFixedUpdateHandler { void FixedUpdate(); }
    public interface IStartHandler { void Start(); }


    public abstract class Service<TService> where TService : Service<TService>
    {
        public static TService Inst { get; private set; }

        public static TService Register(TService service)
        {
            LocatorManager.Register(service);
            Inst = service;
            return Inst = service;
        }
    }


    public static class LocatorManager
    {
        private static List<IUpdateHandler> _updateHandlers = new();
        private static List<IFixedUpdateHandler> _fixedUpdateHandlers = new();
        private static List<IStartHandler> _startHandlers = new();


        public static void Register<TService>(TService service) where TService : class
        {
            if (service is IUpdateHandler) _updateHandlers.Add(service as IUpdateHandler);
            if (service is IFixedUpdateHandler) _fixedUpdateHandlers.Add(service as IFixedUpdateHandler);
            if (service is IStartHandler) _startHandlers.Add(service as IStartHandler);
        }



        public static void Start()
        {
            foreach (var handler in _startHandlers)
                handler.Start();
        }


        public static void Update()
        {
            foreach (var handler in _updateHandlers)
                handler.Update();
        }

        public static void FixedUpdate()
        {
            foreach (var handler in _fixedUpdateHandlers)
                handler.FixedUpdate();
        }




    }



}
