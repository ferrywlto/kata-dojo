public class Q4117_MinRangeAfterSumOperations
{
    public int MinRange(int a, int b, int c)
    {
        return 0;
    }

    public static TheoryData<int, int, int, int> TestData => new()
    {
        { 9, 2, 5, 5 },
        { 5, 7, 6, 2 },
        { 3, 3, 3, 0 },
    };

    [Theory]
    [MemberData(nameof(TestData))]
    public void Test(int a, int b, int c, int expected)
    {
        var actual = MinRange(a, b, c);
        Assert.Equal(expected, actual);
    }
}
