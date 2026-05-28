using System;
using Domain.Common;

namespace Domain.Entities.Lookups
{
    public class District : Entity
    {
        public Guid ProvinceId { get; private set; }
        public string Name { get; private set; } = null!;
        
        public Province? Province { get; private set; }

        private District() { }
        public District(Guid id, Guid provinceId, string name, Guid createdBy) : base(id, createdBy)
        {
            ProvinceId = provinceId;
            Name = name;
        }

        public void Update(Guid provinceId, string name, Guid updatedBy)
        {
            ProvinceId = provinceId;
            Name = name;
            UpdatedBy = updatedBy;
        }
    }
}