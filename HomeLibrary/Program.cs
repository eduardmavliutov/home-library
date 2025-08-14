Console.WriteLine("Enter a book name:");
string? book = Console.ReadLine();
// string book = "Harry Potter and the chamber of secrets";

Console.WriteLine("Enter its author:");
string? author = Console.ReadLine();
// string author = "Joanne Rowling";

Console.WriteLine("Year the book was published in is:");
int year;
string? yearInput = Console.ReadLine();
int.TryParse(yearInput, out year);
// int year = 1998;

Console.WriteLine("Book's ISBN:");
string? isbn = Console.ReadLine();
// string isbn = "342-3234-32";

Console.WriteLine("Well done, here's the book:");
Console.WriteLine($"Book: {book}");
Console.WriteLine($"Author: {author}");
Console.WriteLine($"Year: {year}");
Console.WriteLine($"ISBN: {isbn}");