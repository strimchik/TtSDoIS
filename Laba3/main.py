# main.py
from collections import deque


def enqueue(queue: deque[tuple[str, int]], name: str, ticket: int) -> None:
    queue.append((name, ticket))


def dequeue(queue: deque[tuple[str, int]]) -> tuple[str, int]:
    if not queue:
        raise IndexError("empty queue")
    return queue.popleft()


def peek(queue: deque[tuple[str, int]]) -> tuple[str, int]:
    if not queue:
        raise IndexError("empty queue")
    return queue[0]


def size(queue: deque[tuple[str, int]]) -> int:
    return len(queue)


def position_of(queue: deque[tuple[str, int]], name: str) -> int | None:
    for i, (n, _) in enumerate(queue):
        if n == name:
            return i + 1
    return None
