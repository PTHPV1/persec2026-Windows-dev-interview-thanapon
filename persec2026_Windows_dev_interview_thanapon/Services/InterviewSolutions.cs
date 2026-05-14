using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace persec2026_Windows_dev_interview_thanapon
{
    /// <summary>
    /// รวมฟังก์ชันคำตอบสำหรับโจทย์ Pre-Interview ทั้ง 6 ข้อ
    /// โดยแต่ละเมธอดถูกแยกตามโจทย์เพื่อให้ตรวจสอบและเรียกใช้งานได้ง่าย
    /// </summary>
    public static class InterviewSolutions
    {
        private static readonly Dictionary<char, char> BracketPairs = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        private static readonly RomanNumeralMapEntry[] RomanMap =
        {
            new RomanNumeralMapEntry(1000, "M"),
            new RomanNumeralMapEntry(900, "CM"),
            new RomanNumeralMapEntry(500, "D"),
            new RomanNumeralMapEntry(400, "CD"),
            new RomanNumeralMapEntry(100, "C"),
            new RomanNumeralMapEntry(90, "XC"),
            new RomanNumeralMapEntry(50, "L"),
            new RomanNumeralMapEntry(40, "XL"),
            new RomanNumeralMapEntry(10, "X"),
            new RomanNumeralMapEntry(9, "IX"),
            new RomanNumeralMapEntry(5, "V"),
            new RomanNumeralMapEntry(4, "IV"),
            new RomanNumeralMapEntry(1, "I")
        };

        private static readonly Regex RomanPattern = new Regex(
            "^M{0,3}(CM|CD|D?C{0,3})(XC|XL|L?X{0,3})(IX|IV|V?I{0,3})$",
            RegexOptions.Compiled);

        /// <summary>
        /// โจทย์ข้อ 1:
        /// รับ string ที่ประกอบด้วยวงเล็บ (), [] และ {}
        /// แล้วตรวจสอบว่ามีการเปิดและปิดครบคู่ตามลำดับที่ถูกต้องหรือไม่
        /// </summary>
        /// <param name="input">ข้อความที่ต้องการตรวจสอบความสมดุลของวงเล็บ</param>
        /// <returns>true เมื่อวงเล็บครบคู่และลำดับถูกต้อง มิฉะนั้นคืนค่า false</returns>
        public static bool IsBalanced(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return true;
            }

            var stack = new Stack<char>();

            foreach (char character in input)
            {
                if (BracketPairs.ContainsValue(character))
                {
                    stack.Push(character);
                    continue;
                }

                char expectedOpeningBracket;
                if (!BracketPairs.TryGetValue(character, out expectedOpeningBracket))
                {
                    return false;
                }

                if (stack.Count == 0 || stack.Pop() != expectedOpeningBracket)
                {
                    return false;
                }
            }

            return stack.Count == 0;
        }

        /// <summary>
        /// โจทย์ข้อ 2:
        /// รับ array/string list แล้วเรียงแบบ alphanumeric หรือลำดับธรรมชาติ
        /// เช่น TH2 มาก่อน TH19 และ TH10 มาก่อน TH100
        /// </summary>
        /// <param name="items">ชุดข้อความที่ต้องการเรียงลำดับ</param>
        /// <returns>รายการข้อความที่เรียงแล้วตามกติกา natural sort</returns>
        public static IReadOnlyList<string> NaturalSort(IEnumerable<string> items)
        {
            if (items == null)
            {
                return Array.Empty<string>();
            }

            return items
                .Where(item => item != null)
                .OrderBy(item => item, new AlphanumericComparer())
                .ToList();
        }

        /// <summary>
        /// โจทย์ข้อ 3:
        /// รับคำค้นหา รายการคำ และจำนวนผลลัพธ์สูงสุด
        /// จากนั้นค้นหาแบบ ignore case และจัดลำดับผลลัพธ์เป็น
        /// คำที่ขึ้นต้นด้วย search -&gt; คำที่มี search อยู่กลางคำ -&gt; คำที่ลงท้ายด้วย search
        /// </summary>
        /// <param name="search">คำที่ใช้ค้นหา</param>
        /// <param name="items">รายการคำที่ใช้สำหรับแนะนำผลลัพธ์</param>
        /// <param name="maxResult">จำนวนผลลัพธ์สูงสุดที่ต้องการ</param>
        /// <returns>รายการคำที่ตรงเงื่อนไขและถูกเรียงตามลำดับความสำคัญของโจทย์</returns>
        public static IReadOnlyList<string> Autocomplete(string search, IEnumerable<string> items, int maxResult)
        {
            if (string.IsNullOrWhiteSpace(search) || items == null || maxResult <= 0)
            {
                return Array.Empty<string>();
            }

            return items
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => new AutocompleteCandidate(item, item.IndexOf(search, StringComparison.OrdinalIgnoreCase)))
                .Where(candidate => candidate.MatchIndex >= 0)
                .OrderBy(candidate => GetAutocompletePriority(candidate.Value, search))
                .ThenBy(candidate => candidate.Value, StringComparer.OrdinalIgnoreCase)
                .Take(maxResult)
                .Select(candidate => candidate.Value)
                .ToList();
        }

        /// <summary>
        /// โจทย์ข้อ 4 ฟังก์ชันที่ 1:
        /// รับจำนวนเต็มบวกแล้วแปลงเป็น Roman numeral ตามรูปแบบมาตรฐานสมัยใหม่
        /// </summary>
        /// <param name="number">จำนวนเต็มที่ต้องการแปลงเป็น Roman numeral</param>
        /// <returns>ข้อความ Roman numeral ของค่าที่ส่งเข้ามา</returns>
        public static string ToRoman(int number)
        {
            if (number <= 0 || number > 3999)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Roman numerals support values from 1 to 3999.");
            }

            var builder = new StringBuilder();

            foreach (RomanNumeralMapEntry entry in RomanMap)
            {
                while (number >= entry.Value)
                {
                    builder.Append(entry.Symbol);
                    number -= entry.Value;
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// โจทย์ข้อ 4 ฟังก์ชันที่ 2:
        /// รับข้อความ Roman numeral แล้วแปลงกลับเป็นจำนวนเต็ม
        /// โดยตรวจสอบรูปแบบให้เป็น Roman numeral มาตรฐานก่อนคำนวณ
        /// </summary>
        /// <param name="roman">ข้อความ Roman numeral ที่ต้องการแปลงกลับ</param>
        /// <returns>ค่าจำนวนเต็มที่ได้จาก Roman numeral</returns>
        public static int FromRoman(string roman)
        {
            if (string.IsNullOrWhiteSpace(roman))
            {
                throw new FormatException("Roman numeral must not be empty.");
            }

            string normalizedRoman = roman.Trim().ToUpperInvariant();
            if (!RomanPattern.IsMatch(normalizedRoman))
            {
                throw new FormatException("Roman numeral is not in a valid modern format.");
            }

            int result = 0;
            int index = 0;

            foreach (RomanNumeralMapEntry entry in RomanMap)
            {
                while (normalizedRoman.Substring(index).StartsWith(entry.Symbol, StringComparison.Ordinal))
                {
                    result += entry.Value;
                    index += entry.Symbol.Length;

                    if (index >= normalizedRoman.Length)
                    {
                        return result;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// โจทย์ข้อ 5:
        /// รับ Positive Int แล้วนำเลขแต่ละหลักมาเรียงจากมากไปน้อย
        /// ก่อนคืนค่ากลับเป็นจำนวนเต็มใหม่
        /// </summary>
        /// <param name="number">จำนวนเต็มไม่ติดลบที่ต้องการเรียงหลัก</param>
        /// <returns>จำนวนเต็มที่เกิดจากการเรียงเลขแต่ละหลักแบบ descending</returns>
        public static int SortDigitsDescending(int number)
        {
            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Only non-negative integers are supported.");
            }

            char[] digits = number.ToString(CultureInfo.InvariantCulture).ToCharArray();
            Array.Sort(digits);
            Array.Reverse(digits);

            long sortedValue = long.Parse(new string(digits), CultureInfo.InvariantCulture);
            if (sortedValue > int.MaxValue)
            {
                throw new OverflowException("Sorted digits exceed Int32.MaxValue.");
            }

            return (int)sortedValue;
        }

        /// <summary>
        /// โจทย์ข้อ 6:
        /// รับค่าเริ่มต้นของลำดับ Tribonacci ได้ 0-3 ตัว และรับ n ซึ่งเป็นจำนวนสมาชิกทั้งหมดที่ต้องการ
        /// จากนั้นคำนวณสมาชิกถัดไปโดยใช้ผลรวมของ 3 ค่าก่อนหน้า
        /// </summary>
        /// <param name="signature">ค่าเริ่มต้นของลำดับ อาจมีได้ตั้งแต่ 0 ถึง 3 ค่า</param>
        /// <param name="n">จำนวนสมาชิกทั้งหมดที่ต้องการในผลลัพธ์</param>
        /// <returns>ลำดับ Tribonacci ตามจำนวนที่ร้องขอ</returns>
        public static IReadOnlyList<int> GetTribonacci(IReadOnlyList<int> signature, int n)
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "n must be a non-negative integer.");
            }

            if (n == 0)
            {
                return Array.Empty<int>();
            }

            var result = new List<int>();
            if (signature != null)
            {
                result.AddRange(signature.Take(n));
            }

            while (result.Count < n)
            {
                int startIndex = Math.Max(0, result.Count - 3);
                int nextValue = 0;

                for (int index = startIndex; index < result.Count; index++)
                {
                    nextValue += result[index];
                }

                result.Add(nextValue);
            }

            return result;
        }

        /// <summary>
        /// ใช้กำหนดลำดับความสำคัญของ autocomplete ตามโจทย์
        /// 0 = ขึ้นต้นด้วย search, 1 = อยู่กลางคำ, 2 = ลงท้ายด้วย search
        /// </summary>
        private static int GetAutocompletePriority(string item, string search)
        {
            if (item.StartsWith(search, StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }

            if (item.EndsWith(search, StringComparison.OrdinalIgnoreCase))
            {
                return 2;
            }

            return 1;
        }

        private sealed class RomanNumeralMapEntry
        {
            public RomanNumeralMapEntry(int value, string symbol)
            {
                Value = value;
                Symbol = symbol;
            }

            public int Value { get; }

            public string Symbol { get; }
        }

        private sealed class AutocompleteCandidate
        {
            public AutocompleteCandidate(string value, int matchIndex)
            {
                Value = value;
                MatchIndex = matchIndex;
            }

            public string Value { get; }

            public int MatchIndex { get; }
        }
    }

    /// <summary>
    /// ตัวเปรียบเทียบสำหรับ natural sort
    /// โดยจะแยกส่วนตัวอักษรและตัวเลขออกจากกันก่อนนำมาเทียบลำดับ
    /// </summary>
    public sealed class AlphanumericComparer : IComparer<string>
    {
        private static readonly Regex TokenRegex = new Regex(@"\d+|\D+", RegexOptions.Compiled);

        /// <summary>
        /// เปรียบเทียบข้อความสองค่าแบบ natural sort
        /// เช่น TH2 จะน้อยกว่า TH19 แม้ว่าเปรียบเทียบแบบ string ตรง ๆ อาจให้ผลต่างกัน
        /// </summary>
        public int Compare(string left, string right)
        {
            if (ReferenceEquals(left, right))
            {
                return 0;
            }

            if (left == null)
            {
                return -1;
            }

            if (right == null)
            {
                return 1;
            }

            MatchCollection leftTokens = TokenRegex.Matches(left);
            MatchCollection rightTokens = TokenRegex.Matches(right);
            int tokenCount = Math.Min(leftTokens.Count, rightTokens.Count);

            for (int index = 0; index < tokenCount; index++)
            {
                string leftToken = leftTokens[index].Value;
                string rightToken = rightTokens[index].Value;

                int tokenComparison = CompareToken(leftToken, rightToken);
                if (tokenComparison != 0)
                {
                    return tokenComparison;
                }
            }

            if (leftTokens.Count != rightTokens.Count)
            {
                return leftTokens.Count.CompareTo(rightTokens.Count);
            }

            return string.Compare(left, right, StringComparison.OrdinalIgnoreCase);
        }

        private static int CompareToken(string leftToken, string rightToken)
        {
            bool leftIsNumber = char.IsDigit(leftToken[0]);
            bool rightIsNumber = char.IsDigit(rightToken[0]);

            if (leftIsNumber && rightIsNumber)
            {
                string normalizedLeft = NormalizeNumericToken(leftToken);
                string normalizedRight = NormalizeNumericToken(rightToken);

                if (normalizedLeft.Length != normalizedRight.Length)
                {
                    return normalizedLeft.Length.CompareTo(normalizedRight.Length);
                }

                int numberComparison = string.CompareOrdinal(normalizedLeft, normalizedRight);
                if (numberComparison != 0)
                {
                    return numberComparison;
                }

                return leftToken.Length.CompareTo(rightToken.Length);
            }

            int textComparison = string.Compare(leftToken, rightToken, StringComparison.OrdinalIgnoreCase);
            if (textComparison != 0)
            {
                return textComparison;
            }

            return string.CompareOrdinal(leftToken, rightToken);
        }

        private static string NormalizeNumericToken(string value)
        {
            string trimmed = value.TrimStart('0');
            return trimmed.Length == 0 ? "0" : trimmed;
        }
    }
}
