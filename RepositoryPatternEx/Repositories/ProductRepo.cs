using RepositoryPatternEx.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RepositoryPatternEx.Repositories
{
	public class ProductRepo:IProduct
	{
		List<Product> products = new List<Product>();
		public ProductRepo() { 
		   //this.products = new List<Product>();
			products.Add(new Product() { ProductID = 1, ProductName = "Mouse", MfgName = "Logitech", Price = 750, ProductDescription = "Three Key" });

			products.Add(new Product() { ProductID = 2, ProductName = "Keyboard", MfgName = "Intex", Price = 1250, ProductDescription = "Multimedia" });

			products.Add(new Product() { ProductID = 3, ProductName = "Monitor", MfgName = "LG", Price = 5750, ProductDescription = "Full HD" });

			products.Add(new Product() { ProductID = 4, ProductName = "webcam", MfgName = "Lenovo", Price = 56750, ProductDescription = "Full HD" });

		}

		public List<Product> GetProducts() {
			return products;
		}

		public void AddProduct(Product product)
		{
			long pid = products.Max(p => p.ProductID);
			pid++;
			product.ProductID = pid;
			products.Add(product);
		}

		public int GetCount()
		{
			return this.products.Count;
		}
	}
}
