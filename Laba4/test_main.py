from main import add_points, level_for, points_to_next


def test_add_positive_points():
    assert add_points(50, 20) == 70


def test_add_zero_points():
    assert add_points(100, 0) == 100


def test_level_at_zero():
    assert level_for(0) == "bronze"


def test_level_before_silver():
    assert level_for(99) == "bronze"


def test_level_at_silver():
    assert level_for(100) == "silver"


def test_level_before_gold():
    assert level_for(499) == "silver"


def test_level_at_gold():
    assert level_for(500) == "gold"


def test_level_before_platinum():
    assert level_for(999) == "gold"


def test_level_at_platinum():
    assert level_for(1000) == "platinum"


def test_level_above_last_threshold():
    assert level_for(1500) == "platinum"


def test_points_to_silver():
    assert points_to_next(70) == 30


def test_points_to_gold():
    assert points_to_next(250) == 250


def test_points_to_platinum():
    assert points_to_next(750) == 250


def test_one_point_to_silver():
    assert points_to_next(99) == 1


def test_points_at_silver_threshold():
    assert points_to_next(100) == 400


def test_no_next_level():
    assert points_to_next(1000) is None
