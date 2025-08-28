void addBook()
{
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
}

void showMenu()
{
  string[] menu = ["Add a book", "Show a book", "Exit"];

  Console.WriteLine("Hello! What would you like to do?");
  for (int index = 0; index < menu.Length; index++)
  {
    Console.WriteLine($"{index + 1}: {menu[index]}");
  }
  Console.Write("Please, enter the number of the option: ");


  bool isValidNumber;
  do
  {
    string? action = Console.ReadLine();
    isValidNumber = int.TryParse(action, out int optionNumber);

    if (isValidNumber)
    {
      switch (optionNumber)
      {
        case 1:
          Console.WriteLine("Let's add a new book!");
          addBook();
          break;
        case 2:
          Console.WriteLine("This feature will be ready soon.");
          break;
        case 3:
          Console.WriteLine("Exitting..");
          break;
        default:
          isValidNumber = false;
          break;
      }
    }

    if (!isValidNumber)
    {
      Console.Write("Please, enter a valid number: ");
    }
  } while (!isValidNumber);
}

showMenu();