namespace DICheck
{   
    public interface IMyService
    {
        Guid GetInstanceId();
    }

    public class MyService : IMyService
    {
        private Guid _instanceId;

        public MyService()
        {
            _instanceId = Guid.NewGuid(); // Create a new unique ID
        }

        public Guid GetInstanceId()
        {
            return _instanceId;
        }
    }
}
