using ShopApp.Application.Helpers;
using ShopApp.Application.Interfaces.Repository;
using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Extensions;
using ShopApp.Domain.Models;

using ShopApp.Application.Interfaces.Services;

namespace ShopApp.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public string ValidateName(string name, int? currentId = null)
        {
            string validName = ShopValidation.ProductName(name);
            if (_productRepository.GetAll().Any(product => product.Id != currentId &&
                string.Equals(product.Name, validName, StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new BusinessException(Messages.DuplicateProductName);
            }
            return validName;
        }

        public Product CreateProduct(string name, int count, decimal price, int categoryId)
        {
            string validName = ValidateName(name);
            var category = ValidateProductDetails(count, price, categoryId);
            var product = new Product(validName, count, price, category);

            _productRepository.Add(product);
            return product;
        }

        public Product GetProductById(int id)
        {
            if(id <= 0)
            {
                throw new BusinessException(Messages.InvalidId);
            }

            return _productRepository.GetById(id)
                ?? throw new BusinessException(Messages.ProductNotFound);
        }

        public void DeleteProductById(int id)
        {
            var product = GetProductById(id);
            _productRepository.Delete(product);
        }

        private Category ValidateProductDetails(int count, decimal price, int categoryId)
        {
            ShopValidation.Count(count);
            ShopValidation.Price(price);

            if (categoryId <= 0)
            {
                throw new BusinessException(Messages.InvalidId);
            }

            return _categoryRepository.GetById(categoryId)
                ?? throw new BusinessException(Messages.CategoryNotFound);
        }

        public void UpdateProduct(int id ,string name , int count , decimal price , int categoryId)
        {
            var product = GetProductById(id);
            if (string.IsNullOrEmpty(name)) name = product.Name;
            string validName = ValidateName(name, id);
            var category = ValidateProductDetails(count, price, categoryId);

            if (string.Equals(product.Name, validName, StringComparison.CurrentCultureIgnoreCase) &&
                product.Count == count && product.Price == price && product.Category.Id == categoryId)
                throw new BusinessException(Messages.UnchangedValues);

            product.Name = validName;
            product.Count = count;
            product.Price = price;
            product.Category = category;

            _productRepository.Update(product);
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAll();
        }

        public List<Product> SortProductsByPrice(bool descending = false)
        {
            var products = GetAllProducts();
            return (descending
                ? products.OrderByDescending(product => product.Price)
                : products.OrderBy(product => product.Price)).ToList();
        }

        public List<Product> SearchProductsByName(string text)
        {
            if (text.IsBlank())
            {
                throw new BusinessException(Messages.EmptySearchText);
            }

            string searchtext = text.Trim();
            return GetAllProducts()
                .Where(product=>product.Name.Contains(
                 searchtext, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (categoryName.IsBlank())
            {
                throw new BusinessException(Messages.EmptyCategoryName);
            }

            string name = categoryName.Trim();

            return GetAllProducts()
                .Where(product=> string.Equals(
                    product.Category.Name,name , StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }
    }
}
