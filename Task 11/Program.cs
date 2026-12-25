namespace Task_11
{
    internal class Program
    {
        #region Task 1
        static void GradeManager()
        {
            Console.WriteLine("===== Student Grade Manager =====");

            #region Question 1
            // Create the collection
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            #endregion

            #region Question 2
            // Print collection, Count, first and last
            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First: {grades[0]}, Last: {grades[grades.Count - 1]}");
            #endregion

            #region Question 3
            // Sort ascending, then print
            grades.Sort();
            Console.WriteLine("Sorted: " + string.Join(", ", grades));
            #endregion

            #region Question 4
            // First grade above 90
            int firstAbove90 = grades.Find(g => g > 90);
            Console.WriteLine($"First grade above 90: {firstAbove90}");
            #endregion

            #region Question 5
            // All fail grades (below 75)
            List<int> fail = grades.FindAll(g => g < 75);
            Console.WriteLine("Failing grades: " + string.Join(", ", fail));
            #endregion

            #region Question 6
            // Remove fail grades
            int removed = grades.RemoveAll(g => g < 75);
            Console.WriteLine($"Removed {removed} fail grades. Remaining: " + string.Join(", ", grades));
            #endregion

            #region Question 7
            // Any grade equals 100?
            Console.WriteLine($"Any grade equals 100? {grades.Exists(g => g == 100)}");
            #endregion

            #region Question 8
            // Convert each grade to "Grade: X"
            List<string> labels = grades.ConvertAll(g => $"Grade: {g}");
            Console.WriteLine("Labels: " + string.Join(" | ", labels));
            Console.WriteLine();
            #endregion
        }
        #endregion

        #region Task 2
        static void Leaderboard()
        {
            Console.WriteLine("===== Leaderboard =====");

            #region Question 1
            // Add entries
            SortedList<int, string> board = new SortedList<int, string>
            {
                { 500, "Ahmed" },
                { 200, "Sara" },
                { 800, "Ali" },
                { 350, "Mona" }
            };
            #endregion

            #region Question 2
            // Print all (automatically sorted by score)
            foreach (KeyValuePair<int, string> entry in board)
            {
                Console.WriteLine($"{entry.Key} = {entry.Value}");
            }
            #endregion

            #region Question 3
            // First key and first value
            Console.WriteLine($"\nFirst key: {board.Keys[0]}, First value: {board.Values[0]}");
            #endregion

            #region Question 4
            // Check if score 500 exists
            Console.WriteLine($"\nScore 500 exists? {board.ContainsKey(500)}\n");
            #endregion

            #region Question 5
            // Safely get the player with score 999 
            if (board.TryGetValue(999, out string player))
                Console.WriteLine($"Player with 999: {player}");
            else
                Console.WriteLine("No player with score 999");
            #endregion

            #region Question 6
            // Remove score 200 and print updated list
            board.Remove(200);
            Console.WriteLine("\nAfter removing 200:");
            foreach (KeyValuePair<int, string> entry in board)
                Console.WriteLine($"{entry.Key} = {entry.Value}");
            Console.WriteLine();
            #endregion
        }
        #endregion

        #region Task 3
        static void PhoneBook()
        {
            Console.WriteLine("===== Phone Book =====");

            #region Question 1
            // Create with 4 contacts
            Dictionary<string, string> book = new Dictionary<string, string>
            {
                { "Ahmed", "01063551909" },
                { "Sara",  "01085718383" },
                { "Naser",   "01084773648" },
                { "Ibrahim",  "01084221424" }
            };
            #endregion

            #region Question 2
            // Add a new contact using [] (adds, or updates if it already exists)
            book["Abdelrhman"] = "0100000005";
            Console.WriteLine("Added Abdelrhman using [] syntax");
            #endregion

            #region Question 3
            // Duplicate using .Add() -> throws ArgumentException
            try
            {
                book.Add("Ahmed", "01063551259");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Add() error: " + ex.Message);
            }
            #endregion

            #region Question 4
            // Duplicate using .TryAdd() -> returns false, no exception
            bool added = book.TryAdd("Ahmed", "01063551259");
            Console.WriteLine($"TryAdd succeeded? {added}");
            #endregion

            #region Question 5
            // Search for a contact that doesn't exist
            if (book.TryGetValue("Khaled", out string phone))
                Console.WriteLine($"Khaled: {phone}");
            else
                Console.WriteLine("Khaled was not found");
            #endregion

            #region Question 6
            // Get with fallback "Not Found"
            Console.WriteLine($"Khaled: {book.GetValueOrDefault("Khaled", "Not Found")}");
            #endregion

            #region Question 7
            // Print all Keys on one line, then all Values on another
            Console.WriteLine("Keys: " + string.Join(", ", book.Keys));
            Console.WriteLine("Values: " + string.Join(", ", book.Values));
            Console.WriteLine();
            #endregion
        }
        #endregion

        #region Task 4
        static void UniqueEmailValidator()
        {
            Console.WriteLine("===== Unique Email Validator =====");

            #region Question 1
            // Case-insensitive HashSet
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            #endregion

            #region Question 2
            // Add the emails
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");
            #endregion

            #region Question 3
            // Count
            Console.WriteLine($"Count: {emails.Count}");
            /* 
             * Why? 
             * Only 2 are stored because the comparer ignores case,
             * so AHMED@test.com equals ahmed@test.com
             * and Sara@Test.Com equals sara@test.com
             * A HashSet rejects duplicates. 
            */
            #endregion

            #region Question 4
            // Two sets
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };
            #endregion

            #region Question 5
            HashSet<int> union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine("UnionWith: " + string.Join(", ", union));

            HashSet<int> intersect = new HashSet<int>(setA);
            intersect.IntersectWith(setB);
            Console.WriteLine("IntersectWith: " + string.Join(", ", intersect));

            HashSet<int> except = new HashSet<int>(setA);
            except.ExceptWith(setB);
            Console.WriteLine("ExceptWith: " + string.Join(", ", except));
            #endregion

            #region Question 6
            // IsSubsetOf
            HashSet<int> small = new HashSet<int> { 1, 2 };
            Console.WriteLine($"Is {{1,2}} a subset of Set A? {small.IsSubsetOf(setA)}");
            Console.WriteLine();
            #endregion
        }
        #endregion

        #region Task 5
        static void PrintQueueSimulator()
        {
            Console.WriteLine("===== Print Queue Simulator =====");

            Queue<string> queue = new Queue<string>();
            queue.Enqueue("Report.pdf");
            queue.Enqueue("Invoice.pdf");
            queue.Enqueue("Letter.docx");
            queue.Enqueue("Resume.pdf");
            queue.Enqueue("Photo.jpg");

            #region Question 1
            // Contents and Count
            Console.WriteLine("Queue: " + string.Join(", ", queue));
            Console.WriteLine($"Count: {queue.Count}");
            #endregion

            #region Question 2
            // Peek (look at next without removing)
            Console.WriteLine($"Next to print: {queue.Peek()}");
            #endregion

            #region Question 3
            // Process the queue
            while (queue.Count > 0)
                Console.WriteLine($"Printing: {queue.Dequeue()}");
            #endregion

            #region Question 4
            // TryDequeue on the empty queue: returns false, and the out value is null (default)
            bool ok = queue.TryDequeue(out string doc);
            Console.WriteLine($"TryDequeue on empty queue : returned {ok}");
            Console.WriteLine();
            #endregion
        }
        #endregion

        #region Task 6
        static void BrowserHistory()
        {
            Console.WriteLine("===== Browser History =====");

            #region Question 1
            // Push 5 URLs
            Stack<string> browserHistory = new Stack<string>();
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");
            #endregion

            #region Question 2
            // Peek: current page (top of stack)
            Console.WriteLine($"Current page: {browserHistory.Peek()}");
            #endregion

            #region Question 3
            // Back 3 times using Pop
            for (int i = 0; i < 3; i++)
                Console.WriteLine($"Leaving: {browserHistory.Pop()}");
            #endregion

            #region Question 4
            // Current page after going back
            Console.WriteLine($"Current page: {browserHistory.Peek()}");
            #endregion

            #region Question 5
            // if we use TryPop on an empty stack: returns false, and the out value is null (default)
            while (browserHistory.Count > 0)
                browserHistory.Pop();

            bool ok = browserHistory.TryPop(out string page);
            Console.WriteLine($"TryPop on empty stack -> returned {ok}");
            #endregion
        }
        #endregion


        static void Main(string[] args)
        {
            GradeManager();
            Leaderboard();
            PhoneBook();
            UniqueEmailValidator();
            PrintQueueSimulator();
            BrowserHistory();
        }
    }
}
