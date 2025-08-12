using RepositoryPatternEx.Models;
using System.Collections.Generic;

namespace RepositoryPatternEx.Repositories
{
	public interface IProduct
	{
		List<Product> GetProducts();
		void AddProduct(Product product);
		int GetCount();
	}
}
