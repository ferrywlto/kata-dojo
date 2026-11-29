public class Q4125_FindTheMirrorException(ITestOutputHelper output)
{
    // TC: O(n)
    // SC: O(1)
    public int FindMirrorException(int[] nums)
    {
        var seen = Enumerable.Repeat(false, 101).ToArray();
        Span<int> reversed = stackalloc int[101];

        for (var i = 0; i < nums.Length; i++)
        {
            seen[nums[i]] = true;
            reversed[ReverseDigit(nums[i])] = nums[i];
        }

        for (var i = 1; i < reversed.Length; i++)
        {
            if (reversed[i] != 0 && !seen[i]) return reversed[i];
        }

        return -1;
    }

    public int ReverseDigit(int input)
    {
        var result = 0;
        while (input > 0)
        {
            var digit = input % 10;
            result *= 10;
            result += digit;
            input /= 10;
        }

        return result;
    }

    public static TheoryData<int[], int> TestData => new()
    {
        { [19, 18, 18, 18, 91], 18 },
        { [7], -1 },
    };

    [Theory]
    [MemberData(nameof(TestData))]
    public void Test(int[] input, int expected)
    {
        var actual = FindMirrorException(input);
        Assert.Equal(expected, actual);
    }
}
