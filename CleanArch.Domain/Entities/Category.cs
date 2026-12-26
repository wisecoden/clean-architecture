using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Entities
{
    public sealed class Category
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

        public ICollection<ProductCategory> ProductCategories { get; private set; } = new List<ProductCategory>();

        private Category()
        {
        }

        public Category(string name)
        {
            ValidateDomain(name);
        }

        public Category(int id, string name)
        {
            DomainExceptionValidation.When(id <= 0, "Id da categoria inválido.");
            Id = id;
            ValidateDomain(name);
        }

        public void Update(string name)
        {
            ValidateDomain(name);
        }

        private void ValidateDomain(string name)
        {
            DomainExceptionValidation.When(
                string.IsNullOrWhiteSpace(name),
                "O nome da categoria é obrigatório.");

            var trimmed = name.Trim();

            DomainExceptionValidation.When(
                trimmed.Length < 3,
                "O nome da categoria deve ter no mínimo 3 caracteres.");

            DomainExceptionValidation.When(
                trimmed.Length > 100,
                "O nome da categoria deve ter no máximo 100 caracteres.");

            Name = trimmed;
        }
    }
}
