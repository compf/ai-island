using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Xml;
using Message;

public record AgentParameters(string model);
public abstract class AgentConnector
{
    public abstract JsonElement ToInput(IList<ChatMessage> messages, AgentParameters param);

    public abstract Type InputFormatType { get; }
    public abstract Type OutputFormatType { get; }

    public abstract ChatMessage GenerateOutputChatMessage(string output);

    public abstract void AddAuthorization(HttpClient client);
    public abstract string BaseAddress { get; }

    protected virtual async Task<string> GetResponse(string inputJson, HttpClient client)
    {
        var response = await client.PostAsync("", new StringContent(inputJson, Encoding.UTF8, "application/json"));

        return await response.Content.ReadAsStringAsync();

    }


    public virtual async Task<ChatMessage> Send(IList<ChatMessage> messages, AgentParameters parameters)
    {
        try
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(BaseAddress);
            this.AddAuthorization(client);


            var inputJsonObject = this.ToInput(messages, parameters);
            var jsonResponse = await GetResponse(inputJsonObject.ToString(), client);
            var output = this.GenerateOutputChatMessage(jsonResponse);
            return output;

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return null;
        }




    }

}


public class Agent
{
    public IList<ChatMessage> Messages { get; }
    public AgentConnector Connector { get; }
    public AgentParameters Parameters { get; }

    public Agent(AgentConnector connector, AgentParameters param)
    {
        Messages = new List<ChatMessage>();
        this.Parameters = param;
        this.Connector = connector;
    }





    public Agent AddUserMessage(string message)
    {
        this.Messages.Add(new ChatMessage()
        {
            Role = Role.User,
            Content = { new MessagePart(MessageType.Text, message) }
        });
        return this;
    }

    public void Clear()
    {
        this.Messages.Clear();
    }


    public Task<ChatMessage> Send()
    {
        return Connector.Send(Messages, this.Parameters);
    }




}




