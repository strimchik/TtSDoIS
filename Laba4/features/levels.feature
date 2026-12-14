Feature: Game points and levels

  Scenario: Player advances from bronze to silver
    Given the player has 90 points
    When the player gains 10 points
    Then the level changes from bronze to silver

  Scenario: Player stays at silver
    Given the player has 150 points
    When the player gains 50 points
    Then the level stays at silver

  Scenario: Player checks the points needed for gold
    Given the player has 450 points
    When the player checks the points needed for the next level
    Then the player needs 50 more points

  Scenario: Player has reached platinum
    Given the player has 1000 points
    When the player checks the points needed for the next level
    Then the player is at platinum and there is no next level
