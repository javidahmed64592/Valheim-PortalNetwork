using System.Collections.Generic;
using System.Linq;

using PortalNetwork.Portals;

using UnityEngine;

using Xunit;

namespace PortalNetwork.Tests;

public class PortalGroupsTests
{
    private static readonly Dictionary<string, (Vector3 Position, Heightmap.Biome Biome)> Portals = new()
    {
        ["Mist east"] = (new Vector3(5000f, 30f, 0f), Heightmap.Biome.Mistlands),
        ["Home"] = (new Vector3(0f, 30f, 0f), Heightmap.Biome.Meadows),
        ["Mist west"] = (new Vector3(-4000f, 30f, 0f), Heightmap.Biome.Mistlands),
        ["Farm"] = (new Vector3(300f, 30f, 0f), Heightmap.Biome.Meadows),
        ["Crypt"] = (new Vector3(600f, 500f, 0f), Heightmap.Biome.Swamp),
        ["Nowhere"] = (new Vector3(9000f, 30f, 0f), Heightmap.Biome.None),
    };

    [Fact]
    public void WithoutGroupingEverythingIsOneSection()
    {
        PortalGroups.Group<string> group = Assert.Single(Build(byBiome: false, byDistance: false));

        Assert.Equal(Portals.Keys, group.Items);
        Assert.Equal(Heightmap.Biome.None, group.Biome);
        Assert.Empty(Build(byBiome: true, byDistance: true, names: []));
        Assert.Empty(Build(byBiome: false, byDistance: false, names: []));
    }

    [Fact]
    public void BiomesComeInTheOrderTheGameUnlocksThem()
    {
        List<PortalGroups.Group<string>> groups = Build(byBiome: true, byDistance: false);

        Assert.Equal(
            [Heightmap.Biome.Meadows, Heightmap.Biome.Swamp, Heightmap.Biome.Mistlands, Heightmap.Biome.None],
            groups.Select(group => group.Biome));
        Assert.Equal(["Mist east", "Mist west"], groups[2].Items);
        Assert.Equal(new Vector3(500f, 30f, 0f), groups[2].Centre);
    }

    [Fact]
    public void PortalsLinkedThroughOthersShareASectionAndTheNearestComesFirst()
    {
        // Home, the farm and the crypt are each 300 m from the next: a chain, however high up the crypt is.
        List<PortalGroups.Group<string>> groups = Build(byBiome: false, byDistance: true);

        Assert.Equal(
            [["Home", "Farm", "Crypt"], ["Mist west"], ["Mist east"], ["Nowhere"]],
            groups.Select(group => group.Items.ToArray()));
    }

    [Fact]
    public void WithBothEachBiomeIsSplitByDistance()
    {
        List<PortalGroups.Group<string>> groups = Build(byBiome: true, byDistance: true);

        Assert.Equal(
            [["Home", "Farm"], ["Crypt"], ["Mist west"], ["Mist east"], ["Nowhere"]],
            groups.Select(group => group.Items.ToArray()));
    }

    [Fact]
    public void PointsExactlyTheLinkDistanceApartAreLinked()
    {
        List<Vector3> points = [Vector3.zero, new(100f, 0f, 0f), new(200.5f, 0f, 0f)];

        Assert.Equal([[0, 1], [2]], PortalGroups.Clusters(points, 100f));
        Assert.Empty(PortalGroups.Clusters([], 100f));
    }

    [Theory]
    [InlineData(0f, 100f, "n")]
    [InlineData(100f, 100f, "ne")]
    [InlineData(100f, 0f, "e")]
    [InlineData(100f, -100f, "se")]
    [InlineData(0f, -100f, "s")]
    [InlineData(-100f, -100f, "sw")]
    [InlineData(-100f, 0f, "w")]
    [InlineData(-100f, 100f, "nw")]
    [InlineData(-10f, 100f, "n")]
    public void DirectionsAreCompassPoints(float x, float z, string direction)
    {
        Vector3 from = new(50f, 10f, -20f);

        Assert.Equal("$portalnetwork_dir_" + direction, PortalGroups.DirectionToken(from, from + new Vector3(x, 0f, z)));
    }

    private static List<PortalGroups.Group<string>> Build(bool byBiome, bool byDistance, IEnumerable<string> names = null)
    {
        return PortalGroups.Build(names ?? Portals.Keys, name => Portals[name].Position,
            position => Portals.Values.First(portal => portal.Position == position).Biome, byBiome, byDistance, Vector3.zero, 300f);
    }
}
