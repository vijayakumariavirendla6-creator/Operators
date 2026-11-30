// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
//True && True = True
//True && False = false
//False && False = false
//-----------------------------
//Ture || True = True
//True || False = True
//False || False = false
//--------------------------------
//!True = False
//!False = True

bool a = true;
bool b = false, results;
results = a && b;
Console.WriteLine("AND Operator: " +  results);
results = a || b;
Console.WriteLine("OR Operator: " +  results);
results = !a;
Console.WriteLine("Not operator: " +  results);
Console.ReadLine();

