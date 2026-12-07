using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public struct RangeData
    {
        private static readonly string[] magPrefix = new string[5]
        {
        string.Empty,
        "k",
        "M",
        "G",
        "T"
        };

        private static readonly string[] minPrefix = new string[5]
        {
        string.Empty,
        "m",
        "µ",
        "n",
        "p"
        };

        [DataMember]
        public string Text;

        [DataMember]
        public double Factor;

        [DataMember]
        public string SmallText;

        [DataMember]
        public double SmallFactor;

        [DataMember]
        public string Unit;

        [DataMember]
        public decimal Value;

        public static RangeData SplitRangeToParts(string rangeText)
        {
            int num = 0;
            RangeData result = default(RangeData);
            if (!string.IsNullOrEmpty(rangeText))
            {
                result.Text = rangeText;
                Match match = Regex.Match(rangeText, "[-+,.0-9]+");
                if (match.Success)
                {
                    string value = match.Value;
                    double num2 = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    result.Value = Convert.ToDecimal(num2, CultureInfo.InvariantCulture);
                    match = Regex.Match(rangeText, "[a-zA-Z]+");
                    result.Unit = match.Value;
                    string text = result.Unit.Substring(0, 1);
                    if (text.Length != 0)
                    {
                        int num3 = 0;
                        string[] array = minPrefix;
                        foreach (string value2 in array)
                        {
                            if (text.Equals(value2))
                            {
                                num = num3;
                                break;
                            }
                            num3--;
                        }
                        num3 = 0;
                        array = magPrefix;
                        foreach (string value3 in array)
                        {
                            if (text.Equals(value3))
                            {
                                num = num3;
                                break;
                            }
                            num3++;
                        }
                        if (num != 0)
                        {
                            result.Unit = result.Unit.Substring(1);
                        }
                    }
                    result.Factor = num2 * Math.Pow(10.0, num * 3);
                    if (value.Substring(0, 1) == "2")
                    {
                        result.SmallFactor = result.Factor / 10.0;
                        result.SmallText = (num2 / 10.0).ToString("G");
                    }
                    else
                    {
                        result.SmallFactor = result.Factor / 10.0;
                        result.SmallText = (num2 / 10.0).ToString("G");
                    }
                    result.SmallText += match.Value;
                }
            }
            return result;
        }
    }
}
