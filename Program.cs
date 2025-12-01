// See https://aka.ms/new-console-template for more information

// Лабораторная работа номер 2 
using System;
using System.Threading;

// Задание 1

Console.WriteLine("Hello, Jerry");


// Задание 2

void PrintABC()
{
    Console.WriteLine("A");
    Console.WriteLine("B");
    Console.WriteLine("C");
}

for (int i = 0; i < 3; i++)
{
    PrintABC();
    Thread.Sleep(500); // 0.5 секунды пауза
}

// Задание 3

void A()
{
    Console.WriteLine("Start A");
    B();  
    C();  
    Console.WriteLine("End A");
}

void B()
{
    Console.WriteLine("I am B");
}

void C()
{
    Console.WriteLine("I am C");
}

// Вызов A несколько раз
A();
A();

// Чтобы консоль не закрывалась мгновенно при запуске exe
Console.ReadKey();
