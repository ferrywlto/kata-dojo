public class Q4116_AssignUmbrellaOnRainyDays
{
    // TC: O(n)
    // SC: O(1)
    public string[] AssignUmbrella(int[] rain)
    {
        var result = new string[rain.Length];
        var aliceCount = 0;
        var bobCount = 0;
        for (var i = 0; i < rain.Length; i++)
        {
            var aliceNeed = i < rain.Length - 1 && rain[i] == 1 && rain[i + 1] == 1;
            var bobNeed = rain[i] == 1;

            if (aliceNeed && bobNeed)
            {
                if (bobCount < aliceCount)
                {
                    result[i] = "Bob";
                    bobCount++;
                }
                else
                {
                    result[i] = "Alice";
                    aliceCount++;
                }
            }
            else if (aliceNeed)
            {
                result[i] = "Alice";
                aliceCount++;
            }
            else if (bobNeed)
            {
                result[i] = "Bob";
                bobCount++;
            }
            else
            {
                result[i] = "None";
            }
        }

        return result;
    }

    public static TheoryData<int[], string[]> TestData => new()
    {
        {
            [1, 1, 0, 1, 1], ["Alice", "Bob", "None", "Alice", "Bob"]
        },
        {
            [0, 1, 0, 1], ["None", "Bob", "None", "Bob"]
        },
        {
            [1, 1, 1], ["Alice", "Bob", "Bob"]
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
