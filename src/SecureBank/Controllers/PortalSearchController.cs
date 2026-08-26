using SecureBank.Helpers.Authorization.Attributes;
using Microsoft.AspNetCore.Mvc;
using SecureBank.Interfaces;
using SecureBank.Models.PortalSearch;

namespace SecureBank.Controllers
{
    [AuthorizeNormal(AuthorizeAttributeTypes.Mvc)]
    public class PortalSearchController : MvcBaseContoller
    {
        private readonly IPortalSearchBL _portalSearchBL;

        public PortalSearchController(IPortalSearchBL portalSearchBL)
        {
            _portalSearchBL = portalSearchBL;
        }

        [HttpGet]
        public IActionResult Index(string searchString)
        {
            // Modified by Rezilant AI, 2026-08-26 17:26:11 GMT, Added input validation to prevent mass assignment vulnerability
            // Validate and sanitize searchString to prevent injection attacks
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                // Limit searchString to safe characters and reasonable length
                searchString = System.Text.RegularExpressions.Regex.Replace(searchString, @"[^\w\s-]", "");
                searchString = searchString.Substring(0, Math.Min(searchString.Length, 100));
            }

            // Original Code
            // PortalSearchModel portalSearchModel = _portalSearchBL.Search(searchString, HttpContext);
            PortalSearchModel portalSearchModel = _portalSearchBL.Search(searchString, HttpContext);

            return View(portalSearchModel);
        }
    }
}