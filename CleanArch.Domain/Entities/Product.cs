using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Entities
{
    public sealed class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }

        public ICollection<ProductCategory> ProductCategories { get; private set; } = new List<ProductCategory>();

        private Product()
        {
        }

        public Product(string name, string description, decimal price)
        {
            ValidateDomain(name, description, price);
        }

        public Product(int id, string name, string description, decimal price)
        {
            DomainExceptionValidation.When(id <= 0, "Id do produto inválido.");
            Id = id;
            ValidateDomain(name, description, price);
        }

        public void Update(string name, string description, decimal price)
        {
            ValidateDomain(name, description, price);
        }

        public void SetCategories(IEnumerable<int>? categoryIds)
        {
            ProductCategories.Clear();
            if (categoryIds == null)
                return;

            foreach (var categoryId in categoryIds.Distinct())
            {
                DomainExceptionValidation.When(categoryId <= 0, "Id de categoria inválido.");
                ProductCategories.Add(new ProductCategory(Id, categoryId));
            }
        }

        private void ValidateDomain(string name, string description, decimal price)
        {
            DomainExceptionValidation.When(
                string.IsNullOrWhiteSpace(name),
                "O nome do produto é obrigatório.");

            var trimmedName = name.Trim();
            DomainExceptionValidation.When(
                trimmedName.Length < 3,
                "O nome do produto deve ter no mínimo 3 caracteres.");
            DomainExceptionValidation.When(
                trimmedName.Length > 100,
                "O nome do produto deve ter no máximo 100 caracteres.");

            DomainExceptionValidation.When(
                string.IsNullOrWhiteSpace(description),
                "A descrição do produto é obrigatória.");

            var trimmedDescription = description.Trim();
            DomainExceptionValidation.When(
                trimmedDescription.Length < 5,
                "A descrição do produto deve ter no mínimo 5 caracteres.");
            DomainExceptionValidation.When(
                trimmedDescription.Length > 200,
                "A descrição do produto deve ter no máximo 200 caracteres.");

            DomainExceptionValidation.When(
                price < 0.01m || price > 99999.99m,
                "O preço do produto deve estar entre 0,01 e 99.999,99.");

            Name = trimmedName;
            Description = trimmedDescription;
            Price = price;
        }
    }
}
