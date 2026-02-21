using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WebAPI.WebApı;

public class FileUploadOperation : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {


        if (operation.Parameters == null)
        {
            return;
        }

        var formFileParameters = context.ApiDescription.ActionDescriptor.Parameters
            .Where(p => p.ParameterType == typeof(IFormFile) || p.ParameterType == typeof(IFormFileCollection))
            .ToList();


        //var formFileParams = context.MethodInfo.GetParameters()
        //    .Where(p => p.ParameterType == typeof(IFormFile)).ToList();

        if (!formFileParameters.Any())
        {
            return;
        }

        operation.Parameters.Clear();

        //foreach (var param in formFileParams)
        //{
        //    operation.Parameters.Add(new OpenApiParameter
        //    {
        //        Name = param.Name,
        //        In = ParameterLocation.Query,
        //        Required = false,
        //        Schema = new OpenApiSchema
        //        {
        //            Type = "file"
        //        }
        //    });
        //}

        operation.RequestBody = new OpenApiRequestBody
        {
            Content = new Dictionary<string, OpenApiMediaType>

            {
                ["multipart/form-data"] = new OpenApiMediaType
                {
                    Schema = new OpenApiSchema
                    {
                        Type = "object",
                        Properties =
                        {
                            ["file"] = new OpenApiSchema
                            {  
                                Type = "string",
                                Format = "binary"
                            },
                            ["realPersonId"] = new OpenApiSchema
                            {
                                Type = "string",
                                Format="Guid"
                            },
                            ["cardId"] = new OpenApiSchema
                            {
                                Type = "string",
                                Format="Guid",

                            }
                        },
                        Required = new HashSet<string> { "file", "realPersonId", "cardId" }

                    }
                }
            }
        };

    }
}
