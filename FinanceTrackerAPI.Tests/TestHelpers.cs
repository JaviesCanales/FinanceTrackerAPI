using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTrackerAPI.Tests
{
    public static class TestHelpers
    {
        
            public static void SetUser(ControllerBase controller, int userId = 1)
            {
                controller.ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                        {
                            new Claim (ClaimTypes.NameIdentifier, userId.ToString())
                        }, "test"))
                    }        
                };
            }
        }
    }