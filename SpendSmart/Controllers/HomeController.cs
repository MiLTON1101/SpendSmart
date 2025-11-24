using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SpendSmart.Models;

namespace SpendSmart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly SpendSmart_DB_Context _dbContext;


        public HomeController(ILogger<HomeController> logger, SpendSmart_DB_Context dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public IActionResult Expenses()
        {
            var allExpenses = _dbContext.Expenses.ToList();

            var totalExpenses = allExpenses.Sum(x => x.Value);

            ViewBag.Expenses = totalExpenses;

            return View(allExpenses);
        }

        public IActionResult CreateEditExpense(int? id)
        {
            if(id != null)
            {
                var expenseDB = _dbContext.Expenses.SingleOrDefault(expense => expense.ID == id);
                return View(expenseDB);
            }

            return View(new Expense());
        }

        public IActionResult DeleteExpense(int id)
        {
            var expenseDB = _dbContext.Expenses.SingleOrDefault(expense => expense.ID == id);
            _dbContext.Expenses.Remove(expenseDB);
            _dbContext.SaveChanges();
            return RedirectToAction("Expenses");
        }

        public IActionResult CreateEditExpenseForm(Expense model)
        {
            if(model.ID == 0){
                // Create
                _dbContext.Expenses.Add(model);
            }
            else{
                // Update
                _dbContext.Expenses.Update(model);
            }
            _dbContext.SaveChanges();

            return RedirectToAction("Expenses");
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
