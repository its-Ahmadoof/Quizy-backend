using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Quizzy.Backend.API.Filters;

public class QueryArrayParamFilter : IParameterFilter
{
    public void Apply(OpenApiParameter parameter, ParameterFilterContext context)
    {
        if (parameter.In is ParameterLocation.Query)
        {
            if (parameter.Schema?.Type == "array")
            {
                parameter.Schema.Extensions.Add("collectionFormat", new OpenApiString("multi"));
            }
        }
    }
}