namespace ChargeControl.Api.Contracts
{
    public class ApiErrorResponse
    {
        public string Message { get; set; } = string.Empty;

        public string? Code { get; set; } // exemplo: (VALIDATION_ERROR, NOT_FOUND, etc)
        public object? Details { get; set; } // exemplo: (campo, regra, id, etc)
    }
}
