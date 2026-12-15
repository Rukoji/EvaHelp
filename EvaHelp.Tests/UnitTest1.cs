using EvaHelp.Controllers;
using EvaHelp.Data;
using EvaHelp.Models;
using EvaHelp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Security.Claims;

namespace EvaHelp.Tests
{
    public class InventoryTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private FoodInventoryController CreateControllerWithUser(AppDbContext context, string username = "admin@evahelp.com")
        {
            var controller = new FoodInventoryController(context);
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username)
            }, "mock"));

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            return controller;
        }

        // FEATURE 1: FIFO Sorting & 14-Day Expiration Alert Logic
        [Test]
        public void SortByFifo_OrdersItemsByEarliestExpirationFirst()
        {
            var items = new List<FoodItem>
            {
                new FoodItem { Id = 1, ItemName = "Canned Sardines", ExpirationDate = new DateTime(2026, 12, 30) },
                new FoodItem { Id = 2, ItemName = "Well-Milled Rice", ExpirationDate = new DateTime(2026, 12, 18) },
                new FoodItem { Id = 3, ItemName = "Bottled Water", ExpirationDate = new DateTime(2026, 12, 22) }
            };

            var sorted = InventoryLogic.SortByFifo(items);

            Assert.That(sorted[0].ItemName, Is.EqualTo("Well-Milled Rice"));
            Assert.That(sorted[1].ItemName, Is.EqualTo("Bottled Water"));
            Assert.That(sorted[2].ItemName, Is.EqualTo("Canned Sardines"));
        }

        [Test]
        public void ExpirationAlerts_CorrectlyFlagExpiringSoonAndExpiredItems()
        {
            var referenceDate = new DateTime(2026, 12, 15);

            var expiredItem = new FoodItem { ExpirationDate = new DateTime(2026, 12, 14) };
            var expiringSoonItem = new FoodItem { ExpirationDate = new DateTime(2026, 12, 25) }; // 10 days left
            var safeItem = new FoodItem { ExpirationDate = new DateTime(2027, 01, 15) }; // 31 days left

            Assert.That(expiredItem.IsExpired(referenceDate), Is.True);
            Assert.That(expiredItem.IsExpiringSoon(referenceDate), Is.False);

            Assert.That(expiringSoonItem.IsExpired(referenceDate), Is.False);
            Assert.That(expiringSoonItem.IsExpiringSoon(referenceDate), Is.True);

            Assert.That(safeItem.IsExpired(referenceDate), Is.False);
            Assert.That(safeItem.IsExpiringSoon(referenceDate), Is.False);
        }

        // FEATURE 2: Edit & Delete Audit Log Business Logic
        [Test]
        public async Task Edit_UpdatesItemAndRecordsChangeDetailsInInventoryLogs()
        {
            using var context = GetInMemoryDbContext();
            var item = new FoodItem
            {
                ItemName = "Corned Beef",
                Category = "Canned Goods",
                Quantity = 20,
                Unit = "cans",
                ExpirationDate = new DateTime(2027, 5, 1),
                StorageLocation = "Shelf A"
            };
            context.FoodItems.Add(item);
            await context.SaveChangesAsync();

            var controller = CreateControllerWithUser(context, "staff@evahelp.com");

            var updated = new FoodItem
            {
                Id = item.Id,
                ItemName = "Corned Beef",
                Category = "Canned Goods",
                Quantity = 35, // Changed from 20 -> 35
                Unit = "cans",
                ExpirationDate = new DateTime(2027, 5, 1),
                StorageLocation = "Shelf A"
            };

            await controller.Edit(updated);

            var log = await context.InventoryLogs.FirstOrDefaultAsync();
            Assert.That(log, Is.Not.Null);
            Assert.That(log!.Action, Is.EqualTo("Edit"));
            Assert.That(log.PerformedBy, Is.EqualTo("staff@evahelp.com"));
            Assert.That(log.Changes, Does.Contain("Quantity: 20 → 35"));
        }

        [Test]
        public async Task Delete_RemovesItemAndPreservesDeleteAuditLog()
        {
            using var context = GetInMemoryDbContext();
            var item = new FoodItem
            {
                ItemName = "Instant Noodles",
                Category = "Instant Noodles",
                Quantity = 50,
                Unit = "packs",
                ExpirationDate = new DateTime(2027, 3, 10)
            };
            context.FoodItems.Add(item);
            await context.SaveChangesAsync();

            var controller = CreateControllerWithUser(context, "admin@evahelp.com");

            await controller.Delete(item.Id);

            Assert.That(await context.FoodItems.CountAsync(), Is.EqualTo(0));

            var log = await context.InventoryLogs.FirstOrDefaultAsync();
            Assert.That(log, Is.Not.Null);
            Assert.That(log!.Action, Is.EqualTo("Delete"));
            Assert.That(log.ItemName, Is.EqualTo("Instant Noodles"));
            Assert.That(log.PerformedBy, Is.EqualTo("admin@evahelp.com"));
        }
    }
}
