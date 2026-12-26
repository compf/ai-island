namespace Message;

public enum Role
{
    User,Assistant,System
}
public class ChatMessage
{
    public Role Role { get; set; }
    public List<MessagePart> Content { get; } = new();
}



