public class Q4120_CountDominantElements
{
    public int CountDominantElements(int[] nums)
    {
        return 0;
    }

    public static TheoryData<int[], int> TestData => new()
    {
        { [1, 10, 2], 1 },
        { [6, 4, 2], 2 },
        { [7], 1 }
    };

    [Theory]
    [MemberData(nameof(TestData))]
    public void Test(int[] input, int expected)
    {
        var actual = CountDominantElements(input);
        Assert.Equal(expected, actual);
    }
}
