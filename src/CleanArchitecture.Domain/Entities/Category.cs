using System.Collections.Generic;
using CleanArchitecture.Domain.Validation;

namespace CleanArchitecture.Domain.Entities
{
    public sealed class Category : BaseEntity
    {
        public string Name { get; private set; } = null!;

        /* EF Relation */
        public ICollection<Product> Products { get; } = new List<Product>();

        public Category(int id, string? name)
        {
            DomainExceptionValidation.When(id < 0, "Invalid Id value");
            Id = id;

            ValidateDomain(name);
        }

        public Category(string name)
        {
            ValidateDomain(name);
        }

        public void Update(string name)
        {
            ValidateDomain(name);
        }

        private void ValidateDomain(string? name)
        {
            DomainExceptionValidation.When(string.IsNullOrWhiteSpace(name), "Invalid name. Name is required");

            DomainExceptionValidation.When(name.Trim().Length < 3, "Invalid name, too short, minimum 3 characters");
            DomainExceptionValidation.When(name.Length > 100, "Invalid name, maximum 100 characters");

            Name = name.Trim();
        }
    }
}
