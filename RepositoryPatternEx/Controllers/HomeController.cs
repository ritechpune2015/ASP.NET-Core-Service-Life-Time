using Microsoft.AspNetCore.Mvc;
using RepositoryPatternEx.Models;
using RepositoryPatternEx.Repositories;
using System.Linq;

namespace RepositoryPatternEx.Controllers
{
	public class HomeController : Controller
	{
		IProduct repo;
		public HomeController(IProduct repo)
		{
		
			this.repo = repo;
		}

		public IActionResult Index()
		{
			var res = this.repo.GetProducts();
			return View(res.ToList());
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(Product rec)
		{
			if (ModelState.IsValid)
			{
				this.repo.AddProduct(rec);
				//return RedirectToAction("Index");
				return View(rec);
			}

			return View(rec);
		}
	}
}
