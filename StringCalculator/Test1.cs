using System.Text.RegularExpressions;

namespace StringCalculator
{
    [TestClass]
    public class StringCalculator
    {
        private static readonly string delimiterStart = "//[";
        private static readonly string delimiterEnd = "]\n";

        [TestMethod]
        public void Add_EmptyString_Returns0()
            => Assert.AreEqual(0, Add(""));

        [TestMethod]
        public void Add_SingleNumber_ReturnsSameNumber()
            => Assert.AreEqual(1, Add("1"));

        [TestMethod]
        public void Add_TwoNumbers_ReturnsSum()
            => Assert.AreEqual(3, Add("1,2"));

        [TestMethod]
        public void Add_ManyNumbers_ReturnsSum()
            => Assert.AreEqual(15, Add("1,2,3,4,5"));

        [TestMethod]
        public void Add_NewLinesBetweenNumbers_ReturnsSum()
            => Assert.AreEqual(6, Add("1\n2,3"));

        [TestMethod]
        public void Add_CustomDelimiter_ReturnsSum()
            => Assert.AreEqual(3, Add("//[;]\n1;2"));

        [TestMethod]
        public void Add_NegativeNumber_ThrowsExceptionWithDetails()
        {
            string input = "2,-4,3,-5";
            string expectedMessage = "Negatives not allowed: -4,-5";

            try
            {
                Add(input);
                Assert.Fail("An ArgumentException should have been thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual(expectedMessage, ex.Message);
            }
        }

        [TestMethod]
        public void Add_NumbersGreaterThan1000_AreIgnored()
            => Assert.AreEqual(2, Add("1001,2"));

        [TestMethod]
        public void Add_LongDelimiter_ReturnsSum()
            => Assert.AreEqual(6, Add("//[|||]\n1|||2|||3"));

        [TestMethod]
        public void Add_MultipleDelimiters_ReturnsSum()
            => Assert.AreEqual(6, Add("//[|][%]\n1|2%3"));

        [TestMethod]
        public void Add_MultipleLongDelimiters_ReturnsSum()
            => Assert.AreEqual(10, Add("//[***][%%]\n1***2%%3,4"));

        
        //// answer to q1 
        //public static int Add(string numbers)
        //{
        //    if(!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] numberArray = numbers.Split(',');
        //        return numberArray.Select(n=>
        //        {
        //            _ = int.TryParse(n, out int result);
        //            return result;
        //        }).Sum();
        //    }
        //    return 0;
        //}

        ////can be simplified to, less readable imo 
        //public static int Add(string numbers)
        //{
        //    if(!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] numberArray = numbers.Split(',');
        //        return numberArray.Sum(n=>
        //        {
        //            _ = int.TryParse(n, out int result);
        //            return result;
        //        });
        //    }
        //    return 0;
        //}

        //// answer to q2 was kinda already accounted for in the first methods 
        //// answer to q3
        //public static int Add(string numbers)
        //{
        //    if (!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] numberArray = numbers.Split([',', '\n'], StringSplitOptions.None);

        //        return numberArray.Sum(n =>
        //        {
        //            _ = int.TryParse(n, out int result);
        //            return result;
        //        });
        //    }
        //    return 0;
        //}

        ////answer to q4
        //public static int Add(string numbers)
        //{
        //    if (!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] delimiters = [",", "\n"];
        //        if(numbers.StartsWith("//"))
        //        {
        //            int delimiterEndIndex = numbers.IndexOf('\n');
        //            if(delimiterEndIndex != -1)
        //            {
        //                string header = numbers.Substring(2, delimiterEndIndex - 2).Trim('[', ']');
        //                delimiters = [header];
        //                numbers = numbers.Substring(delimiterEndIndex + 1);  
        //            }
        //            else return 0;
        //        }

        //        string[] numberArray = numbers.Split(delimiters, StringSplitOptions.None);

        //        return numberArray.Sum(n =>
        //        {
        //            _ = int.TryParse(n, out int result);
        //            return result;
        //        });
        //    }
        //    return 0;
        //}

        ////can be simplified to use range operators and delimiterStart/End
        //public static int Add(string numbers)
        //{
        //    if (!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] delimiters = [",", "\n"];
        //        if (numbers.StartsWith(delimiterStart))
        //        {
        //            int delimiterEndIndex = numbers.IndexOf(delimiterEnd);
        //            if (delimiterEndIndex == -1) return 0; 

        //            string d = numbers.Substring(delimiterStart.Length, delimiterEndIndex - delimiterStart.Length);
        //            delimiters = [d];
        //            numbers = numbers[(delimiterEndIndex + delimiterEnd.Length)..];
        //        }

        //        string[] numberArray = numbers.Split(delimiters, StringSplitOptions.None);

        //        return numberArray.Sum(n =>
        //        {
        //            _ = int.TryParse(n, out int result);
        //            return result;
        //        });
        //    }
        //    return 0;
        //}

        ////q5
        //public static int Add(string numbers)
        //{
        //    if (!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] numberArray = numbers.Split([',', '\n'], StringSplitOptions.None);

        //        List<int> negativeNumbers = numberArray
        //            .Select(n => int.TryParse(n, out int r) ? r : 0)
        //            .Where(r => r < 0).ToList();

        //        if (negativeNumbers.Count != 0)
        //        {
        //            throw new ArgumentException($"Negatives not allowed: {string.Join(",", negativeNumbers)}");
        //        }

        //        return numberArray.Sum(n =>
        //        {
        //            _ = int.TryParse(n, out int result);
        //            return result;
        //        });
        //    }
        //    return 0;
        //}

        ////q6 
        //public static int Add(string numbers)
        //{
        //    if (!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] numberArray = numbers.Split([',', '\n'], StringSplitOptions.None);
        //        int sum = 0;

        //        foreach (string n in numberArray)
        //        {
        //            if (int.TryParse(n, out int result))
        //            {
        //                if (result < 0) throw new ArgumentException("Negatives not allowed");
        //                if (result > 1000) continue;
        //                sum += result;
        //            }
        //        }
        //        return sum;
        //    }
        //    return 0;
        //}

        ////q7
        //public static int Add(string numbers)
        //{
        //    if (!string.IsNullOrWhiteSpace(numbers))
        //    {
        //        string[] delimiters = [",", "\n"];
        //        if (numbers.StartsWith(delimiterStart))
        //        {
        //            int endIndex = numbers.IndexOf(delimiterEnd);
        //            if (endIndex != -1)
        //            {
        //                string d = numbers.Substring(delimiterStart.Length, endIndex - delimiterStart.Length);
        //                delimiters = [d];
        //                numbers = numbers.Substring(endIndex + delimiterEnd.Length);
        //            }
        //        }

        //        string[] numberArray = numbers.Split(delimiters, StringSplitOptions.None);
        //        int sum = 0;

        //        foreach (string n in numberArray)
        //        {
        //            if (int.TryParse(n, out int result))
        //            {
        //                if (result > 1000) 
        //                {
        //                    continue;
        //                }
        //                sum += result;
        //            }
        //        }
        //        return sum;
        //    }
        //    return 0;
        //}


        //q8

        public static int Add(string numbers)
        {
            if (string.IsNullOrWhiteSpace(numbers)) return 0;

            List<string> delimiters = [",", "\n"];

            if (numbers.StartsWith(delimiterStart))
            {
                int headerEnd = numbers.IndexOf(delimiterEnd);
                if (headerEnd != -1)
                {
                    string header = numbers.Substring(0, headerEnd + 1);
                    MatchCollection matches = Regex.Matches(header, @"\[(.*?)\]");
                    foreach (Match m in matches)
                    {
                        delimiters.Add(m.Groups[1].Value);
                    }
                    numbers = numbers.Substring(headerEnd + delimiterEnd.Length);
                }
            }
            else if (numbers.StartsWith("//"))
            {
                int newlineIndex = numbers.IndexOf('\n');
                if (newlineIndex != -1)
                {
                    delimiters.Add(numbers.Substring(2, newlineIndex - 2));
                    numbers = numbers.Substring(newlineIndex + 1);
                }
            }

            string[] numberArray = numbers.Split(delimiters.ToArray(), StringSplitOptions.None);
            List<int> negativeNumbers = [];
            int sum = 0;

            foreach (string n in numberArray)
            {
                if (int.TryParse(n, out int result))
                {
                    if (result < 0) negativeNumbers.Add(result);
                    else if (result <= 1000) sum += result;
                }
            }

            if (negativeNumbers.Count > 0)
            {
                throw new ArgumentException($"Negatives not allowed: {string.Join(",", negativeNumbers)}");
            }

            return sum;
        }

        //q9 already passes
    }
}