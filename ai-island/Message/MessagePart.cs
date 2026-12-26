namespace Message;

public enum MessageType
{
    Text
}
public struct MessagePart
{
    public MessageType MessageType { get; }
    public string Value { get; }

    public MessagePart(MessageType type, string value)
    {
        this.MessageType=type;
        this.Value=value;
    }
}



