using System;
using System.Threading.Tasks;
using HtmlAgilityPack;

namespace HtmlParser
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var web = new HtmlWeb();
            var doc = await web.LoadFromWebAsync("https://example.com");

            var titleNode = doc.DocumentNode.SelectSingleNode("//title");

            if (titleNode != null)
            {
                Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
            }
            else
            {
                Console.WriteLine("Заголовок не найден");
            }
        }
    }
}
