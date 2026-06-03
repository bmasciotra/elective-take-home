using BusinessInterfaces.Data.Cohort;
using BusinessInterfaces.Data.Exception;
using BusinessInterfaces.Data.Waitlist;
using BusinessLogic.Context;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace EL.Tests;

/// <summary>
/// Test suite for the WaitlistService
///
/// Please note that Docker must be installed and running for these tests to pass/compile.
/// </summary>
public class WaitlistTests
{
    private ElectiveContext _context;
    private WaitlistService _waitlistService;

    [SetUp]
    public async Task Setup()
    {
        // Test Container
        PostgreSqlContainer dbContainer = new PostgreSqlBuilder()
            .WithImage("public.ecr.aws/docker/library/postgres:16-alpine")
            .WithDatabase("testdb")
            .WithUsername("testuser")
            .WithPassword("testpass")
            .WithCleanUp(true)
            .Build();

        await dbContainer.StartAsync();
        var options = new DbContextOptionsBuilder<ElectiveContext>()
            .UseNpgsql(dbContainer.GetConnectionString(),
                pg => pg.MigrationsAssembly("SF.API"))
            .Options;

        _context = new ElectiveContext(options);

        await _context.Database.EnsureCreatedAsync();

        _waitlistService = new WaitlistService(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Verifies a simple create of a waitlist succeeds
    /// </summary>
    [Test]
    public async Task CreateWaitlist_Succeeds()
    {
        // Arrange
        Waitlist waitlist = new Waitlist
        {
            Capacity = 5,
            Name = "Test Waitlist",
            Entries =
            [
                new Cohort
                {
                    Order = 1,
                    NumberOfCreators = 3
                },
            ]
        };


        // Act
        Waitlist newWaitlist = await _waitlistService.Create(waitlist);

        // Assert
        Assert.That(newWaitlist, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(newWaitlist.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(newWaitlist.Entries, Is.Not.Empty);
            Assert.That(newWaitlist.Entries.Count, Is.EqualTo(waitlist.Entries.Count));
            Assert.That(newWaitlist.Entries.First().Order, Is.EqualTo(waitlist.Entries.First().Order));
            Assert.That(newWaitlist.Entries.First().NumberOfCreators,
                Is.EqualTo(waitlist.Entries.First().NumberOfCreators));
            Assert.That(waitlist.Name, Is.EqualTo(newWaitlist.Name));
        });
    }

    /// <summary>
    /// Verifies that the total number of creators waiting in all waitlists is calculated correctly
    /// </summary>
    [Test]
    public async Task GetTotalNumberOfCreatorsWaiting_Succeeds()
    {
        // Arrange - seed two waitlists with a known number of creators
        await _waitlistService.Create(new Waitlist
        {
            Capacity = 5,
            Name = "Waitlist A",
            Entries = [new Cohort { Order = 1, NumberOfCreators = 3 }]
        });

        await _waitlistService.Create(new Waitlist
        {
            Capacity = 10,
            Name = "Waitlist B",
            Entries = [new Cohort { Order = 1, NumberOfCreators = 7 }]
        });

        // Act
        int total = await _waitlistService.GetTotalNumberOfCreatorsWaiting();

        // Assert - 3 from A + 7 from B
        Assert.That(total, Is.EqualTo(10));
    }

    /// <summary>
    /// Verifies that a waitlist cannot be created with a capacity of zero
    /// </summary>
    [Test]
    public void Create_Throws_WhenCapacityIsZero()
    {
        // Arrange
        Waitlist waitlist = new Waitlist
        {
            Capacity = 0,
            Name = "Invalid Waitlist"
        };

        // Act + Assert
        BusinessException ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.Create(waitlist));

        Assert.That(ex.Message, Is.EqualTo("Waitlist capacity must be between 3 and 50"));
    }

    /// <summary>
    /// Verifies that a waitlist cannot be created with a capacity below the minimum
    /// </summary>
    [Test]
    public void Create_Throws_WhenCapacityBelowMinimum()
    {
        // Arrange - a capacity below the minimum of 3
        Waitlist waitlist = new Waitlist
        {
            Capacity = 2,
            Name = "Invalid Waitlist"
        };

        // Act + Assert
        BusinessException ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.Create(waitlist));

        Assert.That(ex.Message, Is.EqualTo("Waitlist capacity must be between 3 and 50"));
    }

    /// <summary>
    /// Verifies that a waitlist can be created at the minimum capacity boundary
    /// </summary>
    [Test]
    public async Task CreateWaitlist_Succeeds_AtMinimumCapacity()
    {
        // Arrange + Act - capacity of exactly 3 is a valid boundary
        Waitlist created = await _waitlistService.Create(new Waitlist
        {
            Capacity = 3,
            Name = "Minimum Capacity Waitlist"
        });

        // Assert
        Assert.That(created, Is.Not.Null);
        Assert.That(created.Capacity, Is.EqualTo(3));
    }

    /// <summary>
    /// Verifies that a waitlist cannot be created with a capacity above the maximum
    /// </summary>
    [Test]
    public void Create_Throws_WhenCapacityExceedsMaximum()
    {
        Waitlist waitlist = new Waitlist
        {
            Capacity = 51,
            Name = "Invalid Waitlist"
        };

        BusinessException ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.Create(waitlist));

        Assert.That(ex.Message, Is.EqualTo("Waitlist capacity must be between 3 and 50"));
    }

    /// <summary>
    /// Verifies that a waitlist cannot be created when a single cohort exceeds the waitlist capacity
    /// </summary>
    [Test]
    public void Create_Throws_WhenCohortExceedsCapacity()
    {
        // Arrange - a cohort with more creators than the waitlist can hold
        Waitlist waitlist = new Waitlist
        {
            Capacity = 5,
            Name = "Oversized Cohort",
            Entries = [new Cohort { Order = 1, NumberOfCreators = 6 }] // <- Invalid cohort
        };

        // Act + Assert
        BusinessException ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.Create(waitlist));

        Assert.That(ex.Message, Is.EqualTo("A cohort exceeds the waitlist capacity"));
    }

    /// <summary>
    /// Verifies the number of creators waiting in a single waitlist is calculated correctly
    /// </summary>
    [Test]
    public async Task GetNumberOfCreatorsWaiting_Succeeds()
    {
        // Arrange
        Waitlist created = await _waitlistService.Create(new Waitlist
        {
            Capacity = 5,
            Name = "Counting Waitlist",
            Entries =
            [
                new Cohort
                {
                    Order = 1,
                    NumberOfCreators = 5
                },
                new Cohort
                {
                    Order = 2,
                    NumberOfCreators = 5
                },
                new Cohort
                {
                    Order = 2,
                    NumberOfCreators = 3
                }
            ]
        });

        // Act
        int waiting = await _waitlistService.GetNumberOfCreatorsWaiting(created.Id);

        // Assert
        Assert.That(waiting, Is.EqualTo(13));
    }

    [Test]
    public async Task CreatingWaitlist_CompactionSucceeds()
    {
        // Arrange + Act - capacity 5 with 9 Creators should make 2 Cohorts [4,5]
        Waitlist created = await _waitlistService.Create(new Waitlist
        {
            Capacity = 5,
            Name = "Counting Waitlist",
            Entries =
            [
                new Cohort
                {
                    Order = 1,
                    NumberOfCreators = 3
                },
                new Cohort
                {
                    Order = 2,
                    NumberOfCreators = 2
                },
                new Cohort
                {
                    Order = 2,
                    NumberOfCreators = 4
                }
            ]
        });

        // Assert
        Assert.That(created.Entries.First().NumberOfCreators, Is.EqualTo(5));
        Assert.That(created.Entries.Last().NumberOfCreators, Is.EqualTo(4));
    }

    [Test]
    public async Task CreateWaitlist_Succeeds_NoCohorts()
    {
        // Arrange + Act
        Waitlist created = await _waitlistService.Create(new Waitlist
        {
            Capacity = 5,
            Name = "Counting Waitlist",
        });

        // Assert
        Assert.That(created, Is.Not.Null);
        Assert.That(created.Name, Is.EqualTo("Counting Waitlist"));
        Assert.That(created.Entries, Is.Empty);
    }

    #region GetWaitlist Tests

    [Test]
    public async Task GetWaitlist_Succeeds()
    {
        Waitlist mock = await CreateMockWaitlist();
        Waitlist? found = await _waitlistService.GetWaitlist(mock.Id);

        Assert.That(found, Is.Not.Null);
        Assert.That(found, Is.EqualTo(mock));
    }

    [Test]
    public async Task GetWaitlist_Succeeds_ReturnsNullIfNotFound()
    {
        Guid id = Guid.NewGuid();
        Waitlist? found = await _waitlistService.GetWaitlist(id);

        Assert.That(found, Is.Null);
    }

    #endregion

    #region GetAllWaitlists Tests

    [Test]
    public async Task GetAllWaitlists_Succeeds()
    {
        List<Waitlist> waitlists = new List<Waitlist>();

        for (int i = 0; i < 5; i++)
        {
            Waitlist created = await CreateMockWaitlist();
            waitlists.Add(created);
        }

        IEnumerable<WaitlistDto> all = await _waitlistService.GetAllWaitlists();

        WaitlistDto[] waitlistDtos = all as WaitlistDto[] ?? all.ToArray();

        Assert.That(waitlistDtos, Is.Not.Empty);
        Assert.That(waitlistDtos.Length, Is.EqualTo(waitlists.Count));

        waitlists.ForEach(w =>
        {
            Assert.That(waitlistDtos.Any(d => d.Waitlist.Id == w.Id));
            Assert.That(waitlistDtos.Any(d => d.Waitlist.Name == w.Name));
            Assert.That(waitlistDtos.Any(d => d.Waitlist.Capacity == w.Capacity));
            Assert.That(waitlistDtos.Any(d => d.Waitlist.UpdatedAt == w.UpdatedAt));
            Assert.That(waitlistDtos.Any(d => d.Waitlist.CreatedAt == w.CreatedAt));
            Assert.That(waitlistDtos.Any(d => d.Waitlist.Entries.Count == w.Entries.Count));
        });
    }

    [Test]
    public async Task GetAllWaitlists_Succeeds_ReturnsEmptyListIfNoneExist()
    {
        IEnumerable<WaitlistDto> all = await _waitlistService.GetAllWaitlists();
        Assert.That(all, Is.Empty);
    }

    #endregion

    #region GetNumberOfCreatorsWaiting Tests

    [Test]
    public async Task GetNumberOfCreatorsWaiting_Fails_NoWaitlistFound()
    {
        Guid id = Guid.NewGuid();
        NotFoundException? waiting =
            Assert.ThrowsAsync<NotFoundException>(async () => await _waitlistService.GetNumberOfCreatorsWaiting(id));

        Assert.That(waiting, Is.Not.Null);
        Assert.That(waiting.Message, Is.EqualTo($"Waitlist with ID: {id} not found"));
    }

    #endregion

    #region GetTotalNumberOfCreatorsWaiting Tests

    [Test]
    public async Task GetTotalNumberOfCreatorsWaiting_Succeeds_NoneFound()
    {
        int none = await _waitlistService.GetTotalNumberOfCreatorsWaiting();
        Assert.That(none, Is.EqualTo(0));
    }

    #endregion


    #region DequeueCreators Tests

    /// <summary>
    /// Dequeuing fewer creators than the first cohort holds decrements that cohort
    /// </summary>
    [Test]
    public async Task DequeueCreators_Succeeds_PartialCohort()
    {
        IList<Cohort> cohorts = CreateMockCohorts();
        Waitlist waitlist = await CreateMockWaitlist(cohorts);

        DequeueCreatorsRequest request = new DequeueCreatorsRequest
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 3
        };

        Waitlist modified = await _waitlistService.DequeueCreators(request);

        // Will still be 3
        Assert.That(modified.Entries.Count, Is.EqualTo(cohorts.Count));
        Assert.That(modified.Entries.Last().NumberOfCreators, Is.EqualTo(2));
    }

    /// <summary>
    /// Dequeuing exactly the first cohort's size removes that cohort
    /// </summary>
    [Test]
    public async Task DequeueCreators_Succeeds_RemovesFullCohort()
    {
        // Arrange - [5,5,5], dequeue 5 should drop the first cohort leaving [5,5]
        IList<Cohort> cohorts = CreateMockCohorts();
        Waitlist waitlist = await CreateMockWaitlist(cohorts);

        DequeueCreatorsRequest request = new DequeueCreatorsRequest
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 5
        };

        // Act
        Waitlist modified = await _waitlistService.DequeueCreators(request);

        // Assert - one less cohort, 10 creators remaining
        Assert.That(modified.Entries.Count, Is.EqualTo(cohorts.Count - 1));
        Assert.That(modified.Entries.Sum(c => c.NumberOfCreators), Is.EqualTo(10));
    }

    /// <summary>
    /// Dequeuing across cohort boundaries removes/decrements and rebalances the remaining cohorts
    /// </summary>
    [Test]
    public async Task DequeueCreators_Succeeds_RebalancesAcrossCohorts()
    {
        // Arrange - [5,5,5], dequeue 7 removes the first cohort and eats into the second -> rebalanced to [5,3]
        IList<Cohort> cohorts = CreateMockCohorts();
        Waitlist waitlist = await CreateMockWaitlist(cohorts);

        DequeueCreatorsRequest request = new DequeueCreatorsRequest
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 7
        };

        // Act
        Waitlist modified = await _waitlistService.DequeueCreators(request);

        // Assert - 8 creators packed into [5,3]
        Assert.That(modified.Entries.Count, Is.EqualTo(2));
        Assert.That(modified.Entries.First().NumberOfCreators, Is.EqualTo(5));
        Assert.That(modified.Entries.Last().NumberOfCreators, Is.EqualTo(3));
    }

    /// <summary>
    /// Dequeuing more creators than exist throws an exception
    /// </summary>
    [Test]
    public async Task DequeueCreators_Fails_TooManyCreatorsRequested()
    {
        // Arrange - [5,5,5] = 15 creators, dequeue 20 (more than exist)
        IList<Cohort> cohorts = CreateMockCohorts();
        Waitlist waitlist = await CreateMockWaitlist(cohorts);

        DequeueCreatorsRequest request = new DequeueCreatorsRequest
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 20
        };

        // Act
        BusinessException? exception =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.DequeueCreators(request));

        // Assert - nothing left in the queue
        Assert.That(exception.Message,
            Is.EqualTo(
                "Requested amount of creators to dequeue is greater than the total amount of creators in the queue. Please choose a valid creator amount"));
    }

    /// <summary>
    /// Dequeuing a negative number of creators throws
    /// </summary>
    [Test]
    public async Task DequeueCreators_Fails_NegativeAmount()
    {
        // Arrange
        Waitlist waitlist = await CreateMockWaitlist(CreateMockCohorts());

        DequeueCreatorsRequest request = new DequeueCreatorsRequest
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = -1
        };

        // Act + Assert
        BusinessException? ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.DequeueCreators(request));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Is.EqualTo("Number of creators to dequeue must not be negative"));
    }

    /// <summary>
    /// Dequeuing zero creators throws
    /// </summary>
    [Test]
    public async Task DequeueCreators_Fails_ZeroAmount()
    {
        // Arrange
        Waitlist waitlist = await CreateMockWaitlist(CreateMockCohorts());

        DequeueCreatorsRequest request = new DequeueCreatorsRequest
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 0
        };

        // Act + Assert
        BusinessException? ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.DequeueCreators(request));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Is.EqualTo("No amount of creators to dequeue was specified"));
    }

    /// <summary>
    /// Dequeuing from a waitlist that does not exist throws
    /// </summary>
    [Test]
    public async Task DequeueCreators_Fails_NoWaitlistFound()
    {
        // Arrange - an id that was never created
        Guid id = Guid.NewGuid();

        DequeueCreatorsRequest request = new DequeueCreatorsRequest
        {
            WaitlistId = id,
            NumberOfCreators = 3
        };

        // Act + Assert
        NotFoundException? ex =
            Assert.ThrowsAsync<NotFoundException>(async () => await _waitlistService.DequeueCreators(request));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Is.EqualTo($"Waitlist with ID: {id} not found"));
    }

    #endregion

    #region AddCreatorsToWaitlist Tests

    /// <summary>
    /// Adding creators tops off an existing partially-full cohort before creating new ones
    /// </summary>
    [Test]
    public async Task AddCreatorsToWaitlist_Succeeds_TopsOffExistingCohort()
    {
        // Arrange - capacity 5 with a single cohort of 3, room for 2 more
        Waitlist waitlist = await CreateMockWaitlist([new Cohort { Order = 1, NumberOfCreators = 3 }]);

        AddCreatorsToWaitList request = new AddCreatorsToWaitList
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 2
        };

        // Act
        WaitlistDto result = await _waitlistService.AddCreatorsToWaitlist(request);

        // Assert - still one cohort, now full at 5
        Assert.That(result.Waitlist.Entries.Count, Is.EqualTo(1));
        Assert.That(result.Waitlist.Entries.First().NumberOfCreators, Is.EqualTo(5));
        Assert.That(result.CreatorsWaiting, Is.EqualTo(5));
    }

    /// <summary>
    /// Adding more creators than remaining room creates new cohorts for the overflow
    /// </summary>
    [Test]
    public async Task AddCreatorsToWaitlist_Succeeds_CreatesNewCohorts()
    {
        // Arrange - capacity 5 with a single cohort of 3
        Waitlist waitlist = await CreateMockWaitlist([new Cohort { Order = 1, NumberOfCreators = 3 }]);

        // Add 9: tops off first cohort to 5 then overflows into [5,2] -> [5,5,2]
        AddCreatorsToWaitList request = new AddCreatorsToWaitList
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 9
        };

        // Act
        WaitlistDto result = await _waitlistService.AddCreatorsToWaitlist(request);

        // Assert - 12 creators packed into 3 cohorts
        Assert.That(result.Waitlist.Entries.Count, Is.EqualTo(3));
        Assert.That(result.CreatorsWaiting, Is.EqualTo(12));
    }

    /// <summary>
    /// Adding a negative number of creators throws
    /// </summary>
    [Test]
    public async Task AddCreatorsToWaitlist_Fails_NegativeAmount()
    {
        // Arrange
        Waitlist waitlist = await CreateMockWaitlist(CreateMockCohorts());

        AddCreatorsToWaitList request = new AddCreatorsToWaitList
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = -1
        };

        // Act + Assert
        BusinessException? ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.AddCreatorsToWaitlist(request));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Is.EqualTo("Number of creators to add must not be negative or 0"));
    }

    /// <summary>
    /// Adding zero creators throws
    /// </summary>
    [Test]
    public async Task AddCreatorsToWaitlist_Fails_ZeroAmount()
    {
        // Arrange
        Waitlist waitlist = await CreateMockWaitlist(CreateMockCohorts());

        AddCreatorsToWaitList request = new AddCreatorsToWaitList
        {
            WaitlistId = waitlist.Id,
            NumberOfCreators = 0
        };

        // Act + Assert
        BusinessException? ex =
            Assert.ThrowsAsync<BusinessException>(async () => await _waitlistService.AddCreatorsToWaitlist(request));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Is.EqualTo("Number of creators to add must not be negative or 0"));
    }

    /// <summary>
    /// Adding creators to a waitlist that does not exist throws
    /// </summary>
    [Test]
    public async Task AddCreatorsToWaitlist_Fails_NoWaitlistFound()
    {
        // Arrange - an id that was never created
        Guid id = Guid.NewGuid();

        AddCreatorsToWaitList request = new AddCreatorsToWaitList
        {
            WaitlistId = id,
            NumberOfCreators = 3
        };

        // Act + Assert
        NotFoundException? ex =
            Assert.ThrowsAsync<NotFoundException>(async () => await _waitlistService.AddCreatorsToWaitlist(request));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Is.EqualTo($"Waitlist with ID: {id} not found"));
    }

    #endregion


    private async Task<Waitlist> CreateMockWaitlist(IList<Cohort>? cohorts = null, int capacity = 5,
        string name = "Test Waitlist")
    {
        Waitlist created = await _waitlistService.Create(new Waitlist
        {
            Capacity = capacity,
            Name = name,
            Entries = cohorts ?? []
        });

        return created;
    }

    private IList<Cohort> CreateMockCohorts(int amount = 3, int capacity = 5)
    {
        IList<Cohort> cohorts = new List<Cohort>();

        for (int i = 0; i < amount; i++)
        {
            cohorts.Add(new Cohort
            {
                Order = i + 1,
                NumberOfCreators = capacity
            });
        }

        return cohorts;
    }
}