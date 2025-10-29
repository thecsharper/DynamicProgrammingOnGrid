var tests = new[]
       {
            ([
                [0,0,1],
                [0,0,1],
                [1,0,0]
            ], 2),

            ([
                [0,0,0],
                [0,1,0],
                [0,0,0]
            ], 2),

            (new[] {
                [0,1],
                new[] {0,0}
            }, 1)
        };

foreach (var (g, exp) in tests)
{
    var ans = GridPaths.UniquePathsWithObstacles(g);
    Console.WriteLine($"{ans}  {(ans == exp ? "OK" : "FAIL")} (expected {exp})");
}

public class GridPaths
{
    public static int UniquePathsWithObstacles(int[][] grid)
    {
        var n = grid.Length;
        if (n == 0) return 0;
        var m = grid[0].Length;

        // edge case: start or end blocked
        if (grid[0][0] == 1 || grid[n - 1][m - 1] == 1) return 0;

        // dp[j] = ways to reach column j in current row
        var dp = new int[m];
        dp[0] = 1;                       // start

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (grid[i][j] == 1)
                    dp[j] = 0;           // blocked
                else if (j > 0)
                    dp[j] += dp[j - 1];    // add ways from left
                // else: already contains ways from above (previous row)
            }
        }

        return dp[m - 1];
    }
}