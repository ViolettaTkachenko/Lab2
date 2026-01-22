using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Lab2
{
    public class CustomHashSet :  IEnumerable<string>
    {
        
        private List<string>?[] _buckets;

        private int _count;

        public CustomHashSet(int capacity = 16)
        {
            _buckets = new List<string>?[capacity];
            _count = 0;
        }

        public void Add(string item)
        {
            int hashCode = item.GetHashCode();

            int bucketIndex = HashHelpers.GetBucketIndex(hashCode, _buckets.Length);

            if (_buckets[bucketIndex] == null)
            {
                _buckets[bucketIndex] = new List<string>();
            }

            if (!_buckets[bucketIndex]!.Contains(item))
            {
                _buckets[bucketIndex]!.Add(item);

                _count++;
            }
        }

        public bool Contains(string? item)
        {
            if (item == null)
                return false;

            int hashCode = item.GetHashCode();
            int bucketIndex = HashHelpers.GetBucketIndex(hashCode, _buckets.Length);
            var bucket = _buckets[bucketIndex];

            if (bucket == null)
                return false;

            foreach (var element in bucket)
            {
                if (element == item)
                    return true;
            }
            return false;
        }

        public CustomHashSet Intersection(CustomHashSet other)
        {
            CustomHashSet result = new CustomHashSet();
            foreach (var bucket in _buckets)
            {
                if (bucket == null) continue;

                foreach (var item in bucket)
                {
                    if (other.Contains(item))
                    {
                        result.Add(item);
                    }
                }
            }
            return result;
        }

        public IEnumerator<string> GetEnumerator()
        {
            foreach (var bucket in _buckets)
            {
                if (bucket == null) continue;

                foreach (var item in bucket)
                {
                    yield return item;
                }
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
}
