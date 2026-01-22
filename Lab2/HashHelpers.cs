using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2
{
    public static class HashHelpers
    {
        public static int GetBucketIndex(int hashCode, int bucketCount)
        {
            int positiveHash = hashCode & 0x7FFFFFFF;
            return positiveHash % bucketCount;
        }
    }
}
