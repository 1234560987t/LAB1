using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB1
{
    public class Class1
    {
        public int CalculateMinutesToMidnight(TimeSpan currentTime)
        {
            TimeSpan midnight = TimeSpan.FromHours(24);
            TimeSpan timeToMidnight = midnight - currentTime;
            return (int)timeToMidnight.TotalMinutes;
        }

        public TimeSpan AddMinutes(TimeSpan currentTime, int minutes)
        {
            TimeSpan newTime = currentTime.Add(TimeSpan.FromMinutes(minutes));
            if (newTime >= TimeSpan.FromDays(1))
            {
                newTime = newTime - TimeSpan.FromDays(1);
            }
            return newTime;
        }
    }
}