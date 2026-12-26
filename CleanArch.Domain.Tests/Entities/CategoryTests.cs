using CleanArch.Domain.Entities;
using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Tests.Entities
{
    public class CategoryTests
    {
        [Fact]
        public void CreateCategory_WithValidParameters_ShouldSucceedAndTrimName()
        {
            var category = new Category(1, "  Papelaria  ");

            Assert.Equal(1, category.Id);
            Assert.Equal("Papelaria", category.Name);
        }

        [Fact]
        public void CreateCategory_WithInvalidId_ShouldThrowDomainException()
        {
            Assert.Throws<DomainExceptionValidation>(() => new Category(0, "Papelaria"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("AB")]
        public void CreateCategory_WithEmptyOrShortName_ShouldThrowDomainException(string invalidName)
        {
            Assert.Throws<DomainExceptionValidation>(() => new Category(invalidName));
        }

        [Fact]
        public void CreateCategory_WithNameExceeding100Chars_ShouldThrowDomainException()
        {
            var longName = new string('A', 101);
            Assert.Throws<DomainExceptionValidation>(() => new Category(longName));
        }

        [Fact]
        public void UpdateCategory_WithValidName_ShouldUpdateState()
        {
            var category = new Category("Papelaria");
            category.Update("  Informática  ");

            Assert.Equal("Informática", category.Name);
        }
    }
}
