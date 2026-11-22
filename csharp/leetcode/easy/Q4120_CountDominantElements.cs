public class Q4120_CountDominantElements
{
    // TC: O(n)
    // SC: O(1)
    public int CountDominantElements(int[] nums)
    {
        if (nums.Length == 1) return 1;
        var result = 0;
        double avg;
        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0) avg = nums[i + 1];
            else if (i == nums.Length - 1) avg = nums[i - 1];
            else avg = ((double)nums[i - 1] + nums[i + 1]) / 2;
            if (nums[i] >= avg) result++;
        }

        return result;
    }

    public static TheoryData<int[], int> TestData => new()
    {
        { [1, 10, 2], 1 },
        { [6, 4, 2], 2 },
        { [7], 1 },
        { [96, 75, 55], 1 }
    };

    [Theory]
    [MemberData(nameof(TestData))]
    public void Test(int[] input, int expected)
    {
        var actual = CountDominantElements(input);
        Assert.Equal(expected, actual);
    }
}
