from pytest_bdd import given, parsers, scenarios, then, when

from main import add_points, level_for, points_to_next

scenarios("features/levels.feature")


@given(parsers.parse("the player has {points:d} points"), target_fixture="start")
def starting_points(points):
    return points


@when(parsers.parse("the player gains {gained:d} points"), target_fixture="total")
def gain_points(start, gained):
    return add_points(start, gained)


@then("the level changes from bronze to silver")
def check_level_change(start, total):
    assert level_for(start) == "bronze"
    assert level_for(total) == "silver"


@then("the level stays at silver")
def check_same_level(start, total):
    assert level_for(start) == "silver"
    assert level_for(total) == "silver"


@when(
    "the player checks the points needed for the next level", target_fixture="remaining"
)
def check_next_level(start):
    return points_to_next(start)


@then(parsers.parse("the player needs {expected:d} more points"))
def check_remaining_points(remaining, expected):
    assert remaining == expected


@then("the player is at platinum and there is no next level")
def check_max_level(start, remaining):
    assert level_for(start) == "platinum"
    assert remaining is None
