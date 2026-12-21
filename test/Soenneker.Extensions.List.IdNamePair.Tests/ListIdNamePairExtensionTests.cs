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
}
