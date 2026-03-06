namespace TreadmillLogisticApi.Events
{
    public abstract class TreadmillEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    }
}
