using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HTTP
{
    public class KlientHtml : IKlientHtml
    {

        private readonly HttpClient _httpClient;

        public KlientHtml()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> PobierzStrone()
        {
            var url = "https://www.zoomia.pl";
            return await _httpClient.GetStringAsync(url);
        }

        public async Task<string> Pobierz()
        {
            
        }
    }
}