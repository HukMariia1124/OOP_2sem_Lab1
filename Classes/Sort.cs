using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace WpfApp1.Classes
{
    public class Sort
    {
        public static async Task<string> CheckAlgorithm(
        string name,
        Action<int[], CancellationToken> referenceSort,
        Action<int[], CancellationToken> studentSort)
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine($"=== {name} ===");

            foreach (var test in ReadArraysFromFile("testdata.txt"))
            {
                bool flowControl = await Check(referenceSort, studentSort, report, test);
                if (!flowControl)
                {
                    continue;
                }
            }

            foreach (var test in GenerateTests())
            {
                bool flowControl = await Check(referenceSort, studentSort, report, test);
                if (!flowControl)
                {
                    continue;
                }
            }

            return report.ToString();
        }

        private static async Task<bool> Check(Action<int[], CancellationToken> referenceSort, Action<int[], CancellationToken> studentSort, StringBuilder report, int[] test)
        {
            var (refResult, tRef, refError) = await RunAndMeasureAsync(referenceSort, test);
            var (studResult, tStud, studError) = await RunAndMeasureAsync(studentSort, test);

            if (refError != null)
            {
                report.AppendLine(
                    $"Size {test.Length}: REFERENCE ERROR ({refError})");
                return false;
            }

            if (studError != null)
            {
                report.AppendLine(
                    $"Size {test.Length}: STUDENT ERROR ({studError}) | " +
                    $"Reference: OK (ref={tRef / 1000.0:F3}s)");
                return false;
            }

            bool sameResult = refResult!.SequenceEqual(studResult!);

            bool comparableTime =
                Math.Max(0, tRef / 4 - 200) <= tStud &&
                tStud <= 4 * tRef + 200;

            report.AppendLine(
                $"Size {test.Length}: " +
                $"Result={(sameResult ? "OK" : "FAIL")} | " +
                $"Time={(comparableTime ? "OK" : "FAIL")} " +
                $"(ref={tRef / 1000.0:F3}s, stud={tStud / 1000.0:F3}s)");
            return true;
        }

        private static async Task<(int[]?, long, string?)> RunAndMeasureAsync(
            Action<int[], CancellationToken> sort,
            int[] input)
        {
            int[] copy = (int[])input.Clone();
            using CancellationTokenSource cts = new CancellationTokenSource(30000);

            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                await Task.Run(() => sort(copy, cts.Token));
                sw.Stop();
                return (copy, sw.ElapsedMilliseconds, null);
            }
            catch (OperationCanceledException) { sw.Stop(); return (null, sw.ElapsedMilliseconds, "Timeout"); }
            catch (IndexOutOfRangeException ex)
            {
                sw.Stop();
                return (null, sw.ElapsedMilliseconds, $"Index error: {ex.Message}");
            }
            catch (Exception ex)
            {
                sw.Stop();
                return (null, sw.ElapsedMilliseconds, $"{ex.GetType().Name}: {ex.Message}");
            }
        }

        private static int[][] GenerateTests()
        {
            Random rnd = new Random();

            var almostSorted = Enumerable.Range(1, 500).ToArray();
            // Swap 5 pairs of elements
            for (int k = 0; k < 5; k++)
            {
                int idx1 = rnd.Next(almostSorted.Length);
                int idx2 = rnd.Next(almostSorted.Length);
                (almostSorted[idx1], almostSorted[idx2]) = (almostSorted[idx2], almostSorted[idx1]);
            }
            return new int[][]
            {
                Enumerable.Range(1, 50).OrderBy(x => rnd.Next()).ToArray(),
                Enumerable.Range(1, 500).OrderBy(x => rnd.Next()).ToArray(),
                Enumerable.Range(1, 5000).OrderBy(x => rnd.Next()).ToArray(),
                Enumerable.Range(1, 50000).OrderBy(x => rnd.Next()).ToArray(),
                Enumerable.Range(1, 500).ToArray(), // відсортований
                almostSorted, // майже відсортований
                Enumerable.Range(1, 500).Reverse().ToArray() // обернений
            };
        }

        private static int[][] ReadArraysFromFile(string filePath)
        {
            List<int[]> arrays = new List<int[]>();

            try
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] tokens = line.Split(new[] { ' ', ',', ';', '\t' }, 
                        StringSplitOptions.RemoveEmptyEntries);

                    int[] array = new int[tokens.Length];
                    for (int i = 0; i < tokens.Length; i++)
                    {
                        if (!int.TryParse(tokens[i].Trim(), out array[i]))
                        {
                            throw new FormatException($"Invalid number format: {tokens[i]}");
                        }
                    }

                    arrays.Add(array);
                }
            }
            catch (FileNotFoundException ex)
            {
                throw new FileNotFoundException($"Test file not found: {filePath}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error reading arrays from file: {ex.Message}", ex);
            }

            return arrays.ToArray();
        }

        public static void ReferenceSelectionSort(int[] arr, CancellationToken token)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                token.ThrowIfCancellationRequested();

                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    token.ThrowIfCancellationRequested();
                    if (arr[j] < arr[min])
                        min = j;
                }

                (arr[i], arr[min]) = (arr[min], arr[i]);
            }
        }

        public static void ReferenceShakerSort(int[] arr, CancellationToken token)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                token.ThrowIfCancellationRequested();

                for (int i = left; i < right; i++)
                {
                    token.ThrowIfCancellationRequested();
                    if (arr[i] > arr[i + 1])
                        (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                }

                right--;

                for (int i = right; i > left; i--)
                {
                    token.ThrowIfCancellationRequested();
                    if (arr[i - 1] > arr[i])
                        (arr[i - 1], arr[i]) = (arr[i], arr[i - 1]);
                }

                left++;
            }
        }

        public static void StudentSelectionSort(int[] arr, CancellationToken token)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                token.ThrowIfCancellationRequested();
                int minIndex = i;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    token.ThrowIfCancellationRequested();
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                arr[i] = arr[minIndex];
            }
        }

        public static void StudentShakerSort(int[] arr, CancellationToken token)
        {
            for (int pass = 0; pass < arr.Length*4; pass++)
            {
                token.ThrowIfCancellationRequested();
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    token.ThrowIfCancellationRequested();
                    if (arr[i] > arr[i + 1])
                        (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                }

                for (int i = arr.Length - 1; i > 0; i--)
                {
                    token.ThrowIfCancellationRequested();
                    if (arr[i - 1] > arr[i])
                        (arr[i - 1], arr[i]) = (arr[i], arr[i - 1]);
                }
            }
        }

        public static void StudentBrokenSort(int[] arr, CancellationToken token)
        {
            for (int i = 0; i < arr.Length + 1; i++)
            {
                token.ThrowIfCancellationRequested();

                int min = i;
                for (int j = i + 1; j < arr.Length + 1; j++)
                {
                    token.ThrowIfCancellationRequested();
                    if (arr[j] < arr[min])
                        min = j;
                }

                (arr[i], arr[min]) = (arr[min], arr[i]);
            }
        }
    }
}
