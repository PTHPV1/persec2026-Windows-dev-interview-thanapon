using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace persec2026_Windows_dev_interview_thanapon
{
    public static class InterviewSolutionVerifier
    {
        public static IReadOnlyList<VerificationCaseResult> RunAll()
        {
            var results = new List<VerificationCaseResult>();

            results.Add(AssertEqual("Q1.1 Balanced ()", "True", InterviewSolutions.IsBalanced("()").ToString()));
            results.Add(AssertEqual("Q1.2 Balanced ([]]", "False", InterviewSolutions.IsBalanced("([]]").ToString()));
            results.Add(AssertEqual("Q1.3 Balanced ([{}])", "True", InterviewSolutions.IsBalanced("([{}])").ToString()));
            results.Add(AssertEqual("Q1.4 Balanced ([[{}]]]", "False", InterviewSolutions.IsBalanced("([[{}]]]").ToString()));
            results.Add(AssertEqual("Q1.5 Balanced )", "False", InterviewSolutions.IsBalanced(")").ToString()));
            results.Add(AssertEqual("Q1.6 Balanced (]}])", "False", InterviewSolutions.IsBalanced("(]}])").ToString()));
            results.Add(AssertEqual("Q1.7 Balanced ([)]", "False", InterviewSolutions.IsBalanced("([)]").ToString()));
            results.Add(AssertEqual("Q1.8 Balanced {", "False", InterviewSolutions.IsBalanced("{").ToString()));

            results.Add(AssertEqual(
                "Q2.1 Natural sort [TH19, SG20, TH2]",
                "[SG20, TH2, TH19]",
                FormatStrings(InterviewSolutions.NaturalSort(new[] { "TH19", "SG20", "TH2" }))));
            results.Add(AssertEqual(
                "Q2.2 Natural sort [TH10, TH3Netflix, TH1, TH7]",
                "[TH1, TH3Netflix, TH7, TH10]",
                FormatStrings(InterviewSolutions.NaturalSort(new[] { "TH10", "TH3Netflix", "TH1", "TH7" }))));

            results.Add(AssertEqual(
                "Q3.1 Autocomplete",
                "[Think, Mother]",
                FormatStrings(InterviewSolutions.Autocomplete(
                    "th",
                    new[] { "Mother", "Think", "Worthy", "Apple", "Android" },
                    2))));

            results.Add(AssertEqual("Q4.1 ToRoman 1989", "MCMLXXXIX", InterviewSolutions.ToRoman(1989)));
            results.Add(AssertEqual("Q4.2 ToRoman 2000", "MM", InterviewSolutions.ToRoman(2000)));
            results.Add(AssertEqual("Q4.3 ToRoman 68", "LXVIII", InterviewSolutions.ToRoman(68)));
            results.Add(AssertEqual("Q4.4 ToRoman 109", "CIX", InterviewSolutions.ToRoman(109)));
            results.Add(AssertEqual("Q4.5 FromRoman MCMLXXXIX", "1989", InterviewSolutions.FromRoman("MCMLXXXIX").ToString()));
            results.Add(AssertEqual("Q4.6 FromRoman MM", "2000", InterviewSolutions.FromRoman("MM").ToString()));
            results.Add(AssertEqual("Q4.7 FromRoman LXVIII", "68", InterviewSolutions.FromRoman("LXVIII").ToString()));
            results.Add(AssertEqual("Q4.8 FromRoman CIX", "109", InterviewSolutions.FromRoman("CIX").ToString()));

            results.Add(AssertEqual("Q5.1 SortDigitsDescending 3008", "8300", InterviewSolutions.SortDigitsDescending(3008).ToString()));
            results.Add(AssertEqual("Q5.2 SortDigitsDescending 1989", "9981", InterviewSolutions.SortDigitsDescending(1989).ToString()));
            results.Add(AssertEqual("Q5.3 SortDigitsDescending 2679", "9762", InterviewSolutions.SortDigitsDescending(2679).ToString()));
            results.Add(AssertEqual("Q5.4 SortDigitsDescending 9163", "9631", InterviewSolutions.SortDigitsDescending(9163).ToString()));

            results.Add(AssertEqual(
                "Q6.1 Tribonacci [1, 3, 5], 5",
                "[1, 3, 5, 9, 17]",
                FormatIntegers(InterviewSolutions.GetTribonacci(new[] { 1, 3, 5 }, 5))));
            results.Add(AssertEqual(
                "Q6.2 Tribonacci [2, 2, 2], 3",
                "[2, 2, 2]",
                FormatIntegers(InterviewSolutions.GetTribonacci(new[] { 2, 2, 2 }, 3))));
            results.Add(AssertEqual(
                "Q6.3 Tribonacci [10, 10, 10], 4",
                "[10, 10, 10, 30]",
                FormatIntegers(InterviewSolutions.GetTribonacci(new[] { 10, 10, 10 }, 4))));

            results.Add(AssertEqual(
                "Extra.1 Tribonacci [] , 5",
                "[0, 0, 0, 0, 0]",
                FormatIntegers(InterviewSolutions.GetTribonacci(Array.Empty<int>(), 5))));
            results.Add(AssertEqual(
                "Extra.2 Tribonacci [1], 5",
                "[1, 1, 2, 4, 7]",
                FormatIntegers(InterviewSolutions.GetTribonacci(new[] { 1 }, 5))));

            return results;
        }

        public static string BuildReport()
        {
            IReadOnlyList<VerificationCaseResult> results = RunAll();
            int passedCount = results.Count(result => result.Passed);
            var builder = new StringBuilder();

            builder.AppendLine(string.Format("Passed {0}/{1} checks", passedCount, results.Count));
            builder.AppendLine();

            foreach (VerificationCaseResult result in results)
            {
                builder.AppendLine(string.Format(
                    "{0} {1}",
                    result.Passed ? "[PASS]" : "[FAIL]",
                    result.Name));

                if (!result.Passed)
                {
                    builder.AppendLine(string.Format("  Expected: {0}", result.Expected));
                    builder.AppendLine(string.Format("  Actual:   {0}", result.Actual));
                }
            }

            return builder.ToString().TrimEnd();
        }

        private static VerificationCaseResult AssertEqual(string name, string expected, string actual)
        {
            return new VerificationCaseResult(name, expected, actual, string.Equals(expected, actual, StringComparison.Ordinal));
        }

        private static string FormatStrings(IEnumerable<string> values)
        {
            return "[" + string.Join(", ", values) + "]";
        }

        private static string FormatIntegers(IEnumerable<int> values)
        {
            return "[" + string.Join(", ", values) + "]";
        }
    }

    public sealed class VerificationCaseResult
    {
        public VerificationCaseResult(string name, string expected, string actual, bool passed)
        {
            Name = name;
            Expected = expected;
            Actual = actual;
            Passed = passed;
        }

        public string Name { get; }

        public string Expected { get; }

        public string Actual { get; }

        public bool Passed { get; }
    }
}
