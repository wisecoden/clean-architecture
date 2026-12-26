using CleanArch.Application.Services;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Pagination;
using CleanArch.Domain.Tests.Fakes;

namespace CleanArch.Domain.Tests.Services
{
    public class ApplicationServicesTests
    {
        [Fact]
        public async Task InvoiceService_CreateAsync_ShouldIgnoreClientTamperedPriceAndUseDatabasePrice()
        {
            var productRepo = new FakeProductRepository();
            productRepo.Seed(new Product(1, "Caderno", "Caderno Universitário", 25.00m));

            var invoiceRepo = new FakeInvoiceRepository();
            var currentUser = new FakeCurrentUserService
            {
                UserId = "seller-1",
                Email = "vendedor@cleanarch.com",
                IsAdmin = false
            };

            var service = new InvoiceService(invoiceRepo, productRepo, currentUser);

            var tamperedModel = new InvoiceViewModel
            {
                InvoiceProducts = new List<InvoiceProductViewModel>
                {
                    new()
                    {
                        ProductId = 1,
                        Quantity = 2,
                        Price = 0.01m, // Preço adulterado no cliente
                        IsSelected = true
                    }
                }
            };

            var result = await service.CreateAsync(tamperedModel);

            Assert.True(result.Success);
            var savedInvoice = Assert.Single(invoiceRepo.Invoices);
            Assert.Equal(50.00m, savedInvoice.Total);
            Assert.Equal("seller-1", savedInvoice.UserId);
            Assert.Equal("vendedor@cleanarch.com", savedInvoice.SellerEmail);
        }

        [Fact]
        public async Task InvoiceService_GetPagedAsync_WhenUserIsSeller_ShouldOnlyReturnOwnSales()
        {
            var productRepo = new FakeProductRepository();
            var invoiceRepo = new FakeInvoiceRepository();
            invoiceRepo.Invoices.Add(new Invoice("seller-1", "v1@cleanarch.com", new[] { (1, 1, 10m) }));
            invoiceRepo.Invoices.Add(new Invoice("seller-2", "v2@cleanarch.com", new[] { (1, 2, 10m) }));

            var sellerUser = new FakeCurrentUserService
            {
                UserId = "seller-1",
                Email = "v1@cleanarch.com",
                IsAdmin = false
            };

            var service = new InvoiceService(invoiceRepo, productRepo, sellerUser);

            // Mesmo tentando filtrar pelo e-mail de outro vendedor, deve retornar apenas as vendas do seller-1
            var page = await service.GetPagedAsync(new InvoiceFilter { SellerSearch = "v2@cleanarch.com" });

            var onlyInvoice = Assert.Single(page.Items);
            Assert.Equal("seller-1", onlyInvoice.UserId);
        }

        [Fact]
        public async Task InvoiceService_DeleteAsync_WhenUserIsSeller_ShouldThrowUnauthorizedAccessException()
        {
            var invoiceRepo = new FakeInvoiceRepository();
            var productRepo = new FakeProductRepository();
            var sellerUser = new FakeCurrentUserService { UserId = "seller-1", IsAdmin = false };

            var service = new InvoiceService(invoiceRepo, productRepo, sellerUser);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.DeleteAsync(1));
        }

        [Fact]
        public async Task ProductService_AddUpdateRemove_WhenUserIsSeller_ShouldRejectOperations()
        {
            var productRepo = new FakeProductRepository();
            productRepo.Seed(new Product(1, "Caderno", "Caderno Capa Dura", 18.90m));
            var categoryRepo = new FakeCategoryRepository();
            var sellerUser = new FakeCurrentUserService { UserId = "seller-1", IsAdmin = false };

            var service = new ProductService(productRepo, categoryRepo, sellerUser);

            var addResult = await service.AddAsync(new ProductViewModel
            {
                Name = "Novo Produto",
                Description = "Descrição válida",
                Price = 10m
            });
            var updateResult = await service.UpdateAsync(new ProductViewModel
            {
                Id = 1,
                Name = "Alterado",
                Description = "Descrição válida",
                Price = 15m
            });
            var removeResult = await service.RemoveAsync(1);

            Assert.False(addResult.Success);
            Assert.False(updateResult.Success);
            Assert.False(removeResult.Success);
        }

        [Fact]
        public async Task ProductService_RemoveAsync_WhenProductHasSales_ShouldBlockDeletion()
        {
            var productRepo = new FakeProductRepository();
            productRepo.Seed(new Product(1, "Caderno", "Caderno Capa Dura", 18.90m));
            productRepo.SoldProductIds.Add(1);

            var categoryRepo = new FakeCategoryRepository();
            var adminUser = new FakeCurrentUserService { UserId = "admin-1", IsAdmin = true };

            var service = new ProductService(productRepo, categoryRepo, adminUser);

            var result = await service.RemoveAsync(1);

            Assert.False(result.Success);
            Assert.Single(productRepo.Products);
        }

        [Fact]
        public async Task CategoryService_DuplicateNameAndLinkedProducts_ShouldEnforceIntegrityRules()
        {
            var categoryRepo = new FakeCategoryRepository();
            categoryRepo.Seed(new Category(1, "Papelaria"));
            categoryRepo.CategoriesWithProducts.Add(1);

            var adminUser = new FakeCurrentUserService { UserId = "admin-1", IsAdmin = true };
            var service = new CategoryService(categoryRepo, adminUser);

            var duplicateResult = await service.AddAsync(new CategoryViewModel { Name = "papelaria" });
            var deleteInUseResult = await service.RemoveAsync(1);

            Assert.False(duplicateResult.Success);
            Assert.False(deleteInUseResult.Success);
            Assert.Single(categoryRepo.Categories);
        }

        [Fact]
        public async Task DashboardService_GetDashboardAsync_ShouldScopeMetricsByRole()
        {
            var productRepo = new FakeProductRepository();
            productRepo.Seed(
                new Product(1, "Caderno", "Caderno Capa Dura", 20m),
                new Product(2, "Caneta", "Caneta Azul 0.7", 5m));

            var categoryRepo = new FakeCategoryRepository();
            categoryRepo.Seed(new Category(1, "Papelaria"));

            var invoiceRepo = new FakeInvoiceRepository();
            invoiceRepo.Invoices.Add(new Invoice("seller-1", "v1@cleanarch.com", new[] { (1, 2, 20m) })); // R$ 40
            invoiceRepo.Invoices.Add(new Invoice("seller-2", "v2@cleanarch.com", new[] { (2, 4, 5m) }));  // R$ 20

            var adminDashboard = await new DashboardService(
                invoiceRepo,
                productRepo,
                categoryRepo,
                new FakeCurrentUserService { UserId = "admin-1", IsAdmin = true }).GetDashboardAsync();

            var sellerDashboard = await new DashboardService(
                invoiceRepo,
                productRepo,
                categoryRepo,
                new FakeCurrentUserService { UserId = "seller-1", IsAdmin = false }).GetDashboardAsync();

            Assert.Equal(2, adminDashboard.TotalSales);
            Assert.Equal(60m, adminDashboard.TotalRevenue);
            Assert.Equal(30m, adminDashboard.AverageTicket);

            Assert.Equal(1, sellerDashboard.TotalSales);
            Assert.Equal(40m, sellerDashboard.TotalRevenue);
            Assert.Equal(40m, sellerDashboard.AverageTicket);
        }
    }
}
