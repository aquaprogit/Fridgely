using System.Net;
using System.Text;

namespace Fridgely.Api.Tests;

/// <summary>Stands in for Open Food Facts, so tests never call the real service.</summary>
public class FakeOpenFoodFacts : HttpMessageHandler
{
    public const string Milk = "4000000000013";
    public const string UpcCola = "0036000291452";
    public const string Nameless = "4000000000020";
    public const string Down = "4000000000037";
    public const string Unknown = "4000000000044";
    public const string CzechOil = "4000000000051";
    public const string EnglishJam = "4000000000068";
    public const string Butter = "4000000000075";

    private readonly List<string> _requested = [];

    public int RequestsFor(string barcode)
    {
        lock (_requested)
        {
            return _requested.Count(r => r == barcode);
        }
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var barcode = Path.GetFileNameWithoutExtension(request.RequestUri!.AbsolutePath);

        lock (_requested)
        {
            _requested.Add(barcode);
        }

        var response = barcode switch
        {
            Milk => Json("""
                {"product":{"product_name":" Milk ","brands":"Farm","quantity":"1 l",
                "product_quantity":"1000","product_quantity_unit":"ml","nutriscore_grade":"b",
                "nutrition":{"aggregated_set":{"per":"100g","nutrients":{
                "energy-kcal":{"unit":"kcal","value":64},"energy-kj":{"unit":"kJ","value":268},
                "proteins":{"unit":"g","value":3.4},"fat":{"unit":"g","value":"3.6"},
                "carbohydrates":{"unit":"g","value":4.8},"water":{"unit":"g","value":88},
                "salt":{"unit":"g","value":""},"sodium":{"unit":"mg","value":40}}}}}}
                """),
            Butter => Json("""
                {"product":{"product_name":"Butter","product_quantity":250,"product_quantity_unit":"g",
                "nutriscore_grade":"not-applicable",
                "nutrition":{"aggregated_set":{"nutrients":{"fat":{"unit":"g","value":82},"fiber":{"unit":"mg","value":500}}}}}}
                """),
            CzechOil => Json("""
                {"product":{"product_name":"Olej","lang":"cs",
                "categories_tags":["en:fats","en:rapeseed-oils","fr:huiles"]}}
                """),
            EnglishJam => Json("""
                {"product":{"product_name":"Jam","lang":"en","categories_tags":["en:jams"],
                "product_quantity":"370","product_quantity_unit":"kg","nutriscore_grade":"unknown","nutrition":{"aggregated_set":{"nutrients":{}}}}}
                """),
            UpcCola => Json("""{"product":{"product_name":"Cola"}}"""),
            Nameless => Json("""{"product":{"product_name":"","brands":""}}"""),
            Down => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound),
        };

        return Task.FromResult(response);
    }

    private static HttpResponseMessage Json(string body)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
    }
}