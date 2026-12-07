/*
  Advanced Algorithms — Week 6
  Task 1 - Trace   The coin-row problem
  F(n) = max(c[n] + F(n-2), F(n-1)),  F(0) = 0,  F(1) = c[1]
  Nuk lejohet te merren dy monedha fqinje.
*/

namespace AlgoritmeTeAvancuara.java7
{
    public class Detyra
    {
        static readonly int[] C = { 5, 1, 2, 10, 6, 2 };

        // ---- Numeruesi i thirrjeve ----
        static long calls = 0;
        static void ResetCalls() { calls = 0; }
        static long GetCalls() { return calls; }

        // ---- Slide 2: rekursion i drejtperdrejte (eksponencial) ----
        public static int CoinRowRec(int[] c) => CoinRowRec(c, c.Length);

        public static int CoinRowRec(int[] c, int n)
        {
            calls++;
            if (n == 0) return 0;
            if (n == 1) return c[0];
            return Math.Max(c[n - 1] + CoinRowRec(c, n - 2),
                            CoinRowRec(c, n - 1));
        }

        // ---- Slide 3: memoisation (top-down DP) ----
        // Heren e pare qe llogaritet F(k), pergjigjja ruhet ne Map (Dictionary ne C#).
        // Cdo thirrje e mevonshme me te njejtin k e kthen vleren menjehere.
        // Per cdo thirrje te CoinRowMemo krijohet nje memo i ri.
        public static int CoinRowMemo(int[] c)
        {
            var memo = new Dictionary<int, int>();   // const memo = new Map();

            int F(int n)
            {
                calls++;
                if (memo.ContainsKey(n)) return memo[n];
                int v;
                if (n == 0) v = 0;
                else if (n == 1) v = c[0];
                else v = Math.Max(c[n - 1] + F(n - 2), F(n - 1));
                memo[n] = v;                          // memo.set(n, v);
                return v;
            }

            return F(c.Length);
        }

        // ---- Slide 4: njesoj si CoinRowMemo, pervec memo-s ----
        // Map krijohet NJE HERE, kur ngarkohet file, jashte funksionit.
        // Ndahet nga te gjitha thirrjet e CoinRowMemo2, pavaresisht cilat monedha jepen.
        // (memo i brendshem i CoinRowMemo eshte variabel tjeter.)
        static readonly Dictionary<int, int> memo = new Dictionary<int, int>();   // const memo = new Map();

        public static int CoinRowMemo2(int[] c)
        {
            int F(int n)
            {
                calls++;
                if (memo.ContainsKey(n)) return memo[n];
                int v;
                if (n == 0) v = 0;
                else if (n == 1) v = c[0];
                else v = Math.Max(c[n - 1] + F(n - 2), F(n - 1));
                memo[n] = v;
                return v;
            }

            return F(c.Length);
        }

        // ---- Step 3: thirrjet sipas rendit te tabeles, secila pas ResetCalls() ----
        public static void Run()
        {
            Console.WriteLine("\n--- java7: The coin-row problem ---");
            Console.WriteLine("C = [" + string.Join(", ", C) + "]\n");

            int[] ones = Enumerable.Repeat(1, 20).ToArray(); // Array(20).fill(1)

            var tests = new (string Name, Func<int> Fn, bool CountsCalls)[]
            {
                ("coinRowRec(C)",                 () => CoinRowRec(C),              true),
                ("coinRowRec(Array(20).fill(1))", () => CoinRowRec(ones),           true),
                ("coinRowMemo(C)",                () => CoinRowMemo(C),             true),
                ("coinRowMemo2(C)",               () => CoinRowMemo2(C),            false),
                ("coinRowMemo2([1, 2, 3])",       () => CoinRowMemo2(new[] {1,2,3}), false),
                ("coinRowMemo([1, 2, 3])",        () => CoinRowMemo(new[] {1,2,3}),  true),
            };

            Console.WriteLine("Call".PadRight(34) + "Real value".PadRight(12) + "Real calls");
            Console.WriteLine(new string('-', 56));
            foreach (var t in tests)
            {
                ResetCalls();
                int value = t.Fn();
                string c = t.CountsCalls ? GetCalls().ToString() : "—";
                Console.WriteLine(t.Name.PadRight(34) + value.ToString().PadRight(12) + c);
            }
        }
    }
}
