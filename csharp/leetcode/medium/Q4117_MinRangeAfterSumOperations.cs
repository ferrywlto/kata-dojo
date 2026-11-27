public class Q4117_MinRangeAfterSumOperations
{
    // The trick is: whoever have the lowest max, thats the answer
    public int MinRange(int a, int b, int c)
    {
        var arr = new int[] { a, b, c };
        Array.Sort(arr);

        var range = arr[2] - arr[0];

        while (true)
        {
            arr[2] = arr[0] + arr[1];
            var diff = arr[2] - arr[0];
            if (diff < range) range = diff;
            else return range;
        }
    }

    public static TheoryData<int, int, int, int> TestData => new()
    {
        { 9, 2, 5, 5 },
        // replace a: 2+5, 2, 5, max 7, range: 5
        // replace b: 9, 9+5, 5, max 14, range: 9
        // replace c: 9, 2, 9+2, max 11, range 9
        { 5, 7, 6, 2 },
        // replace a: 13, 7, 6: max 13, range 7
        // replace b: 5, 11, 6: max 11, range 6
        // replace c: 5, 7, 12: max 12, range 7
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
