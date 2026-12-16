# Portal Network: Design

## Aim

Any portal leads to any other, through the map. No pairs, no matching names, and no list to remember. It should also be quick: the trips you make most are one key away.

## How It Works

1. Walking into a portal asks the server for the portals this player may see (`Network/`).
2. The large map opens with a pin for each, and the list beside it (`Map/PortalMapPicker.cs`, `UI/PortalPickerPanel.cs`). Both show the same portal as chosen when the mouse is over either.
3. Choosing one asks the server again, which checks that it's still there and visible, and then allows the trip.

**The server decides everything.** It works out who is asking from its own records, not from what the client says, and checks every trip, rename and change itself. A client only hides what it can't use.

A change to a portal is made by the portal's owner (ZDO owner), so the server hands it on with an RPC.

Portals all look connected, because any of them is. The game would only light up those with a partner of the same name.

## Saved Data

| Where | What |
|---|---|
| The portal, `PortalNetwork_Visibility` | Public or private. Without a value it's public. |
| The portal, `PortalNetwork_NameLocked` | Only the builder and admins may rename it |
| The portal, `PortalNetwork_Home` | When it was made the home portal, or minus that time when it stopped being home |
| The character | Favourites and the last trip, per world, by the portals' positions |

- **The latest home time wins.** So a new home never has to change the old portal, which may be far away with no owner. If the home is destroyed, the one before it is home again.
- **Favourites use positions**, because the game gives portals new IDs every time a world loads, and portals never move.
- **The game only saves portals when one is built, destroyed or connected.** `PortalSavePatch` marks them as changed before every save. Without it, names and settings were lost.

Everyone needs the mod, with the same minor version. When what is sent changes, raise the number in `PortalNetworkRpc` and the mod's minor version.

## Decisions

- **Portals are public by default.**
- **A private portal is only hidden.** Whoever walks into it can still use it.
- **Anyone who can see a portal can rename it**, as anyone can at the portal itself. The builder can lock the name.
- **One home portal per world**, chosen by admins and the host.
- **Setting the home is `Alt+H`.** With `Shift+H`, admins who ran to a portal and pressed `H` to go home changed the home instead.
- **The portal keys belong to the portal while you look at it.** `B` then goes back, and doesn't also open BetterHammer's menu.
- **A ping goes where you look**, or to where you stand if you look at the sky.
- **With a gamepad, the map works and the list doesn't.** The portal under the crosshair is chosen with the confirm button.
- **Other players' icons take the same time to arrive after a teleport**, however far it was. The game slides them over the map at a fixed speed.
