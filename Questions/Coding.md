# In Class Assessment 1 - Classes, Unit Testing, and Composition

## Multiple Choice (Weight 4%) /  Coding Problem (Weight 11%)

## Overview

Your task is to generate a developer defined data type to represent the primary objects for managing a baseball league team and it's game list. The evaluation rubric is indicated at the bottom of these specifications.

A [.NET Solution file](src/AssessmentSolution.sln) with a class library project and an xUnit test project has already been provided to you and can be found in the **`src`** folder. Use this solution when providing your answers for this assessment. Do **not** create your own solutions or projects for this assessment. Your work **must** be submitted within **this** repository and pushed to github.com.

In this assessment, you are required to demonstrate your ability to:

- Code C# classes complete with properties, fields, constructors, and/or methods
- Ensure proper functionality of your classes/objects by use of exceptions for invalid inputs
- Prove the validity of your solution through unit tests

### Use Frequent Commits

Commit your work at the end of each and every **Activity**. ***Mark(s) may be deducted based on the commit activity in your repository.*** Ensure you sync your local clone to GitHub before the end of class. The classroom assessment ends at the end of class period. **It is your responsibility to ensure your work is properly submitted. Failure to submit your work may result in deductions up to and including a final mark of 0 (zero) for this assessment.**

### General Validation Rules

All validation is to be performed by throwing exceptions. Here are some general requirements.

- Use the following exception types for validation.
  - Missing value for parameter: `ArgumentNullException`
  - Invalid values not in the proper domain (example non postive numeric or format): `ArgumentException`
- All string information must contain text. Null, empty, and plain white-space text is not allowed. Sanitize your strings by trimming the leading and trailing whitespace if a string exists.

### Unit Testing

Create your unit tests within the appropriate file supplied for you in the **xUnit Testing** project. Use FluentAssertions for your unit tests. Create meaningful names for your unit test methods. Do not create an exhaustive test suite; ***only the requested unit tests need to be coded.***

----

![Class Diagram](./gameclassdiagram.png)

### `Activity 1` 

### Game class: `Game.cs`

A file has been created called `Game.cs` in the supplied class library project to hold a class definition: `Game`. Code the class definition creating the class called `Game` that has following specifications (see supplied class diagram): 

- a property: `string` called `HomeTeam`, private set, auto-implemented 
- a property: `string` called `VisitingTeam`, private set, auto-implemented
- a property: `DateTime`  called `GameDate`, auto-implemented
- a property: `int` called `HomeScore`, auto-implemented
- a property: `int` called `VisitingScore`, auto-implemented
- a greedy constructor, default home score and visiting score to 0. **Do this following validation in the greedy constructor**.
  - Validate that the HomeTeam, VisitingTeam have data. Do this validation in the greedy constructor.
  - Validate that the HomeScore, VisitingScore have non-negative data values (zero or greater).
- a `ToString()` method to return the Game's data, as a comma delimited string (no excess spaces), date format `MM-dd-yyyy`

The data properties will be initialized and validated via the greedy constructor. **NO validation** is place in the properties for this activity. 

### Unit Testing: `Game_Should`

Create the following unit tests within the file in the supplied **xUnit Testing** project. Use FluentAssertions for your unit tests. ***Only the requested unit tests need to be coded.*** 

Prove the validity of your `Game` class by writing tests for the following:

- Test that the `HomeTeam`, `VisitingTeam`, `GameDate`, `HomeScore` and `VisitingScore` data has been successfully stored to the properties via the greedy constructor.
- Test that a negative `HomeScore` value throws the appropriate exception when creating a new instance. 

------

**Remember:** When you are finished **each** activity that you commit the work.

------

### `Activity 2`: Alter Activity 1 code 

### Activity Setup

**Comment out the auto-implmented versions of properties.  Comment out the constructor validation.**

### Game class

Move the constructor validate of to their appropriate properties (you will need to recode the properties as fully-implemented properties). 

Include validation within the GameDate property to ensure the date is NOT in the future (you will need to recode the property as fully-implemented properties). 

Code the private data members shown in the class diagram.

### Unit Testing

Create the following tests within the file in the supplied **xUnit Testing** project. Use FluentAssertions for your unit tests. ***Only the requested unit tests need to be coded.*** 

### `Game_Should`

- valid data test(s) for changing `HomeScore` via the property (using `[Theory]` values 0 and positive number)
- invalid data test for changing `GameDate` directly via the property using a future date value (using `[Fact]`). Include a .WithMessage() that checks for the invalid value is within the exception message.

------

**Remember:** When you are finished **each** activity that you commit the work.

------

|  Weight   |      Deliverable       |
| :------:  | :--------------------: |
|    3     |   Activity 1 Game class   |
|    3     | Activity 1  Unit Tests |
|    3     |    Activity 2 Game class  |
|    3     |  Activity 2 Unit Tests |
|   ----   |       ----------      |
|    12    |         Total         |

When you are finished make sure to `push` your code to `your github remote assessment repository`.
