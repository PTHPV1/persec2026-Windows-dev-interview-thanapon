using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace persec2026_Windows_dev_interview_thanapon
{
    public partial class Form1 : Form
    {
        private readonly List<TaskOption> _taskOptions = new List<TaskOption>();

        public Form1()
        {
            InitializeComponent();
            InitializeTasks();
        }

        private void InitializeTasks()
        {
            _taskOptions.Add(new TaskOption(InterviewTask.BalancedBrackets, "1. Balanced brackets"));
            _taskOptions.Add(new TaskOption(InterviewTask.NaturalSort, "2. Natural / alphanumeric sort"));
            _taskOptions.Add(new TaskOption(InterviewTask.Autocomplete, "3. Autocomplete"));
            _taskOptions.Add(new TaskOption(InterviewTask.RomanNumerals, "4. Roman numerals"));
            _taskOptions.Add(new TaskOption(InterviewTask.SortDigitsDescending, "5. Sort digits descending"));
            _taskOptions.Add(new TaskOption(InterviewTask.Tribonacci, "6. Tribonacci"));

            cmbTaskSelector.DataSource = _taskOptions;
            cmbTaskSelector.SelectedIndex = 0;
            txtResult.Text = InterviewSolutionVerifier.BuildReport();
            UpdateTaskLayout();
        }

        private void cmbTaskSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTaskLayout();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            try
            {
                txtResult.Text = ExecuteSelectedTask();
            }
            catch (Exception exception)
            {
                txtResult.Text = "Error: " + exception.Message;
            }
        }

        private void btnRunSamples_Click(object sender, EventArgs e)
        {
            txtResult.Text = InterviewSolutionVerifier.BuildReport();
        }

        private string ExecuteSelectedTask()
        {
            TaskOption selectedTask = cmbTaskSelector.SelectedItem as TaskOption;
            if (selectedTask == null)
            {
                return "Please select a task.";
            }

            switch (selectedTask.Value)
            {
                case InterviewTask.BalancedBrackets:
                    return string.Format(
                        "Input: {0}{1}Result: {2}",
                        txtInput1.Text,
                        Environment.NewLine,
                        InterviewSolutions.IsBalanced(txtInput1.Text).ToString().ToLowerInvariant());

                case InterviewTask.NaturalSort:
                    return string.Format(
                        "Input: {0}{1}Result: {2}",
                        FormatStringArray(ParseStringArray(txtInput1.Text)),
                        Environment.NewLine,
                        FormatStringArray(InterviewSolutions.NaturalSort(ParseStringArray(txtInput1.Text))));

                case InterviewTask.Autocomplete:
                    return string.Format(
                        "Search: {0}{1}Items: {2}{1}MaxResult: {3}{1}Result: {4}",
                        txtInput1.Text,
                        Environment.NewLine,
                        FormatStringArray(ParseStringArray(txtInput2.Text)),
                        ParseInteger(txtInput3.Text),
                        FormatStringArray(InterviewSolutions.Autocomplete(
                            txtInput1.Text,
                            ParseStringArray(txtInput2.Text),
                            ParseInteger(txtInput3.Text))));

                case InterviewTask.RomanNumerals:
                    return ExecuteRomanNumeralTask();

                case InterviewTask.SortDigitsDescending:
                    return string.Format(
                        "Input: {0}{1}Result: {2}",
                        txtInput1.Text,
                        Environment.NewLine,
                        InterviewSolutions.SortDigitsDescending(ParseInteger(txtInput1.Text)));

                case InterviewTask.Tribonacci:
                    return string.Format(
                        "Signature: {0}{1}n: {2}{1}Result: {3}",
                        FormatIntegerArray(ParseIntegerArray(txtInput1.Text)),
                        Environment.NewLine,
                        ParseNonNegativeInteger(txtInput2.Text),
                        FormatIntegerArray(InterviewSolutions.GetTribonacci(
                            ParseIntegerArray(txtInput1.Text),
                            ParseNonNegativeInteger(txtInput2.Text))));

                default:
                    return "Task is not supported.";
            }
        }

        private string ExecuteRomanNumeralTask()
        {
            bool hasNumber = !string.IsNullOrWhiteSpace(txtInput1.Text);
            bool hasRoman = !string.IsNullOrWhiteSpace(txtInput2.Text);

            if (!hasNumber && !hasRoman)
            {
                throw new InvalidOperationException("Fill either Number or Roman numeral.");
            }

            if (hasNumber && hasRoman)
            {
                return string.Format(
                    "Number -> Roman: {0} => {1}{2}Roman -> Number: {3} => {4}",
                    ParseInteger(txtInput1.Text),
                    InterviewSolutions.ToRoman(ParseInteger(txtInput1.Text)),
                    Environment.NewLine,
                    txtInput2.Text.Trim(),
                    InterviewSolutions.FromRoman(txtInput2.Text));
            }

            if (hasNumber)
            {
                int number = ParseInteger(txtInput1.Text);
                return string.Format("Number -> Roman: {0} => {1}", number, InterviewSolutions.ToRoman(number));
            }

            return string.Format(
                "Roman -> Number: {0} => {1}",
                txtInput2.Text.Trim(),
                InterviewSolutions.FromRoman(txtInput2.Text));
        }

        private void UpdateTaskLayout()
        {
            TaskOption selectedTask = cmbTaskSelector.SelectedItem as TaskOption;
            if (selectedTask == null)
            {
                return;
            }

            lblInput3.Visible = true;
            txtInput3.Visible = true;

            switch (selectedTask.Value)
            {
                case InterviewTask.BalancedBrackets:
                    lblInput1.Text = "Bracket string";
                    lblInput2.Visible = false;
                    txtInput2.Visible = false;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    txtInput1.Text = "([{}])";
                    txtHelp.Text = "รองรับตัวอักษร (), [], {} และจะคืนค่า true/false ว่าจับคู่ถูกต้องหรือไม่";
                    break;

                case InterviewTask.NaturalSort:
                    lblInput1.Text = "String array";
                    lblInput2.Visible = false;
                    txtInput2.Visible = false;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    txtInput1.Text = "TH19, SG20, TH2";
                    txtHelp.Text = "กรอก array string ได้ทั้งแบบคั่นด้วย comma หรือขึ้นบรรทัดใหม่ เช่น TH10, TH3Netflix, TH1, TH7";
                    break;

                case InterviewTask.Autocomplete:
                    lblInput1.Text = "Search";
                    lblInput2.Text = "Items";
                    lblInput2.Visible = true;
                    txtInput2.Visible = true;
                    lblInput3.Text = "Max result";
                    txtInput1.Text = "th";
                    txtInput2.Text = "Mother, Think, Worthy, Apple, Android";
                    txtInput3.Text = "2";
                    txtHelp.Text = "ค้นหาแบบ ignore case แล้วเรียงผลลัพธ์เป็น ขึ้นต้น -> อยู่กลางคำ -> อยู่ท้ายคำ";
                    break;

                case InterviewTask.RomanNumerals:
                    lblInput1.Text = "Number";
                    lblInput2.Text = "Roman numeral";
                    lblInput2.Visible = true;
                    txtInput2.Visible = true;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    txtInput1.Text = "1989";
                    txtInput2.Text = "MCMLXXXIX";
                    txtHelp.Text = "กรอก Number เพื่อแปลงเป็น Roman numeral หรือกรอก Roman numeral เพื่อแปลงกลับเป็นจำนวนเต็ม";
                    break;

                case InterviewTask.SortDigitsDescending:
                    lblInput1.Text = "Positive int";
                    lblInput2.Visible = false;
                    txtInput2.Visible = false;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    txtInput1.Text = "3008";
                    txtHelp.Text = "เรียงตัวเลขในจำนวนเต็มจากมากไปน้อยแล้วคืนค่าเป็นจำนวนเต็มใหม่";
                    break;

                case InterviewTask.Tribonacci:
                    lblInput1.Text = "Signature";
                    lblInput2.Text = "n";
                    lblInput2.Visible = true;
                    txtInput2.Visible = true;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    txtInput1.Text = "1, 3, 5";
                    txtInput2.Text = "5";
                    txtHelp.Text = "Signature รองรับสมาชิก 0-3 ตัว และ n คือจำนวนผลลัพธ์ทั้งหมดที่ต้องการรวมค่าเริ่มต้น";
                    break;
            }
        }

        private static string[] ParseStringArray(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return Array.Empty<string>();
            }

            return SplitInput(rawText)
                .Select(value => value.Trim().Trim('"'))
                .Where(value => value.Length > 0)
                .ToArray();
        }

        private static int[] ParseIntegerArray(string rawText)
        {
            return SplitInput(rawText)
                .Select(ParseInteger)
                .ToArray();
        }

        private static IEnumerable<string> SplitInput(string rawText)
        {
            string normalized = rawText.Trim();
            if (normalized.StartsWith("[") && normalized.EndsWith("]"))
            {
                normalized = normalized.Substring(1, normalized.Length - 2);
            }

            return Regex.Split(normalized, @"[\r\n,;]+")
                .Select(value => value.Trim())
                .Where(value => value.Length > 0);
        }

        private static int ParseInteger(string rawText)
        {
            int value;
            if (!int.TryParse(rawText.Trim(), out value))
            {
                throw new FormatException("Input must be a valid integer.");
            }

            return value;
        }

        private static int ParseNonNegativeInteger(string rawText)
        {
            int value = ParseInteger(rawText);
            if (value < 0)
            {
                throw new FormatException("Input must be a non-negative integer.");
            }

            return value;
        }

        private static string FormatStringArray(IEnumerable<string> values)
        {
            return "[" + string.Join(", ", values) + "]";
        }

        private static string FormatIntegerArray(IEnumerable<int> values)
        {
            return "[" + string.Join(", ", values) + "]";
        }

        private sealed class TaskOption
        {
            public TaskOption(InterviewTask value, string title)
            {
                Value = value;
                Title = title;
            }

            public InterviewTask Value { get; }

            public string Title { get; }

            public override string ToString()
            {
                return Title;
            }
        }

        private enum InterviewTask
        {
            BalancedBrackets,
            NaturalSort,
            Autocomplete,
            RomanNumerals,
            SortDigitsDescending,
            Tribonacci
        }
    }
}
