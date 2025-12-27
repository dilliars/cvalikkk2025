using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp.Data;
using WarehouseApp.Services;
using Microsoft.EntityFrameworkCore;

namespace WarehouseApp.ViewModels
{
    public class ProductEditViewModel : ViewModelBase
    {
        private readonly DbService _db = new();

        public Product Product { get; }
        public bool IsNew => Product.ProductId == 0;

        public string Name
        {
            get => Product.Name;
            set => Product.Name = value;
        }

        public string Article
        {
            get => Product.Article;
            set => Product.Article = value;
        }

        public string Unit
        {
            get => Product.Unit;
            set => Product.Unit = value;
        }

        public int? MinStock
        {
            get => Product.MinStock;
            set => Product.MinStock = value;
        }

        public List<ProductCategory> Categories { get; } = new();
        public ProductCategory? SelectedCategory
        {
            get => Product.Category;
            set => Product.Category = value ?? throw new ArgumentNullException();
        }

        public ProductEditViewModel(Product? product = null)
        {
            Product = product ?? new Product { Category = new ProductCategory() };

            Categories = _db.Context.ProductCategories.AsNoTracking().ToList();

            if (!IsNew)
                SelectedCategory = Categories.FirstOrDefault(c => c.CategoryId == Product.CategoryId);
            else
                SelectedCategory = Categories.FirstOrDefault();
        }

        public bool Save()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Article) ||
                string.IsNullOrWhiteSpace(Unit) || SelectedCategory == null)
                return false;

            Product.CategoryId = SelectedCategory.CategoryId;

            if (IsNew)
                _db.Context.Products.Add(Product);
            else
                _db.Context.Products.Update(Product);

            _db.SaveChanges();
            return true;
        }
    }
}
