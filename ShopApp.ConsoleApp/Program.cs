using ShopApp.ConsoleApp;
using ShopApp.Application.Services;
using ShopApp.ConsoleApp.Controllers;
using ShopApp.Infrastructure.Data;
using ShopApp.Infrastructure.Repository;

var context = new AppDbContext();
var categories = new CategoryRepository(context);
var products = new ProductRepository(context);
var categoryService = new CategoryService(categories, products);
var categoryController = new CategoryController(categoryService);
var productController = new ProductController(new ProductService(products, categories), categoryService);

new ConsoleMenu(categoryController, productController).Run();
