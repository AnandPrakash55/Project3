using EMS.DAL.Data;
using EMS.DAL.Models;
using EMS.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using MockQueryable.Moq;
using Moq;
using NUnit.Framework;

namespace EMS.DAL.Tests;

[TestFixture]
public sealed class EventRepositoryTests
{
    [Test]
    public async Task GetAllEvents_ShouldReturnList()
    {
        var data = new List<EventDetails>
        {
            new()
            {
                EventId = Guid.NewGuid(),
                EventName = "Summit",
                EventCategory = "Tech",
                EventDate = DateTime.UtcNow,
                Status = "Active"
            }
        };

        var mockSet = data.AsQueryable().BuildMockDbSet();

        var mockContext = new Mock<EmsDbContext>(new DbContextOptions<EmsDbContext>());
        mockContext.Setup(c => c.Set<EventDetails>()).Returns(mockSet.Object);

        var repository = new EventRepository(mockContext.Object);

        var result = await repository.GetAllAsync();

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].EventName, Is.EqualTo("Summit"));
    }

    [Test]
    public async Task AddEvent_ShouldInsertSuccessfully()
    {
        var options = new DbContextOptionsBuilder<EmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new EmsDbContext(options);
        var repository = new EventRepository(context);

        var entity = new EventDetails
        {
            EventName = "Workshop",
            EventCategory = "Learning",
            EventDate = DateTime.UtcNow.AddDays(1),
            Status = "In-Active"
        };

        await repository.AddAsync(entity);

        var stored = await context.Events.SingleAsync();
        Assert.That(stored.EventName, Is.EqualTo("Workshop"));
    }

    [Test]
    public async Task DeleteEvent_ShouldRemoveRecord()
    {
        var options = new DbContextOptionsBuilder<EmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new EmsDbContext(options);
        var id = Guid.NewGuid();
        context.Events.Add(new EventDetails
        {
            EventId = id,
            EventName = "ToRemove",
            EventCategory = "Tech",
            EventDate = DateTime.UtcNow,
            Status = "Active"
        });
        await context.SaveChangesAsync();

        var repository = new EventRepository(context);
        await repository.DeleteAsync(id);

        Assert.That(await context.Events.CountAsync(), Is.Zero);
    }
}
