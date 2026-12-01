using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Extensions;
using ShopApp.Application.Interfaces.Repository;
using ShopApp.Domain.Models;

namespace ShopApp.Application.Services
{
    public class CategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryService(ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        public Category CreateCategory(string name)
        {
            string validName = ValidateName(name);
            var category = new Category(0, validName);
            
            _categoryRepository.Add(category);
            return category;
        }

        public Category GetCategoryById(int id)
        {
            if(id <= 0)
            {
                throw new BusinessException(Messages.InvalidId);
            }
            return _categoryRepository.GetbyId(id) ?? throw new BusinessException(Messages.CategoryNotFound);
        }

        public void UpdateCategory(int id,string name)
        {
            var category = GetCategoryById(id);
            string validName = ValidateName(name);

            category.Name = validName;
            _categoryRepository.Update(category);
        }

        public void DeleteCategoryById(int id)
        {
            var category = GetCategoryById(id);

            bool hasProducts = _productRepository.GetAll().Any(product => product.Category.Id == id);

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

        public List<Category> SortCategoriesByName()
        {
            return GetAllCategories().OrderBy(category => category.Name , StringComparer.CurrentCultureIgnoreCase).ToList();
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

        private static string ValidateName(string name)
        {
            if (name.IsBlank())
            {
                throw new BusinessException(Messages.EmptyCategoryName);
            }
            return name.Trim();
        }
    }
}
