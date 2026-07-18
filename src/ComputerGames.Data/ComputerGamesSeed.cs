using ComputerGames.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerGames.Data;

public static class ComputerGamesSeed
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = "Екшън", Description = "Категория за игри: Екшън.", Icon = "★", IsActive = true },
    new Category { Id = 2, Name = "Стратегия", Description = "Категория за игри: Стратегия.", Icon = "★", IsActive = true },
    new Category { Id = 3, Name = "Спорт", Description = "Категория за игри: Спорт.", Icon = "★", IsActive = true },
    new Category { Id = 4, Name = "Приключение", Description = "Категория за игри: Приключение.", Icon = "★", IsActive = true },
    new Category { Id = 5, Name = "Симулация", Description = "Категория за игри: Симулация.", Icon = "★", IsActive = true }
        );
        modelBuilder.Entity<TopicGroup>().HasData(
    new TopicGroup { Id = 1, Name = "PC", Description = "Група „PC“ в приложението.", Focus = "Платформа", IsActive = true },
    new TopicGroup { Id = 2, Name = "PlayStation", Description = "Група „PlayStation“ в приложението.", Focus = "Платформа", IsActive = true },
    new TopicGroup { Id = 3, Name = "Xbox", Description = "Група „Xbox“ в приложението.", Focus = "Платформа", IsActive = true },
    new TopicGroup { Id = 4, Name = "Nintendo", Description = "Група „Nintendo“ в приложението.", Focus = "Платформа", IsActive = true },
    new TopicGroup { Id = 5, Name = "Mobile", Description = "Група „Mobile“ в приложението.", Focus = "Платформа", IsActive = true }
        );
        modelBuilder.Entity<CatalogItem>().HasData(
    new CatalogItem { Id = 1, Title = "Minecraft", CategoryId = 4, TopicGroupId = 1, ShortDescription = "Популярна sandbox игра.", Details = "Играчът строи, изследва и оцелява в отворен свят.", MainInfo = "creative", SecondaryInfo = "Цена: 49.00 лв.", NumericValue = 49.00m, Rating = 4.5, IsFeatured = true, IsAccessible = true, Tag = "Приключение" },
    new CatalogItem { Id = 2, Title = "FIFA 26", CategoryId = 3, TopicGroupId = 2, ShortDescription = "Футболна игра със съвременни отбори.", Details = "Подходяща за фенове на футбола и мултиплейър.", MainInfo = "спорт", SecondaryInfo = "Цена: 129.00 лв.", NumericValue = 129.00m, Rating = 4.6, IsFeatured = true, IsAccessible = true, Tag = "Спорт" },
    new CatalogItem { Id = 3, Title = "Age of Empires", CategoryId = 2, TopicGroupId = 1, ShortDescription = "Класическа стратегическа игра.", Details = "Развива управление на ресурси и тактическо мислене.", MainInfo = "историческа стратегия", SecondaryInfo = "Цена: 39.00 лв.", NumericValue = 39.00m, Rating = 4.7, IsFeatured = true, IsAccessible = true, Tag = "Стратегия" },
    new CatalogItem { Id = 4, Title = "Forza Horizon", CategoryId = 5, TopicGroupId = 3, ShortDescription = "Състезателна игра с красив отворен свят.", Details = "Предлага автомобили, състезания и свободно каране.", MainInfo = "racing", SecondaryInfo = "Цена: 89.00 лв.", NumericValue = 89.00m, Rating = 4.8, IsFeatured = true, IsAccessible = true, Tag = "Симулация" },
    new CatalogItem { Id = 5, Title = "Zelda", CategoryId = 4, TopicGroupId = 4, ShortDescription = "Приключенска игра с пъзели и свят за изследване.", Details = "Една от емблематичните поредици.", MainInfo = "adventure", SecondaryInfo = "Цена: 119.00 лв.", NumericValue = 119.00m, Rating = 4.4, IsFeatured = true, IsAccessible = true, Tag = "Приключение" },
    new CatalogItem { Id = 6, Title = "Clash Royale", CategoryId = 2, TopicGroupId = 5, ShortDescription = "Мобилна игра с карти и битки.", Details = "Бързи мачове и състезателна система.", MainInfo = "mobile", SecondaryInfo = "Цена: 0.00 лв.", NumericValue = 0.00m, Rating = 4.5, IsFeatured = true, IsAccessible = true, Tag = "Стратегия" }
        );
        modelBuilder.Entity<SavedPlan>().HasData(
    new SavedPlan { Id = 1, PlanCode = "COM-0001", CatalogItemId = 1, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 11), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 11) },
    new SavedPlan { Id = 2, PlanCode = "COM-0002", CatalogItemId = 2, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 12), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 12) },
    new SavedPlan { Id = 3, PlanCode = "COM-0003", CatalogItemId = 3, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 13), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 13) },
    new SavedPlan { Id = 4, PlanCode = "COM-0004", CatalogItemId = 4, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 14), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 14) },
    new SavedPlan { Id = 5, PlanCode = "COM-0005", CatalogItemId = 5, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 15), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 15) }
        );
        modelBuilder.Entity<Review>().HasData(
    new Review { Id = 1, CatalogItemId = 1, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 16) },
    new Review { Id = 2, CatalogItemId = 2, AuthorName = "Богомил Иринчев", Rating = 4, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 17) },
    new Review { Id = 3, CatalogItemId = 3, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 18) },
    new Review { Id = 4, CatalogItemId = 4, AuthorName = "Богомил Иринчев", Rating = 4, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 19) },
    new Review { Id = 5, CatalogItemId = 5, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 20) }
        );
    }
}
