using System.Web.Mvc;
using CustomerAjaxDemo.Models;

namespace CustomerAjaxDemo.Controllers
{
    public class CustomerController : Controller
    {
        CustomerDAL dal = new CustomerDAL();

        // Main page with list of customers
        public ActionResult Index()
        {
            var customers = dal.GetAllCustomers();
            return View(customers);
        }

        // AJAX endpoint for customer details
        public ActionResult Details(int id)
        {
            var customer = dal.GetCustomerById(id);
            return PartialView("_CustomerDetails", customer);
        }
    }
}
