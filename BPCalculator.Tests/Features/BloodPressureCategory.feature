@bdd
Feature: Blood pressure category
  As a person checking my blood pressure
  I want to enter my systolic and diastolic readings
  So that I can see which category my reading falls into

  Scenario Outline: The category is calculated from the reading
    Given my systolic pressure is <systolic>
    And my diastolic pressure is <diastolic>
    When I calculate my blood pressure category
    Then the category should be "<category>"

    Examples:
      | systolic | diastolic | category                |
      | 85       | 55        | Low Blood Pressure      |
      | 85       | 70        | Ideal Blood Pressure    |
      | 90       | 60        | Ideal Blood Pressure    |
      | 119      | 79        | Ideal Blood Pressure    |
      | 120      | 70        | Pre-High Blood Pressure |
      | 139      | 89        | Pre-High Blood Pressure |
      | 140      | 70        | High Blood Pressure     |
      | 120      | 90        | High Blood Pressure     |

  Scenario Outline: Readings outside the allowed range are rejected
    Given my systolic pressure is <systolic>
    And my diastolic pressure is <diastolic>
    When I validate my reading
    Then the reading should be <result>

    Examples:
      | systolic | diastolic | result   |
      | 70       | 40        | accepted |
      | 190      | 100       | accepted |
      | 69       | 60        | rejected |
      | 191      | 60        | rejected |
      | 120      | 39        | rejected |
      | 120      | 101       | rejected |

  Scenario Outline: Advice is shown for each category
    Given my systolic pressure is <systolic>
    And my diastolic pressure is <diastolic>
    When I calculate my blood pressure category
    Then the advice should mention "<advice>"

    Examples:
      | systolic | diastolic | advice                |
      | 85       | 55        | dizzy or unwell       |
      | 100      | 60        | ideal range           |
      | 125      | 75        | Re-check it regularly |
      | 150      | 95        | consult a doctor      |
