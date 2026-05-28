using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class Coordinates : ValueObject
    {
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }

        private Coordinates() { }

        public Coordinates(double latitude, double longitude)
        {
            if (latitude < -90 || latitude > 90)
                throw new DomainException("Latitude must be between -90 and 90.");

            if (longitude < -180 || longitude > 180)
                throw new DomainException("Longitude must be between -180 and 180.");

            Latitude = latitude;
            Longitude = longitude;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Latitude;
            yield return Longitude;
        }
    }
}