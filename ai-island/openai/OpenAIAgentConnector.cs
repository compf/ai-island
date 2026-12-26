using System.Net.Http.Headers;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Message;

namespace OpenAI
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(OpenAITextContent), typeDiscriminator: "input_text")]
    public record OpenAIContent(

    );
    public record OpenAITextContent(
    string Text
    ) : OpenAIContent()
    {

    }
    public record OpenAIMessage(
        string Role,
        OpenAIContent[] content



    );
    public record OpenAIInputFormat(
        string Model,
        OpenAIMessage[] Input


    );

    public record OpenAIOutputText(
        string Text
    );

    public record OpenAIOutputContent(
        OpenAIOutputText[] Content

    );

    public record OpenAIOutputFormat(
        OpenAIOutputContent[] Output

    );
    public class OpenAIConnector : AgentConnector
    {
        public override Type InputFormatType => typeof(OpenAIInputFormat);

        public override Type OutputFormatType => typeof(OpenAIOutputFormat);

        public override string BaseAddress => "https://api.openai.com/v1/responses";
        public override void AddAuthorization(HttpClient client)
        {
            client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse($"Bearer {SecretManager.Instance["openai"]}");

        }

        public override ChatMessage GenerateOutputChatMessage(string output)
        {
            var options = new JsonSerializerOptions();
            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            var converted = JsonSerializer.Deserialize<OpenAIOutputFormat>(output, options);
            Console.WriteLine("Output follows");
            Console.WriteLine(output);
            string firstOutput = converted.Output.First((it) => it.Content.Length > 0).Content[0].Text;

            var msg = new ChatMessage();
            msg.Role = Role.Assistant;
            msg.Content.Add(new MessagePart(MessageType.Text, firstOutput));
            return msg;
        }

        public override JsonElement ToInput(IList<ChatMessage> messages, AgentParameters param)
        {
            var messagesTransformed = messages.Select((msg) =>
            {
                return new OpenAIMessage(msg.Role.ToString().ToLower(), msg.Content.Select((content) =>
                {
                    return new OpenAITextContent(content.Value);
                }).ToArray());
            }).ToArray();
            var openAiInput = new OpenAIInputFormat(param.model, messagesTransformed);
            var options = new JsonSerializerOptions();
            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            var result = JsonSerializer.SerializeToDocument(openAiInput, options).RootElement;
            Console.WriteLine("Input follows");
            Console.WriteLine(result);
            return result;
        }
    }

    public class OpenAIStubConnector : OpenAIConnector
    {
        public static String Hash(string value)
        {
            StringBuilder Sb = new StringBuilder();

            using (var hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();
        }

        private static Dictionary<string, string> hashed = new();
        protected override async Task<string> GetResponse(string inputJson, HttpClient client)        
        {
            var fileName=Hash(inputJson)+".json";

            var path=Path.Join("storedMessages",fileName);
            if(File.Exists(path))
            {
                 return File.ReadAllText(path);
            }
            else
            {
               var response=  await base.GetResponse(inputJson,client);
               File.WriteAllText(path,response);
               return response;
            }
           


        }
    }

}
