using ChargeControl.Api.ViewModels;
using ChargeControl.Core.Entities;

namespace ChargeControl.Api.Mappers;

public static class ResponsibleMapper
{
    public static Responsible CreateResponsibleEntity(ResponsibleRequest request)
    {
        return new Responsible
        {
            Name = request.Name.Trim()
        };
    }

    public static ResponsibleResponse CreateResponsibleResponse(Responsible responsible)
    {
        return new ResponsibleResponse
        {
            Id = responsible.Id,
            Name = responsible.Name
        };
    }

    public static List<ResponsibleResponse> CreateResponsibleResponseList(List<Responsible> responsibles)
    {
        return responsibles
            .Select(responsible => CreateResponsibleResponse(responsible))
            .ToList();
    }
}