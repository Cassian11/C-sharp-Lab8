namespace HTTP
{
    public interface IKlientHtml
    {
        Task<string> PobierzStrone();
        Task<string> Pobierz(); 
    }
}
