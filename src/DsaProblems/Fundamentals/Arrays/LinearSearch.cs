using System;

namespace DsaProblems.Fundamentals.Arrays;

public class LinearSearch
{
  /*
  Given an array of integers nums and an integer target, find the smallest index (0 based indexing) where the target appears in the array. If the target is not found in the array, return -1.
  */

  public static int LinearSearchSolution(List<int> nums, int target)
  {
    for (int i = 0; i < nums.Count; i++)
    {
      if (nums[i] == target) return i;
    }
    return -1;
  }
}
