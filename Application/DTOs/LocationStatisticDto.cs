namespace Application.DTOs
{
    public record LocationStatisticDto(
        string GroupName,
        int PolicyCount,
        decimal TotalPremiumAmount
    );
}