using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.List.IdNamePair.Tests;

public class ListIdNamePairExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task Adding_two_items_checks_both_existing_and_new_ids()
    {
        var items = new System.Collections.Generic.List<Soenneker.Dtos.IdNamePair.IdNamePair>();
        for (int i = 0; i < 20; i++)
            items.Add(new() { Id = i.ToString(), Name = "Existing" });

        items.AddRangeIfNotExists(items);
        items.AddRangeIfNotExists(new Soenneker.Dtos.IdNamePair.IdNamePair[]
        {
            new() { Id = "new", Name = "First" },
            new() { Id = "new", Name = "Second" }
        });
        await Assert.That(items.Count).IsEqualTo(21);
        await Assert.That(items[^1].Name).IsEqualTo("First");
    }

    [Test]
    public void Refresh_keeps_existing_instances_and_appends_new_ids_once()
    {
        var items = new System.Collections.Generic.List<Soenneker.Dtos.IdNamePair.IdNamePair>();
        var incoming = new System.Collections.Generic.List<Soenneker.Dtos.IdNamePair.IdNamePair>();
        for (int i = 0; i < 32; i++)
        {
            items.Add(new() { Id = i.ToString(), Name = "First" });
            incoming.Add(new() { Id = i.ToString(), Name = "Second" });
        }

        items.AddRangeIfNotExists(incoming);
        incoming[30].Id = incoming[31].Id = "new";
        items.AddRangeIfNotExists(incoming);
        if (items.Count != 33 || items[0].Name != "First" || !ReferenceEquals(items[32], incoming[30]))
            throw new System.InvalidOperationException("Refresh lost first occurrence.");
    }

    [Test]
    public void Refresh_with_a_short_tail_preserves_first_instances()
    {
        var items = new System.Collections.Generic.List<Soenneker.Dtos.IdNamePair.IdNamePair>();
        for (int i = 0; i < 32; i++)
            items.Add(new() { Id = i.ToString(), Name = "Original" });
        var source = new System.Collections.Generic.List<Soenneker.Dtos.IdNamePair.IdNamePair>(items)
        {
            new() { Id = "1", Name = "1" }, new() { Id = "new", Name = "new" }, new() { Id = "new", Name = "new" }, new() { Id = "NEW", Name = "NEW" }
        };
        items.AddRangeIfNotExists(source);
        if (items.Count != 34 || !ReferenceEquals(items[32], source[33]) || !ReferenceEquals(items[33], source[35]))
            throw new System.InvalidOperationException("Incorrect refresh tail.");
    }

    [Test]
    public void Failed_range_does_not_leave_ids_in_the_next_call()
    {
        var source = new System.Collections.Generic.List<Soenneker.Dtos.IdNamePair.IdNamePair>();
        for (int i = 0; i < 32; i++)
            source.Add(new() { Id = i.ToString(), Name = i.ToString() });
        var items = new System.Collections.Generic.List<Soenneker.Dtos.IdNamePair.IdNamePair>();
        source[25] = null!;
        try
        {
            items.AddRangeIfNotExists(source);
            throw new System.InvalidOperationException("Expected invalid element to fail.");
        }
        catch (System.NullReferenceException) { }

        source[25] = new() { Id = "25", Name = "25" };
        items.Clear();
        items.AddRangeIfNotExists(source);
        if (items.Count != 32) throw new System.InvalidOperationException("Stale IDs after failure.");
    }
}
