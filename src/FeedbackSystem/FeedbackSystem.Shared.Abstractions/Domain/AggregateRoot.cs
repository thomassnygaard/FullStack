namespace FeedbackSystem.Shared.Abstractions.Domain;

public class AggregateRoot<T>
{
    public T Id { get; protected set; }
    public int Version { get; protected set; }

    
    private bool _verisonIncremented;
    
    protected void IncrementVersion()
    {
        if (_verisonIncremented)
        {
            return;
        }

        Version++;
        _verisonIncremented = true;
    }
}