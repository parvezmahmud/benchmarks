using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Benchmarks
{
    public class BenchmarkConditions
    {
        [Benchmark]
        public void IfElif()
        {
            List<int> _nums = new List<int>();
            List<string> _msg = new List<string>();
            for (int i = 0; i < 100000; i++) {
                _nums.Add(i);
            }
            foreach (int i in _nums)
            {
                if (i % 3==0)
                {
                    _msg.Add($"{i}: Fizz");
                }else if(i % 5 == 0)
                {
                    _msg.Add($"{i}: Buzz");
                }
                else if(i % 3 ==0 && i % 5 == 0)
                {
                    _msg.Add($"{i}: FizzBuzz");
                }
                else
                {

                }
            }
        }

        [Benchmark]
        public void IfIfIf()
        {
            List<int> _nums = new List<int>();
            List<string> _msg = new List<string>();
            for (int i = 0; i < 100000; i++)
            {
                _nums.Add(i);
            }
            foreach (int i in _nums)
            {
                if (i % 3 == 0)
                {
                    _msg.Add($"{i}: Fizz");
                }
                if (i % 5 == 0)
                {
                    _msg.Add($"{i}: Buzz");
                }
                if(i % 3 == 0 && i % 5 == 0)
                {
                    _msg.Add($"{i}: FizzBuzz"); 
                }
            }
        }
    }
}
