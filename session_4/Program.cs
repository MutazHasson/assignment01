// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello,\nWorld!"); // \n new line
//Console.WriteLine("Hello\t World"); // \t space

//// If condition  
//Console.WriteLine("Give me me number");
////int num_1 = Convert.ToInt32(Console.ReadLine());
//int num_1 = 23;
//if (num_1 == 10)
//{
//    Console.WriteLine("Num_1 is 10");
//}
//else
//{
//    Console.WriteLine("num_1 is not 10");
//}

//  Greater than or egual >= operator
//if (num_1 >= 10)
//{
//    Console.WriteLine("Num_1 is greater than or egual 10");
//}
//else
//{
//    Console.WriteLine("num_1 is less than 10");
//}


////String toLower
//Console.WriteLine("Write your favorite Color");
//String favoriteColor = Console.ReadLine();
//favoriteColor.ToLower();

//if (favoriteColor == "blue")
//{
//    Console.WriteLine("My favorite Color is Blue");
//} 
// ! Not
// != Not 
// we can use or || and AND & 
//else if  (favoriteColor == "red" || favoriteColor == "yellow")
//{
//    Console.WriteLine("My favorite Colors  are Red and Yellow");
//}
//else if (favoriteColor == "green")
//{
//    Console.WriteLine("My favorite Color is Green");
//}
//else
//{
//    Console.WriteLine("Color is not found");
//}


// Calculator
//Console.WriteLine("Enter a first number");


// Looping
//for (int i = 0; i < 30; i += 5)
//{
//    Console.WriteLine($"Iteration {i}");
//}


// another way
//for (int i = 1; i < 100; i += 2)
//{
//    /// 
//    Console.WriteLine($"Iteration {i}");
//}



// Session 5
// While statement Example
//int counter = 1;
//while (counter < 10)
//{
//    Console.WriteLine($"counter is at: {counter}");
//    counter += 2;
// }

//// Do While Statement Example
//int doCounter = 1;
//do
//{
//    Console.WriteLine();
//} while (doCounter < 10);




// Array (Fix size) array besser in term of search, size 
int[] numbers = [ 2, 3, 5, 6, 77, 10];



// List (dynimic size)
List<int> list_1 = new List<int>() {1, 3, 4, 5 };
list_1.Add(64); // add value to list
//list_1.Remove(64);
//Console.WriteLine(list_1);


// foreach 
foreach  (int item in list_1)
{
    Console.WriteLine(item);
}