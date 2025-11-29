using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProgressHub.Factories;
using ProgressHub.Models;


namespace ProgressHub.Models.Middlewares
{
    public class VisitorMiddleware
    {
        private readonly RequestDelegate _next;
        // private readonly IUnitOfWork _myUnit;

        public VisitorMiddleware(RequestDelegate next   /*,IUnitOfWork unitOfWork*/)
        {
            _next = next;
            // _myUnit = unitOfWork;
        }

        /*
            Your middleware is trying to resolve a Scoped service (IUnitOfWork / DbContext) from the Root container. Middleware must use DI scopes correctly.

            Why the error happens

            Middleware is created once at app startup.
            But AppDbContext and IUnitOfWork are Scoped (per-request).
            ASP.NET Core does not allow a scoped service to be injected into middleware’s constructor.

            Correct fix:
            You must inject IUnitOfWork inside InvokeAsync` using a scope, not in the middleware constructor.

            Explanation

            ASP.NET Core allows injecting scoped services directly into InvokeAsync, not the constructor.
            This ensures the middleware receives a fresh scoped instance per request.
            
            Summary
            Do not inject IUnitOfWork in the middleware constructor.
            Inject it into InvokeAsync instead.
        */

        public async Task InvokeAsync(HttpContext context, IUnitOfWork unitOfWork)
        {

            {
                // Use a simple check for authentication status at the start of the middleware.
                // If the user is logged in → skip all visitor logic.
                // ASP.NET Core exposes this cleanly:

                if (context.User.Identity?.IsAuthenticated == true)
                {
                    await _next(context);
                    return;
                }

                // 1. Try to read VisitorId from cookie
                if (!context.Request.Cookies.TryGetValue("VisitorId", out var visitorId))
                {
                    // Cookie missing → create new visitor
                    visitorId = await CreateNewVisitor(context, unitOfWork);
                }

                // 2. Validate visitor from DB
                var visitor = unitOfWork.visitors.FindById(visitorId);

                if (visitor == null)
                {
                    // Cookie exists but invalid → create new visitor
                    visitorId = await CreateNewVisitor(context, unitOfWork);
                }

                await _next(context);
            }

        }

        private async Task<string> CreateNewVisitor(HttpContext context, IUnitOfWork _myUnit)
        {
            var newId = Guid.NewGuid().ToString();

            context.Response.Cookies.Append("VisitorId", newId, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            var visitor = new Visitor
            {
                Id = newId,
                CreatedAt = DateTime.UtcNow
            };

            _myUnit.visitors.AddOne(visitor);

            return newId;
        }


    }

}

