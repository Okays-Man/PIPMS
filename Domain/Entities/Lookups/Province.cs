using System;
using Domain.Common;

namespace Domain.Entities.Lookups
{
    public class Province : Entity
    {
        public string Name { get; private set; } = null!;
        private Province() { }
        public Province(Guid id, string name, Guid createdBy) : base(id, createdBy) { Name = name; }
        public void Update(string name, Guid updatedBy) { Name = name; UpdatedBy = updatedBy; }
    }
}