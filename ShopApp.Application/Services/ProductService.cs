using ShopApp.Application.Interfaces.Repository;
using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Extensions;
using ShopApp.Domain.Models;

namespace ShopApp.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public Product CreateProduct(string name, int count, decimal price, int categoryId)
        {
            var category = ValidateProductDetails(name, count, price, categoryId);
            var product = new Product(0, name.Trim(), count, price, category);

            _productRepository.Add(product);
            return product;
        }

        public Product GetProductById(int id)
        {
            if(id <= 0)
            {
                throw new BusinessException(Messages.InvalidId);
            }

            return _productRepository.GetbyId(id)
                ?? throw new BusinessException(Messages.ProductNotFound);
        }

        public void DeleteProductById(int id)
        {
            var product = GetProductById(id);
            _productRepository.Delete(product);
        }

        private Category ValidateProductDetails(string name, int count, decimal price, int categoryId)
        {
            if (name.IsBlank())
            {
                throw new BusinessException(Messages.EmptyProductName);
            }

            if (count < 0)
            {
                throw new BusinessException(Messages.NegativeProductCount);
            }

            if (price < 0)
            {
                throw new BusinessException(Messages.NegativeProductPrice);
            }

            if (categoryId <= 0)
            {
                throw new BusinessException(Messages.InvalidId);
            }

            return _categoryRepository.GetbyId(categoryId)
                ?? throw new BusinessException(Messages.CategoryNotFound);
        }

        public void UpdateProduct(int id ,string name , int count , decimal price , int categoryId)
        {
            var product = GetProductById(id);
            var category = ValidateProductDetails(name, count, price, categoryId);

            product.Name = name.Trim();
            product.Count = count;
            product.Price = price;
            product.Category = category;

            _productRepository.Update(product);
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAll();
        }

        public List<Product> SortProductsByPrice()
        {
            return GetAllProducts()
                .OrderBy(product => product.Price)
                .ToList();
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
