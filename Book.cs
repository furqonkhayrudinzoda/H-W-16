using System;
namespace HW_16;
public class Book:AbstractBook, IReadable, IBorrowable
{
 public void Borrow()
    {
        System.Console.WriteLine("The book is in the rent");
    }
    public void Read()
    {
        System.Console.WriteLine("The book is reading");
    }
    public void ReturnBook()
    {
        System.Console.WriteLine("The book is returned");
    }
}
