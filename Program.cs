
using System.Security;

int Points = 0;

Console.WriteLine("What is the real name of Hunter x Hunter, A. Hantā Hantā B. Kureimoa Kureimoa C. Kôkyô Kôkyô");
string Fanswer1 = Console.ReadLine().ToLower();
while (Fanswer1 != "a" & Fanswer1 != "b" & Fanswer1 != "c")
{
    Console.WriteLine("What is the real name of Hunter x Hunter, A. Hantā Hantā B. Kureimoa Kureimoa C. Kôkyô Kôkyô");
  Fanswer1 = Console.ReadLine();
}
if (Fanswer1 == "a")
{
    Points++;
}
else
{
    Console.WriteLine("LOUD incorrect buzzer sound!");
}
Console.WriteLine("Which is the Longest manga A. Golgo 13 B. Hajime no ippo C. One piece");
string Fanswer2 = Console.ReadLine().ToLower();
while (Fanswer2 != "a" & Fanswer2 != "b" & Fanswer2 != "c")
{
    Console.WriteLine("Which is the Longest manga A. Golgo 13 B. Hajime no ippo C. One piece");
  Fanswer2 = Console.ReadLine();
}
if (Fanswer2 == "a")
{
    Points++;
}
else
{
    Console.WriteLine("LOUD incorrect buzzer sound!");
}
Console.WriteLine("How many Villains did the Stardust Crusaders encounter during JOJO pt.3? A. 20 B. 15 C. 27");
String Fanswer3 = Console.ReadLine().ToLower();
while (Fanswer3 != "a" & Fanswer3 != "b" & Fanswer3!= "c")
{
    Console.WriteLine("How many Villains did the Stardust Crusaders encounter during JOJO pt.3? A. 20 B. 15 C. 27");
  Fanswer3 = Console.ReadLine();
}
if (Fanswer3 == "c")
{
    Points++;
}
else
{
    Console.WriteLine("LOUD incorrect buzzer sound!");
}


if (Points == 0)
{
    Console.WriteLine("you got " + Points + " points, you actually suck");
    Console.ReadLine();
}
if (Points == 1)
{
    Console.WriteLine("you got " + Points + " point atleast its not 0");
    Console.ReadLine();
}
if (Points == 2)
{
    Console.WriteLine("you got " +Points + " points thats actually okay you know a little" );
    Console.ReadLine();
}
if (Points == 3)
{
    Console.WriteLine("Wow you got " +Points + " points thats really suprising you know your shit" );
    Console.ReadLine();
}

// if (points == "3")
// {
//     Console.WriteLine("Wow u know your shit :)");
// }

// if (points == "2")
// {
//     Console.WriteLine("hmm you kinda know what your talking about");
// }

// if (points == "1")
// {
//     Console.WriteLine("uhhh like good job i guess?");
// }

// if (points == "0")
// {
//     Console.WriteLine("you know nothing bro :/");
// }
// Console.ReadLine();

// // int test = 5 / 2;

// // Console.WriteLine(test); kommer inte ge decimaler så istället för 2.5 får man 2 eftersom den tar bara bort allt till höger om decimalen.

// // int test = 20 % 3; kommer ge 2, eftersom 3 kan bara gå up till 18 innan det går över 20 och då är det 2 kvar innan 20.



// List<string> questions = [""];