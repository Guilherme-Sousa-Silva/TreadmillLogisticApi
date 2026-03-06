namespace TreadmillLogisticApi.Events
{
    public class CollectEvent : TreadmillEvent
    {
        public int CollectId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
