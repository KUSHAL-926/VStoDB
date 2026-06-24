using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using VStoDB.Models;

namespace VStoDB.Controllers
{
    public class LoginController : Controller
    {
        private readonly Container _cred;
        public LoginController(IConfiguration configuration)
        {
            var client = new CosmosClient(
            configuration["CosmosDb:Endpoint"],
            configuration["CosmosDb:Key"]);



            _cred = client
                .GetDatabase("StudentDB")
                .GetContainer("LoginCredentials");
        }
        public async Task<IActionResult> Index()
        {
            var query = _cred.GetItemQueryIterator<LgnCred>(
            new QueryDefinition("SELECT * FROM c"));

            List<LgnCred> students = new();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                students.AddRange(response.Where(x => x!= null && !string.IsNullOrEmpty(x.LoginName)&& !string.IsNullOrEmpty(x.LoginPass)));
            }

            return View(students);
        }

        [HttpGet]
        public IActionResult LoginPage()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LoginPage(Credentials cred)
        {
            await Task.Delay(1000);
            var query = new QueryDefinition(
        "SELECT * FROM c WHERE c.LoginName = @loginName")
        .WithParameter("@loginName", cred.UserName);

            var iterator = _cred.GetItemQueryIterator<LgnCred>(query);

            LgnCred? user = null;

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                user = response.FirstOrDefault();

                if (user != null)
                    break;
            }
            if (user.LoginName == null)
            {
                return RedirectToAction("LoginPage");
            }

            if (user.LoginPass == cred.UserPass)
            {

                TempData["UserName"] = cred.UserName;

                return RedirectToAction("StudPage");
            }
            else
            {
                return View();
            }
       




        }
        public IActionResult StudPage()
        {
            ViewBag.Username = TempData["UserName"];
            return View();
        }
        [HttpGet]
        public IActionResult RegisterPage()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterPage(Register reg)
        {
            await Task.Delay(1000);
            var newUser = new LgnCred
            {
                Id = Guid.NewGuid().ToString(),
                LoginName = reg.Name,
                LoginPass = reg.Password
            };

            await _cred.CreateItemAsync(newUser);

            

            return RedirectToAction("LoginPage");
        }
    }
}
