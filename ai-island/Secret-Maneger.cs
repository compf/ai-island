
public class SecretManager
{
    private Dictionary<string,string> secrets=new();
    private SecretManager()
    {
        

    }
    public static SecretManager Instance=new();

    public void LoadSecret(string key, string value)
    {
        secrets[key]=value;
    }

    public string this[string key]
    {
        get
        {
            return secrets[key];
        }
    }
}