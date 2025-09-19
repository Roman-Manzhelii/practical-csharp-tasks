using System;
using System.Numerics;

namespace Week1
{
    internal class Program
    {
        static void GuessNumber()
        {
            const int numberToGuess = 27;

            int numberOfTries = 0;

            int? lastEnteredNumber = null;
            int enteredNumber;

            Console.WriteLine("Guess the number!");

            do
            {
                Console.Write("Enter your guess: ");
                enteredNumber = int.Parse(Console.ReadLine());

                if (lastEnteredNumber == null || enteredNumber != lastEnteredNumber)
                {
                    numberOfTries++;
                    lastEnteredNumber = enteredNumber;
                }

                if (enteredNumber > numberToGuess)
                    Console.WriteLine("Too large");
                else if (enteredNumber < numberToGuess)
                    Console.WriteLine("Too small");

            } while (enteredNumber != numberToGuess);

            Console.WriteLine($"Correct! Tries needed: {numberOfTries}");
        }

        static bool IsPrimeNumber(int number)
        {
            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

        static int FactorialNumber(int number, int res = 1)
        {

            if (number <= 1)
                return res;

            res *= number;
            return FactorialNumber(number - 1, res);

        }

        static List<int> SumOfEvenAndProductOfOdd(List<int> listOfNumbers)
        {
            int sumOfEven = 0;
            int productOfOdd = 1;

            foreach (int number in listOfNumbers)
            {
                if (number % 2 == 0)
                {
                    sumOfEven += number;
                } else
                {
                    productOfOdd *= number;
                }
            }

            return [ sumOfEven, productOfOdd ];
        }

        static bool IsFiveDigitNumberPalindrome(int number)
        {
            if (number < 10000 || number > 99999) return false;

            int d1 = number / 10000;
            int d2 = (number / 1000) % 10;
            int d4 = (number / 10) % 10;
            int d5 = number % 10;

            return d1 == d5 && d2 == d4;
        }

        static bool IsValidTriangle(double a, double b, double c)
        {
            if (a + b > c && a + c > b && b + c > a)
                return true;
            return false;
        }

        static double CalculateAverageBefore9999(string input)
        {
            string[] res = input.Split(' ');
            int sum = 0;
            int count = 0;

            foreach (string s in res) {
                if(s == "9999")
                    break;
                count++;
                sum += int.Parse(s);
            }

            return sum / count;
        }


        static void Main(string[] args)
        {
            //1 -> GuessNumber();
            //2 -> Console.WriteLine("Is Prime Number: " + IsPrimeNumber(80));
            //3 -> Console.WriteLine("Factorial of 4: " + FactorialNumber(4));

            //4 -> var result = SumOfEvenAndProductOfOdd(new List<int> { 1, 2, 3, 4, 8, 9, 11 });
            //     Console.WriteLine($"Sum of Even: {result[0]}");
            //     Console.WriteLine($"Product of Odd: {result[1]}");

            //5 -> Console.WriteLine("is five digit number palindrome: " + IsFiveDigitNumberPalindrome(12345));
            //6 -> Console.WriteLine("Does it a valid triangle: " + IsValidTriangle(9, 12, 15));
            Console.WriteLine("Avarage before 9999: " + CalculateAverageBefore9999("10 8 11 7 94 9999 123"));
        }

    }
}