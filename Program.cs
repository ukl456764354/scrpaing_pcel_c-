using System;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;

class Program
{
    static async Task Main(string[] args)
    {
        // URL de prueba
        string url = "https://pcel.com/"; 

        Console.WriteLine($"Iniciando scraping en: {url}...");

        using HttpClient client = new HttpClient();
        
        // Simular un navegador real es crucial
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

        try
        {
            string html = await client.GetStringAsync(url);

            HtmlDocument document = new HtmlDocument();
            document.LoadHtml(html);

            // Buscar la etiqueta <title>
            var titleNode = document.DocumentNode.SelectSingleNode("//title");

            if (titleNode != null)
            {
                Console.WriteLine($"\n[+] ¡Éxito! Título de la página: {titleNode.InnerText.Trim()}");
            }
            else
            {
                Console.WriteLine("\n[-] No se pudo encontrar el título.");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"\n[!] Error: {e.Message}");
        }
    }
}