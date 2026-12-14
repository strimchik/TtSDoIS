# Задача № 6. Игровые очки и уровни

**Студент** — Гайдаш А.Д.

## Постановка задачи

Реализовать три функции из каркаса [main.py](main.py). Уровни заданы в `LEVELS` и начинаются с 0 (bronze), 100 (silver), 500 (gold) и 1000 (platinum) очков. В BDD проверить набор очков с повышением уровня и случай, когда игрок уже достиг максимального уровня.

- `add_points(current, gained)` складывает текущие и полученные очки.
- `level_for(points)` определяет уровень игрока.
- `points_to_next(points)` возвращает число очков до следующего уровня или `None` на максимальном уровне.

Предполагается, что количество очков неотрицательно.

## Установка и запуск

В PowerShell из папки `Laba4` создайте окружение и установите зависимости (Python 3.10 или новее).

powershell:
python -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt


Юнит-тесты

powershell:
.\.venv\Scripts\python.exe -m pytest test_main.py -v


BDD-сценарии

powershell:
.\.venv\Scripts\python.exe -m pytest test_bdd.py -v


Все тесты

powershell:
.\.venv\Scripts\python.exe -m pytest -v


## Red–Green–Refactor

1. **Red.** Сначала написал тест `assert add_points(50, 20) == 70`. В теле функции оставался каркас `...`. Тест упал с сообщением `assert None == 70` (`1 failed in 0.10s`).
2. **Green.** Добавил `return current + gained`. Тот же тест прошёл (`1 passed in 0.02s`).
3. **Refactor.** Функция уже возвращает сумму одной строкой. Оставил её без изменений и повторил проверку (`1 passed in 0.01s`).

## Результаты тестирования

| Запуск | Результат на Python 3.11.4 |
|---|---|
| Юнит-тесты | `16 passed in 0.10s` |
| BDD-сценарии | `4 passed in 0.06s` |
| Все тесты | `20 passed in 0.05s` |
