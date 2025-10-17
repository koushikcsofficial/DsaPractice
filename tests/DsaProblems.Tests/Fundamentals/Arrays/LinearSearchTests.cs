using System;
using DsaProblems.Fundamentals.Arrays;

namespace DsaProblems.Tests.Fundamentals.Arrays;

public class LinearSearchTests
{
  [Fact]
  public void LinearSearchSolution_TargetFoundAtFirstIndex_ReturnsZero()
  {
    // Arrange
    var nums = new List<int> { 5, 2, 8, 1, 9 };
    int target = 5;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(0, result);
  }

  [Fact]
  public void LinearSearchSolution_TargetFoundAtLastIndex_ReturnsLastIndex()
  {
    // Arrange
    var nums = new List<int> { 1, 3, 7, 4, 6 };
    int target = 6;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(4, result);
  }

  [Fact]
  public void LinearSearchSolution_TargetFoundInMiddle_ReturnsCorrectIndex()
  {
    // Arrange
    var nums = new List<int> { 10, 20, 30, 40, 50 };
    int target = 30;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(2, result);
  }

  [Fact]
  public void LinearSearchSolution_TargetNotFound_ReturnsMinusOne()
  {
    // Arrange
    var nums = new List<int> { 1, 2, 3, 4, 5 };
    int target = 6;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(-1, result);
  }

  [Fact]
  public void LinearSearchSolution_EmptyList_ReturnsMinusOne()
  {
    // Arrange
    var nums = new List<int>();
    int target = 5;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(-1, result);
  }

  [Fact]
  public void LinearSearchSolution_SingleElementFound_ReturnsZero()
  {
    // Arrange
    var nums = new List<int> { 42 };
    int target = 42;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(0, result);
  }

  [Fact]
  public void LinearSearchSolution_SingleElementNotFound_ReturnsMinusOne()
  {
    // Arrange
    var nums = new List<int> { 42 };
    int target = 24;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(-1, result);
  }

  [Fact]
  public void LinearSearchSolution_DuplicateElements_ReturnsSmallestIndex()
  {
    // Arrange
    var nums = new List<int> { 1, 3, 5, 3, 7, 3, 9 };
    int target = 3;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(1, result); // Should return the first occurrence
  }

  [Fact]
  public void LinearSearchSolution_NegativeNumbers_WorksCorrectly()
  {
    // Arrange
    var nums = new List<int> { -5, -2, 0, 3, -1 };
    int target = -2;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(1, result);
  }

  [Fact]
  public void LinearSearchSolution_LargeNumbers_WorksCorrectly()
  {
    // Arrange
    var nums = new List<int> { 1000000, 2000000, 3000000 };
    int target = 2000000;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(1, result);
  }

  [Fact]
  public void LinearSearchSolution_ZeroTarget_WorksCorrectly()
  {
    // Arrange
    var nums = new List<int> { -1, 0, 1, 2 };
    int target = 0;

    // Act
    int result = LinearSearch.LinearSearchSolution(nums, target);

    // Assert
    Assert.Equal(1, result);
  }
}
