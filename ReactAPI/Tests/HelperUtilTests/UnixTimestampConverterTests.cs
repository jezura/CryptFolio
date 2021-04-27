using System;
using ReactAPI.Utils;
using Xunit;

namespace ReactAPI.Tests
{
    public class UnixTimestampConverterTests
    {

        [Fact]
        public void TestUnixTimeStampToDateTimeMethod()
        {
            double unixTimestampToConvert = 1619446810;

            DateTime converted = UnixTimestampConverter.UnixTimeStampToDateTime(unixTimestampToConvert);
            
            // Tests if conversion from Unix Timestamp to Datetime is correct
            Assert.Equal(DateTime.Parse("2021-04-26T14:20:10+00:00"), converted);
        }
        
        [Fact]
        public void TestDateTimeToUnixTimeStampMethod()
        {
            DateTime dateTimeToConvert = DateTime.Parse("2021-04-26T14:20:10+00:00");

            double converted = UnixTimestampConverter.DateTimeToUnixTimeStamp(dateTimeToConvert.AddHours(-2));
            
            // Tests if conversion from Datetime to Unix Timestamp is correct
            Assert.Equal(1619446810, converted);
        }
    }
}