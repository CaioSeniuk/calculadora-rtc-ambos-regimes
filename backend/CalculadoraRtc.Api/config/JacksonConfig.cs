using System.Text.Json;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.Shared.Serializer;

namespace CalculadoraRtc.Api.Config;

public static class JacksonConfig
{
    /// <summary>
    /// Controllers com o contrato JSON e o corpo de erro do Java. Exemplo: <c>builder.Services.AddApiHttp()</c>.
    /// </summary>
    public static IServiceCollection AddApiHttp(this IServiceCollection services)
    {
        services
            .AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
            .AddJsonOptions(json => Configurar(json.JsonSerializerOptions))
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = ApiExceptionHandler.MensagemIncompreensivel;
                // O Java responde 404 sem corpo.
                options.SuppressMapClientErrors = true;
            });
        // O corpo de erro é escrito fora do MVC, com as opções do Http.Json.
        services.ConfigureHttpJsonOptions(json => Configurar(json.SerializerOptions));
        services.AddExceptionHandler<ApiExceptionHandler>();
        return services;
    }

    /// <summary>
    /// Contrato JSON do Java sobre os padrões Web. Exemplo: <c>Configurar(new(JsonSerializerDefaults.Web))</c>.
    /// </summary>
    public static void Configurar(JsonSerializerOptions json)
    {
        json.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        json.PropertyNameCaseInsensitive = false;
        json.Converters.Add(new OffsetDateTimeCustomDeserializer());
        json.Converters.Add(new TextoCustomDeserializer());
        json.Converters.Add(new BigDecimalCustomDeserializer());
        // Jackson escreve o nome do enum, não o número.
        json.Converters.Add(new JsonStringEnumConverter());
    }
}
