using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Web.Http;

namespace Actividad
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Atributo de rutas (RoutePrefix / Route en controladores)
            config.MapHttpAttributeRoutes();

            // Ruta genérica fallback
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // Responder siempre JSON (camelCase) y quitar XML
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SerializerSettings = new JsonSerializerSettings
            {
                ContractResolver     = new CamelCasePropertyNamesContractResolver(),
                NullValueHandling    = NullValueHandling.Ignore,
                DateFormatString     = "yyyy-MM-dd"
            };
        }
    }
}
