

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ClaimBasedAuth.Models;

namespace ClaimBasedAuth.Controllers
{
    public class ProductController: Controller
    {
        private readonly IAuthorizationService _authorizationService;
        public ProductController(IAuthorizationService service)
        {
            _authorizationService = service;
        }
        public async Task<IActionResult> Edit()
        {
            var authorize = await _authorizationService.AuthorizeAsync(User, new Product { Id = 1, Name="laptop", userId= "f082706c-c712-48c8-bd48-fe0fc318e20e" }, "Edit Access");
            if(authorize.Succeeded == true)
            {
                return View();
            }
            return Forbid();
        }
    }
}
