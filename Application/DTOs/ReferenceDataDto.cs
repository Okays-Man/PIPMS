using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public record LookupItemDto(Guid Id, string Name);
    public record LocationLookupItemDto(Guid Id, Guid ParentId, string Name);

    public record ReferenceDataDto(
        IEnumerable<LookupItemDto> Provinces,
        IEnumerable<LocationLookupItemDto> Districts,
        IEnumerable<LocationLookupItemDto> Municipalities,
        IEnumerable<LookupItemDto> PropertyTypes,
        IEnumerable<LookupItemDto> ConstructionTypes,
        IEnumerable<LookupItemDto> RiskTypes
    );
}
