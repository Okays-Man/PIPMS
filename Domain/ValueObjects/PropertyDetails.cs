using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class PropertyDetails : ValueObject
    {
        public Guid PropertyTypeId { get; private set; }
        public string PropertyTypeName { get; private set; } = null!;
        public Guid ConstructionTypeId { get; private set; }
        public string ConstructionTypeName { get; private set; } = null!;
        public int YearBuilt { get; private set; }
        public int NumberOfFloors { get; private set; }

        private PropertyDetails() { }

        public PropertyDetails(Guid propertyTypeId, string propertyTypeName, Guid constructionTypeId, string constructionTypeName, int yearBuilt, int numberOfFloors, int currentYear)
        {
            if (propertyTypeId == Guid.Empty || string.IsNullOrWhiteSpace(propertyTypeName)) throw new DomainException("Valid Property Type is required.");
            if (constructionTypeId == Guid.Empty || string.IsNullOrWhiteSpace(constructionTypeName)) throw new DomainException("Valid Construction Type is required.");
            if (yearBuilt < 1800 || yearBuilt > currentYear + 1) throw new DomainException("Invalid year built.");
            if (numberOfFloors <= 0) throw new DomainException("Number of floors must be at least 1.");

            PropertyTypeId = propertyTypeId; PropertyTypeName = propertyTypeName;
            ConstructionTypeId = constructionTypeId; ConstructionTypeName = constructionTypeName;
            YearBuilt = yearBuilt; NumberOfFloors = numberOfFloors;
        }

        protected override IEnumerable<object?> GetEqualityComponents() { yield return PropertyTypeId; yield return PropertyTypeName; yield return ConstructionTypeId; yield return ConstructionTypeName; yield return YearBuilt; yield return NumberOfFloors; }
    }
}