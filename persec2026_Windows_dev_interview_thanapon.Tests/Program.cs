using System;
using System.Linq;
using System.Text;
using persec2026_Windows_dev_interview_thanapon;

namespace persec2026_Windows_dev_interview_thanapon.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var results = InterviewSolutionVerifier.RunAll();
            Console.WriteLine(InterviewSolutionVerifier.BuildReport());

            return results.Any(result => !result.Passed) ? 1 : 0;
        }
    }
}
