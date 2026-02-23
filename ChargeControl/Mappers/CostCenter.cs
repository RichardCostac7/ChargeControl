using ChargeControl.Api.ViewModels;
using ChargeControl.Core.Entities;

namespace ChargeControl.Api.Mappers.CostCenters;

public static class CostCenterMapper
{
    public static CostCenter CreateCostCenterEntity(CostCenterRequest request)
    {
        return new CostCenter
        {
            Name = request.Name.Trim()
        };
    }

    public static CostCenterResponse CreateCostCenterResponse(CostCenter costCenter)
    {
        return new CostCenterResponse
        {
            Id = costCenter.Id,
            Name = costCenter.Name
        };
    }

    public static List<CostCenterResponse> CreateCostCenterResponseList(List<CostCenter> costCenters)
    {
        return costCenters
            .Select(costCenter => CreateCostCenterResponse(costCenter))
            .ToList();
    }
}