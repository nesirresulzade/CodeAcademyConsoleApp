using ShopApp.Application.Helpers;
using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Extensions;
using ShopApp.Application.Interfaces.Repository;
using ShopApp.Domain.Models;

using ShopApp.Application.Interfaces.Services;

namespace ShopApp.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryService(ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        public string ValidateName(string name, int? currentId = null)
        {
            string validName = ShopValidation.CategoryName(name);
            if (_categoryRepository.GetAll().Any(category => category.Id != currentId &&
                string.Equals(category.Name, validName, StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new BusinessException(Messages.DuplicateCategoryName);
            }
            return validName;
        }

        public Category CreateCategory(string name)
        {
            string validName = ValidateName(name);
            var category = new Category(validName);
            
            _categoryRepository.Add(category);
            return category;
        }

        public Category GetCategoryById(int id)
        {
            if(id <= 0)
            {
                throw new BusinessException(Messages.InvalidId);
            }
            return _categoryRepository.GetById(id) ?? throw new BusinessException(Messages.CategoryNotFound);
        }

        public void UpdateCategory(int id,string name)
        {
            var category = GetCategoryById(id);
            if (string.IsNullOrEmpty(name)) name = category.Name;
            string validName = ValidateName(name, id);
            if (string.Equals(category.Name, validName, StringComparison.CurrentCultureIgnoreCase))
                throw new BusinessException(Messages.UnchangedValues);

            category.Name = validName;
            _categoryRepository.Update(category);
        }

        public void DeleteCategoryById(int id)
        {
            var category = GetCategoryById(id);

            bool hasProducts = _productRepository.HasProductsInCategory(id);

            if (hasProducts)
            {
                throw new BusinessException(Messages.CategoryHasProducts);
            }
            _categoryRepository.Delete(category);
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepository.GetAll();
        }

        public List<Category> SortCategoriesByName(bool descending = false)
        {
            var categories = GetAllCategories();
            var comparer = StringComparer.CurrentCultureIgnoreCase;
            return (descending
                ? categories.OrderByDescending(category => category.Name, comparer)
                : categories.OrderBy(category => category.Name, comparer)).ToList();
        }

        public List<Category> SearchCategoriesByName(string text)
        {
            if (text.IsBlank())
            {
                throw new BusinessException(Messages.EmptySearchText);
            }
            string searchText = text.Trim();

            return GetAllCategories().
                Where(category=> category.Name.Contains(
                searchText,StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

    }
}
