using System;

Console.WriteLine("Enter dividend:");
var dividend = Single.Parse(Console.ReadLine());

Console.WriteLine("Enter divisor:");
var divisor  = Single.Parse(Console.ReadLine());

var remainder= dividend % divisor;

if  (remainder == 0)
   Console.WriteLine("the variables are Multiples: " + remainder);

else if (remainder != 0)
      Console.WriteLine("the variables are NOT Multiples: ");
