from collections import deque

import pytest

from main import dequeue, enqueue, peek, position_of, size


def test_enqueue_empty_queue():
    queue = deque()
    enqueue(queue, "Иванов", 1)
    assert queue == deque([("Иванов", 1)])


def test_enqueue_keeps_order():
    queue = deque()
    enqueue(queue, "Петров", 3)
    enqueue(queue, "Иванов", 1)
    enqueue(queue, "Сидоров", 2)
    assert queue == deque([("Петров", 3), ("Иванов", 1), ("Сидоров", 2)])


def test_dequeue_returns_first():
    queue = deque([("Иванов", 1), ("Петров", 2)])
    assert dequeue(queue) == ("Иванов", 1)


def test_dequeue_removes_first():
    queue = deque([("Иванов", 1), ("Петров", 2)])
    dequeue(queue)
    assert queue == deque([("Петров", 2)])


def test_dequeue_empty_queue():
    queue = deque()
    with pytest.raises(IndexError):
        dequeue(queue)


def test_peek_returns_first():
    queue = deque([("Иванов", 1), ("Петров", 2)])
    assert peek(queue) == ("Иванов", 1)


def test_peek_keeps_queue():
    queue = deque([("Иванов", 1), ("Петров", 2)])
    peek(queue)
    assert queue == deque([("Иванов", 1), ("Петров", 2)])


def test_peek_empty_queue():
    queue = deque()
    with pytest.raises(IndexError):
        peek(queue)


def test_size_empty_queue():
    queue = deque()
    assert size(queue) == 0


def test_size_three_patients():
    queue = deque([("Иванов", 1), ("Петров", 2), ("Сидоров", 3)])
    assert size(queue) == 3


def test_position_of_first():
    queue = deque([("Иванов", 1), ("Петров", 2)])
    assert position_of(queue, "Иванов") == 1


def test_position_of_second():
    queue = deque([("Иванов", 1), ("Петров", 2)])
    assert position_of(queue, "Петров") == 2


def test_position_of_missing_patient():
    queue = deque([("Иванов", 1), ("Петров", 2)])
    assert position_of(queue, "Сидоров") is None


def test_position_of_empty_queue():
    queue = deque()
    assert position_of(queue, "Иванов") is None
