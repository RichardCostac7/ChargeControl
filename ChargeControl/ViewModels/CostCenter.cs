namespace ChargeControl.Api.ViewModels
{
    public class CostCenterRequest
    {
        public string Name { get; set; } = string.Empty;
    }

    public class CostCenterResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

}
