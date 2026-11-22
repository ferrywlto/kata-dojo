public class Q4116_AssignUmbrellaOnRainyDays
{
    public string[] AssignUmbrella(int[] rain)
    {
        return [];
    }

    public static TheoryData<int[], string[]> TestData => new()
    {
        {
            [1, 1, 0, 1, 1], ["Alice", "Bob", "None", "Alice", "Bob"]
        },
        {
            [0, 1, 0, 1], ["None", "Bob", "None", "Bob"]
        }
    };

    [Theory]
    [MemberData(nameof(TestData))]
    public void Test(int[] input, string[] expected)
    {
        var actual = AssignUmbrella(input);
        Assert.Equal(expected, actual);
    }
}
