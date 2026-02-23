namespace ChargeControl.Api.ViewModels
{
    public class ResponsibleRequest
    {
        public string Name { get; set; } = string.Empty;
    }
    public class ResponsibleResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
