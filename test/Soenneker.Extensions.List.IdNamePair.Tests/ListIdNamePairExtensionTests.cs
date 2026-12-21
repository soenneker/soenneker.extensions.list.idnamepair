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
}
