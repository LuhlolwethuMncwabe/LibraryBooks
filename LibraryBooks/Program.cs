using System;


public class Program
{
    public static void Main()
    {
        List<Books> books = new List<Books>
        {
            new Books("Atomic Habits", "James Clear", 2018),
            new Books("Project Hail Mary", "Andy Weir", 2021),
            new Books("The Midnight Library", "Matt Haig", 2020),
            new Books("Tomorrow, and Tomorrow, and Tomorrow", "Gabrielle Zevin", 2022),
            new Books("Fourth Wing", "Rebecca Yarros", 2023),
            new Books("Educated", "Tara Westover", 2018),
            new Books("Lessons in Chemistry", "Bonnie Garmus", 2022)
        };

        // LINQ query - books published after 2020, ordered by year
        var recentBooks = from b in books
                          where b.YearPublished > 2020
                          orderby b.YearPublished
                          select b;

        Console.WriteLine("Books Published After 2020:");
        foreach (var b in recentBooks)
        {
            Console.WriteLine($"Title: {b.Title}");
            Console.WriteLine($"Author: {b.Author}");
            Console.WriteLine($"Year: {b.YearPublished}");
            Console.WriteLine();
        }
    }
}
