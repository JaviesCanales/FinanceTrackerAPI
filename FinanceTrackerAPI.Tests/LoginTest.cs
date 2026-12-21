using FinanceTrackerAPI.Controllers;
using FinanceTrackerAPI.Data;
using FinanceTrackerAPI.DTOs;
using FinanceTrackerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace FinanceTrackerAPI.Tests;

public class LoginTests
{
    private LoginController CreateController(AppDbContext context)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                // TODO: Jwt key, issuer audience
                { "Jwt:Key", "this-is-a-test-key-with-at-least-32-characters!" },
                { "Jwt:Issuer", "test-issuer" },
                { "Jwt:Audience", "test-audience" }
            })
            .Build();
        return new LoginController(context, config);
    }

    [Fact]
    public void Login_ValidCredentials_ReturnsToken()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AppDbContext(options);

        context.Users.Add(new User
        {
            Email = "test@example.com",
            Name = "Test User",
            Password = BCrypt.Net.BCrypt.HashPassword("password123")
        });
        context.SaveChanges();

        var controller = CreateController(context);
        var dto = new LoginDTO
        {
            Email = "test@example.com",
            Password = "password123"
        };
        var result = controller.Login(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void Login_Invalid_Password_Returns401()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AppDbContext(options);

        context.Users.Add(new User
        {
            Email = "test@example.com",
            Name = "Test User",
            Password = BCrypt.Net.BCrypt.HashPassword("password123")
        });
        context.SaveChanges();

        var controller = CreateController(context);
        var dto = new LoginDTO
        {
            Email = "test@example.com",
            Password = "password3"
        };
        var result = controller.Login(dto);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public void Login_UnknownEmail_ReturnsNotFound()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AppDbContext(options);

        context.Users.Add(new User
        {
            Email = "test@example.com",
            Name = "Test User",
            Password = BCrypt.Net.BCrypt.HashPassword("password123")
        });
        context.SaveChanges();

        var controller = CreateController(context);
        var dto = new LoginDTO
        {
            Email = "st@example.com",
            Password = "password123"
        };
        var result = controller.Login(dto);

        Assert.IsType<NotFoundResult>(result);
    }

}


