using System;

namespace ReactAPI.Utils
{
    public static class UnixTimestampConverter
    {
        // Method converts UNIX timestamp double value to valid DateTime format
        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dtDateTime = new DateTime(1970,1,1,0,0,0,0,DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds( unixTimeStamp ).ToLocalTime();
            return dtDateTime;
        }
        
        // Method converts DateTime format to UNIX timestamp double value
        public static double DateTimeToUnixTimeStamp(DateTime dateTime)
        {
            // Unix timestamp is seconds past epoch
            DateTime date = 
                new DateTime(1970,1,1,0,0,0,0,DateTimeKind.Utc);
            return (dateTime.AddHours(-2) - date).TotalSeconds;
        }
    }
}