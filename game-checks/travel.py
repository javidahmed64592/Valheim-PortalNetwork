"""Travelling to any portal from the list, going back, and the home portal.

    devharness --profile Dev check game-checks/travel.py --use bin/Release/PortalNetwork.dll
"""

import math
import time

from valheim_devharness.game import plain

MODS = ["PortalNetwork"]

# Flat, open ground in the test world.
SITE = (-283, 283)
PORTAL = "portal_wood"
LEFTOVERS = (PORTAL,)
AWAY = 30


def before_each(game):
    """Start at noon on open ground, unnoticed, with two portals that have different names."""
    game.console("tod 0.5")
    game.console("env Clear")
    game.cheat("god", True)
    game.cheat("ghost", True)
    if not game.state()["takesInput"]:
        game.press("Escape")
    game.wait_until(lambda: game.state()["takesInput"], "the windows to close")
    if math.dist(game.state()["position"][::2], SITE) > 50:
        game.console(f"goto {SITE[0]} {SITE[1]}")
        game.wait_until(lambda: arrived(game), "the character to arrive", timeout=60)
        # The ground takes a moment to load around it.
        time.sleep(5)
    for prefab in LEFTOVERS:
        for left in game.find(prefab, radius=60):
            game.remove(left)
    game.move([SITE[0], 600, SITE[1]])
    x, _, z = game.state()["position"]
    for name, east in (("Near", 4), ("Far", AWAY)):
        game.move([x + east, 600, z])
        ground = game.state()["position"][1]
        portal = game.spawn(PORTAL, position=[x + east, ground, z])
        game.save_on(portal, "tag", "string", name)
    game.move([x, 600, z])
    time.sleep(1)


def arrived(game):
    """Whether the character is standing still at the site, after the teleport."""
    before = game.state()["position"]
    time.sleep(0.5)
    after = game.state()["position"]
    return math.dist(after[::2], SITE) < 5 and math.dist(before, after) < 0.01 and after[1] > 31


def portal(game, name):
    """The portal with a name."""
    return next(found for found in game.find(PORTAL, radius=80) if f'"{name}"' in plain(found["hover"]))


def destination(game):
    """The button of the other portal in the list, or None. The one where the character is can't be clicked.

    The mod's texts can't be read here, so it's found by its place: in each row the name comes after the star.
    """
    rows = {}
    for control in game.windows()["controls"]:
        if "PortalNetwork_PortalList/" in control["path"] and "/Row/" in control["path"]:
            rows.setdefault(round(control["at"][1] / 10), []).append(control)
    names = [sorted(row, key=lambda control: control["at"][0])[1] for row in rows.values() if len(row) > 1]
    return next((name for name in names if name["usable"] and name["onTop"]), None)


def enter(game, name):
    """Step into a portal, and wait for the list."""
    x, y, z = portal(game, name)["position"]
    game.move([x, y + 0.5, z - 2.5])
    time.sleep(0.5)
    game.move([x, y + 0.5, z])
    game.wait_until(lambda: destination(game), "the list of portals to open")
    time.sleep(0.5)


def arrives_at(game, name):
    """Wait until the character is at a portal, and can move again."""
    there = portal_position(name)

    def is_there():
        state = game.state()
        return math.dist(state["position"][::2], there) < 4 and state["takesInput"]

    game.wait_until(is_there, f"the character to arrive at {name}", timeout=40)


def portal_position(name):
    """Where a portal of these checks stands."""
    return (SITE[0] + (4 if name == "Near" else AWAY), SITE[1])


def check_travel_and_go_back(game):
    """Clicking a portal in the list goes there, though the portals have different names, and so does the way back."""
    for entered, wanted in (("Near", "Far"), ("Far", "Near")):
        enter(game, entered)
        game.controls.click(at=tuple(destination(game)["at"]))
        arrives_at(game, wanted)
        # The game refuses another teleport for two seconds.
        time.sleep(2.5)


def check_home_portal(game):
    """Alt+H while looking at a portal makes it the home portal."""
    near = portal(game, "Near")
    x, y, z = near["position"]
    game.move([x, y + 0.5, z - 2.5])
    # Its middle is open, so aim at the bottom of the ring.
    game.look_at([x, y + 0.2, z])
    game.wait_until(lambda: (game.state()["hover"] or {}).get("id") == near["id"], "the crosshair to be on the portal")
    since = game.now()
    game.press("Alt+H")
    game.wait_for_message("This is now the home portal", since)
