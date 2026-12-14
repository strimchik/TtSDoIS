LEVELS = [(0, "bronze"), (100, "silver"), (500, "gold"), (1000, "platinum")]


def add_points(current: int, gained: int) -> int:
    return current + gained


def level_for(points: int) -> str:
    level = LEVELS[0][1]
    for threshold, name in LEVELS:
        if points < threshold:
            break
        level = name
    return level


def points_to_next(points: int) -> int | None:
    """Сколько очков до следующего уровня; None если максимальный."""
    for threshold, _ in LEVELS:
        if threshold > points:
            return threshold - points
    return None
