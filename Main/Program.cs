using System;
using static System.Console;
using class_Definition;

class Program
{
    static void Main(string[] args)
    {
        Client client1 = new("Bob");
        Client client2 = new("Sam");

        client1.OpenNewAccount("T-bank");
        client2.OpenNewAccount("OZON-bank");

        client1.OpenNewAccount("SBER-bank");
        client2.OpenNewAccount("VTB-bank");

        client1.ShowAmount("T-bank");
        client1.ShowAmount("SBER-bank");
        client2.ShowAmount("OZON-bank");
        client2.ShowAmount("VTB-bank");

        client1["T-bank"].Deposit(1500);
        client2["OZON-bank"].Deposit(2000);
        client1.Transfer(500, "T-bank", "SBER-bank");
        client2.Transfer(2000, "OZON-bank", "VTB-bank");
    
        client1.ShowAmount("T-bank");
        client1.ShowAmount("SBER-bank");
        client2.ShowAmount("OZON-bank");
        client2.ShowAmount("VTB-bank");
    }
}