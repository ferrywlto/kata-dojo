public class Q4125_FindTheMirrorException
{
    public int FindMirrorException(int[] nums) {
        return 0;
    }

    public static TheoryData<int[], int> TestData => new ()
    {
        {[19,18,18,18,91], 18},
        {[7], -1},
    }

    [Theory]
    [MemberData(nameof(TestData))]
    public void Test(int[] input, int expected)
    {
        var actual = FindMirrorException(input);
        Assert.Equal(expected, actual);
    }
}
