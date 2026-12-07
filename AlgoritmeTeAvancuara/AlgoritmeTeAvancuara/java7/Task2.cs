using System.Diagnostics;
using System.Numerics;

/*
  Advanced Algorithms — Week 6
  Task 2 - Write   CoinRow, ChangeMaking, CountWays, CoinCollecting
  Kerkesat:
    - Bottom-up: secili funksion mbush nje tabele me cikle. Pa rekursion.
    - Hyrjet e medha perfundojne nen 2 sekonda:
      1,000,000 monedha, shuma 99,999, tabele 400 x 400.
    - Nuk ndryshohen vargjet (array) qe jepen.
*/

namespace AlgoritmeTeAvancuara.java7
{
    public static class Task2
    {
        // ---- Slide 6: coinRow(c) ----
        // Rezultati: { value, picked } — picked ka indekset 0-based, ne rend rrites.
        public record CoinRowResult(long Value, List<int> Picked)
        {
            public override string ToString() =>
                $"{{ value: {Value}, picked: [{string.Join(", ", Picked)}] }}";
        }

        public static CoinRowResult CoinRow(int[] c)
        {
            int n = c.Length;

            // 1. F me gjatesi n + 1. F[0] = 0 dhe, nese ka monedhe, F[1] = c[0].
            long[] F = new long[n + 1];
            F[0] = 0;
            if (n >= 1) F[1] = c[0];

            // 2. Per i nga 2 deri n: F[i] = max(c[i-1] + F[i-2], F[i-1]).
            for (int i = 2; i <= n; i++)
                F[i] = Math.Max(c[i - 1] + F[i - 2], F[i - 1]);

            // 3. Kthehu mbrapa nga i = n. Nese monedha i u mor (F[i] != F[i-1]),
            //    ruaj indeksin i - 1 dhe shko te i - 2; perndryshe shko te i - 1.
            var picked = new List<int>();
            int k = n;
            while (k >= 1)
            {
                if (F[k] != F[k - 1]) { picked.Add(k - 1); k -= 2; }
                else k -= 1;
            }
            picked.Reverse(); // rend rrites

            // 4. Kthe { value, picked }.
            return new CoinRowResult(F[n], picked);
        }

        // ---- Slide 7: changeMaking(D, n) ----
        // Paguaj shumen n me sa me pak monedha. D jep vlerat; secila perdoret sa here te duash.
        // Kthen listen e monedhave; [] per n = 0; null nese n nuk mund te paguhet.
        public static List<int>? ChangeMaking(int[] D, int n)
        {
            const int INF = int.MaxValue; // Infinity

            // 1. F me gjatesi n + 1, te gjitha Infinity; F[0] = 0.
            int[] F = new int[n + 1];
            int[] last = new int[n + 1];
            for (int x = 1; x <= n; x++) F[x] = INF;
            F[0] = 0;

            // 2. Per x nga 1 deri n, per cdo d ne D me d <= x:
            //    nese F[x-d] + 1 < F[x], ruaje dhe mbaj mend last[x] = d.
            for (int x = 1; x <= n; x++)
                foreach (int d in D)
                    if (d <= x && F[x - d] != INF && F[x - d] + 1 < F[x])
                    {
                        F[x] = F[x - d] + 1;
                        last[x] = d;
                    }

            // 3. Nese F[n] eshte Infinity, kthe null.
            if (F[n] == INF) return null;

            // 4. Perndryshe ndiq last nga n poshte deri ne 0 dhe mblidh monedhat.
            var coins = new List<int>();
            for (int x = n; x > 0; x -= last[x])
                coins.Add(last[x]);
            return coins;
        }

        static string Show(List<int>? list) =>
            list == null ? "null" : "[" + string.Join(", ", list) + "]";

        // ---- Slide 8: countWays(D, n) ----
        // Numero menyrat e ndryshme per te paguar n me monedhat ne D.
        // Rendi nuk ka rendesi: 1 + 1 + 4 dhe 4 + 1 + 1 jane e njejta menyre.
        // BigInteger: per shuma te medha (p.sh. 99,999) numri kalon kufirin e long.
        public static BigInteger CountWays(int[] D, int n)
        {
            // 1. W me gjatesi n + 1, te gjitha 0; W[0] = 1.
            var W = new BigInteger[n + 1];
            W[0] = BigInteger.One;

            // 2. Cikli i jashtem: cdo monedhe d ne D.
            foreach (int d in D)
                // 3. Cikli i brendshem: x nga d deri n: W[x] += W[x - d].
                for (int x = d; x <= n; x++)
                    W[x] += W[x - d];

            // 4. Kthe W[n].
            return W[n];
        }

        // ---- Slide 9: coinCollecting(board) ----
        // Roboti nis lart-majtas dhe leviz vetem Djathtas (R) ose Poshte (D) deri poshte-djathtas.
        // Merr cdo monedhe 'o' qe kalon dhe nuk mund te hyje ne '#'.
        // Kthen { max, path }; path ka rows + columns - 2 shkronja. null nese s'ka rruge.
        public record CoinCollectingResult(int Max, string Path)
        {
            public override string ToString() => $"{{ max: {Max}, path: '{Path}' }}";
        }

        public static CoinCollectingResult? CoinCollecting(string[] board)
        {
            const int NEG = int.MinValue; // -Infinity
            int rows = board.Length;
            if (rows == 0) return null;
            int cols = board[0].Length;

            // 1. F me nje qelize per cdo katror, te gjitha -Infinity.
            int[,] F = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    F[i, j] = NEG;

            // 2. Rresht pas rreshti, majtas-djathtas, duke kaluar '#':
            //    F[i][j] = max(F[i-1][j], F[i][j-1]) + coin; katrori i fillimit eshte vetem coin.
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                {
                    char cell = board[i][j];
                    if (cell == '#') continue;
                    int coin = cell == 'o' ? 1 : 0;
                    if (i == 0 && j == 0) { F[i, j] = coin; continue; }
                    int up = i > 0 ? F[i - 1, j] : NEG;
                    int left = j > 0 ? F[i, j - 1] : NEG;
                    int best = Math.Max(up, left);
                    if (best != NEG) F[i, j] = best + coin;
                }

            // 3. Nese poshte-djathtas eshte -Infinity, kthe null.
            if (F[rows - 1, cols - 1] == NEG) return null;

            // 4. Kthehu mbrapa nga poshte-djathtas te fillimi, duke vene 'D' ose 'R' perpara path.
            var path = new char[rows + cols - 2];
            int p = path.Length;
            int r = rows - 1, c = cols - 1;
            while (r > 0 || c > 0)
            {
                int up = r > 0 ? F[r - 1, c] : NEG;
                int left = c > 0 ? F[r, c - 1] : NEG;
                if (up >= left) { path[--p] = 'D'; r--; }
                else { path[--p] = 'R'; c--; }
            }

            return new CoinCollectingResult(F[rows - 1, cols - 1], new string(path));
        }

        // ---- Testet ----
        public static void Run()
        {
            Console.WriteLine("\n--- java7: Task 2 (bottom-up) ---");

            int[] C = { 5, 1, 2, 10, 6, 2 };
            Console.WriteLine($"coinRow(C)    // {CoinRow(C)}");                 // { value: 17, picked: [0, 3, 5] }
            Console.WriteLine($"coinRow([])   // {CoinRow(new int[0])}");        // { value: 0, picked: [] }
            Console.WriteLine($"coinRow([7])  // {CoinRow(new[] { 7 })}");      // { value: 7, picked: [0] }
            Console.WriteLine();

            int[] D = { 1, 3, 4 };
            Console.WriteLine($"changeMaking([1, 3, 4], 6)                // {Show(ChangeMaking(D, 6))}");                          // [3, 3]
            Console.WriteLine($"changeMaking([1, 3, 6, 12, 24, 30], 48)  // {Show(ChangeMaking(new[] { 1, 3, 6, 12, 24, 30 }, 48))}"); // [24, 24]
            Console.WriteLine($"changeMaking([5, 10], 3)                  // {Show(ChangeMaking(new[] { 5, 10 }, 3))}");             // null
            Console.WriteLine($"changeMaking([1, 3, 4], 0)                // {Show(ChangeMaking(D, 0))}");                          // []
            Console.WriteLine();

            int[] E = { 1, 2, 5, 10, 20, 50, 100, 200 };
            Console.WriteLine($"countWays([1, 3, 4], 6)   // {CountWays(D, 6)}");                 // 4
            Console.WriteLine($"countWays(E, 200)         // {CountWays(E, 200)}");               // 73682
            Console.WriteLine($"countWays([5, 10], 3)     // {CountWays(new[] { 5, 10 }, 3)}");  // 0
            Console.WriteLine($"countWays([1, 3, 4], 0)   // {CountWays(D, 0)}");                 // 1
            Console.WriteLine();

            string[] B =
            {
                "....o.",
                ".o.o..",
                "...o.o",
                "..o..o",
                "o...o.",
            };
            string[] B2 =
            {
                "....o.",
                ".o#o..",
                "..#o.o",
                "..o#.o",
                "o...o.",
            };
            Console.WriteLine($"coinCollecting(B).max         // {CoinCollecting(B)!.Max}");    // 5
            Console.WriteLine($"coinCollecting(B2).max        // {CoinCollecting(B2)!.Max}");   // 4
            Console.WriteLine($"coinCollecting(['.#', '#.'])  // {CoinCollecting(new[] { ".#", "#." })?.ToString() ?? "null"}"); // null
            Console.WriteLine($"coinCollecting(B)             // {CoinCollecting(B)}");
            Console.WriteLine($"coinCollecting(B2)            // {CoinCollecting(B2)}");

            // ---- Hyrjet e medha: duhet < 2 sekonda ----
            Console.WriteLine("\nLarge inputs:");
            var rnd = new Random(1);

            int[] big = new int[1_000_000];
            for (int i = 0; i < big.Length; i++) big[i] = rnd.Next(1, 100);
            Time("CoinRow(1,000,000 coins)", () =>
            {
                var r = CoinRow(big);
                // kontroll: pa fqinje dhe shuma = value
                long sum = 0;
                for (int i = 0; i < r.Picked.Count; i++)
                {
                    sum += big[r.Picked[i]];
                    if (i > 0 && r.Picked[i] - r.Picked[i - 1] < 2) return "GABIM: fqinje";
                }
                return sum == r.Value ? $"{r.Value} (ok)" : "GABIM: shuma";
            });

            Time("ChangeMaking([1,3,4], 99,999)", () =>
            {
                var r = ChangeMaking(D, 99_999)!;
                return r.Sum() == 99_999 ? $"{r.Count} coins (ok)" : "GABIM";
            });
            Time("CountWays(E, 99,999)", () => CountWays(E, 99_999).ToString().Length + " digits");

            string[] bigBoard = new string[400];
            for (int i = 0; i < 400; i++)
            {
                var row = new char[400];
                for (int j = 0; j < 400; j++) row[j] = rnd.Next(2) == 1 ? 'o' : '.';
                bigBoard[i] = new string(row);
            }
            Time("CoinCollecting(400 x 400)", () =>
            {
                var res = CoinCollecting(bigBoard)!;
                // kontroll: path ka 798 shkronja dhe mbledh sa max
                int r = 0, c = 0, got = bigBoard[0][0] == 'o' ? 1 : 0;
                foreach (char s in res.Path)
                {
                    if (s == 'D') r++; else c++;
                    if (bigBoard[r][c] == 'o') got++;
                }
                return res.Path.Length == 798 && got == res.Max ? $"{res.Max} (ok)" : "GABIM";
            });
        }

        static void Time(string name, Func<object> fn)
        {
            var sw = Stopwatch.StartNew();
            object result = fn();
            sw.Stop();
            Console.WriteLine($"{name.PadRight(32)} = {result,-14} {sw.ElapsedMilliseconds} ms");
        }
    }
}
