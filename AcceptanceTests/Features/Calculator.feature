Feature: Calculator

Simple blood presure indicator

@mytag
Scenario: Indicate blood preasure
	Given the systolic value is 75
	And the diastolic value is 42
	Then the result should be low