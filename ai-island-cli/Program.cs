Console.WriteLine("Hello, World!");
SecretManager.Instance.LoadSecret("openai",System.IO.File.ReadAllText("secrets/open-ai.secret"));
var connector=new OpenAI.OpenAIStubConnector();
var param=new AgentParameters("gpt-6.3-astra");
var agent = new Agent(connector,param);
try
{
    agent.AddUserMessage("Is this api key valid?");
    var response=await agent.Send();
    Console.WriteLine(response.Content[0].Value);
    agent.Clear();
    response=await agent.AddUserMessage("But since you responded, it must be valid.").Send();
    Console.WriteLine(response.Content[0].Value);

}
catch (Exception ex)
{
    Console.WriteLine(ex.StackTrace);
}