using PortalNetwork.Core;
using PortalNetwork.Portals;

using UnityEngine;

using Xunit;

namespace PortalNetwork.Tests;

public class PortalAccessTests
{
    private static readonly Requester Builder = new(1L, isAdmin: false);
    private static readonly Requester Visitor = new(2L, isAdmin: false);
    private static readonly Requester Unknown = new(0L, isAdmin: false);
    private static readonly Requester Admin = new(3L, isAdmin: true);

    [Fact]
    public void APrivatePortalIsOnlyForItsBuilderAndAdmins()
    {
        PortalInfo portal = new() { OwnerId = 1L, Visibility = PortalVisibility.Private };

        Assert.True(PortalRegistry.IsVisibleTo(portal, Builder));
        Assert.True(PortalRegistry.IsVisibleTo(portal, Admin));
        Assert.False(PortalRegistry.IsVisibleTo(portal, Visitor));
        Assert.False(PortalRegistry.IsVisibleTo(portal, Unknown));

        portal.Visibility = PortalVisibility.Public;
        Assert.True(PortalRegistry.IsVisibleTo(portal, Visitor));
    }

    [Fact]
    public void APrivatePortalWithNoBuilderStaysHiddenFromAPlayerWithNoId()
    {
        Assert.False(PortalRegistry.IsVisibleTo(new PortalInfo { Visibility = PortalVisibility.Private }, Unknown));
    }

    [Fact]
    public void OnlyTheBuilderAndAdminsChangeAPortal()
    {
        PortalInfo portal = new() { OwnerId = 1L };

        Assert.True(PortalRegistry.CanChange(portal, Builder));
        Assert.True(PortalRegistry.CanChange(portal, Admin));
        Assert.False(PortalRegistry.CanChange(portal, Visitor));
        Assert.True(PortalRegistry.CanChange(new PortalInfo(), Visitor));
    }

    [Fact]
    public void AnyoneRenamesAPortalUntilItsNameIsLocked()
    {
        PortalInfo portal = new() { OwnerId = 1L };
        Assert.True(PortalRegistry.CanRename(portal, Visitor));

        portal.NameLocked = true;
        Assert.False(PortalRegistry.CanRename(portal, Visitor));
        Assert.True(PortalRegistry.CanRename(portal, Builder));
        Assert.True(PortalRegistry.CanRename(portal, Admin));
    }

    [Fact]
    public void OnlyAdminsChooseTheHomePortal()
    {
        Assert.True(PortalRegistry.CanSetHome(Admin));
        Assert.False(PortalRegistry.CanSetHome(Builder));
    }

    [Fact]
    public void APortalIsRememberedByItsRoundedPosition()
    {
        Assert.Equal("13,-2,1001", PortalFavourites.Key(new Vector3(12.6f, -2.4f, 1000.9f)));
    }
}
