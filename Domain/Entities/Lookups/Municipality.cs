using System;
using Domain.Common;

namespace Domain.Entities.Lookups
{
    public class Municipality : Entity
    {
        public Guid DistrictId { get; private set; }
        public string Name { get; private set; } = null!;
        
        public District? District { get; private set; }

        private Municipality() { }
        public Municipality(Guid id, Guid districtId, string name, Guid createdBy) : base(id, createdBy)
        {
            DistrictId = districtId;
            Name = name;
        }

        public void Update(Guid districtId, string name, Guid updatedBy)
        {
            DistrictId = districtId;
            Name = name;
            UpdatedBy = updatedBy;
        }
    }
}