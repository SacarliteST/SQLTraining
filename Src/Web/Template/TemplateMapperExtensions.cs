using SqlPenitrator.Application.Services;
using SqlPenitrator.Contracts.Template;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Web.Template;

internal static class TemplateMapperExtensions
{
    public static TemplateResponse ToTemplateResponse(this TemplateObject templateObject)
    {
        var response = new TemplateResponse { Id = templateObject.Id, TemplateName = templateObject.TemplateName };

        return response;
    }

    public static CreateOrUpdateTemplateCommand ToCreateOrUpdateTemplateCommand(this CreateOrUpdateTemplateRequest request)
    {
        return new CreateOrUpdateTemplateCommand(
            TemplateName: request.TemplateName!);
    }
}
