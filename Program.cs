namespace op_homework_linked_list;

public class Program
{
    
    static void Main()
    {
        var d = Console.Out;
        var simpleList = new SimpleList();
        var myList = new MyLinkedList<string>();
        var res1 = Test(simpleList);
        var res2 = Test(myList);
        Console.SetOut(d);
        if (res1 == res2)
        {
            Console.WriteLine("The lists are the same");
        }
        else
        {
            
            Console.WriteLine(res1);
            Console.WriteLine("_____________");
            Console.WriteLine(res2);
        }
        var l = new MyLinkedList<int>();
        TestSort(l);
        
        var l2 = new MyLinkedList<string>();
        TestCopy(l2);
    }

    public static void TestSort(MyLinkedList<int> list)
    {
        list.Add(4);
        list.Add(5);
        list.Add(16);
        list.Add(8);
        list.Add(1);
        list.Add(12);
        list.Add(4);
        list.Add(-10);
        list.PrintContents();
        list.Sort(Comparer<int>.Default);
        list.PrintContents();
    }

    public static void TestCopy(MyLinkedList<string> list)
    {
        list.Add("one");
        list.Add("two");
        list.Add("three");
        list.Add("four");
        list.Add("five");
        list.Add("six");
        MyLinkedList<string> newList = list.Clone() as MyLinkedList<string>;
        newList.Insert(0, "one");
        list.PrintContents();
        newList.PrintContents();
    }
    
    public static string Test(SimpleList list)
    {
        using (var sw = new StringWriter())
        {
            Console.SetOut(sw);
            // Populate the List.
            Console.WriteLine("Populate the List");
            list.Add("one");
            list.Add("two");
            list.Add("three");
            list.Add("four");
            list.Add("five");
            list.Add("six");
            list.Add("seven");
            list.Add("eight");
            list.PrintContents();
            Console.WriteLine();

            // Remove elements from the list.
            Console.WriteLine("Remove elements from the list");
            list.Remove("six");
            list.Remove("eight");
            list.PrintContents();
            Console.WriteLine();

            // Add an element to the end of the list.
            Console.WriteLine("Add an element to the end of the list");
            list.Add("nine");
            list.PrintContents();
            Console.WriteLine();

            // Insert an element into the middle of the list.
            Console.WriteLine("Insert an element into the middle of the list");
            list.Insert(4, "number");
            list.PrintContents();
            Console.WriteLine();

            // Check for specific elements in the list.
            Console.WriteLine("Check for specific elements in the list");
            Console.WriteLine($"List contains \"three\": {list.Contains("three")}");
            Console.WriteLine($"List contains \"ten\": {list.Contains("ten")}");
            list.PrintContents();
            return sw.ToString();
        }
    }
    
    public static string Test(MyLinkedList<string> list)
    {
        using (var sw = new StringWriter())
        {
            Console.SetOut(sw);
            // Populate the List.
            Console.WriteLine("Populate the List");
            list.Add("one");
            list.Add("two");
            list.Add("three");
            list.Add("four");
            list.Add("five");
            list.Add("six");
            list.Add("seven");
            list.Add("eight");
            list.PrintContents();
            Console.WriteLine();

            // Remove elements from the list.
            Console.WriteLine("Remove elements from the list");
            list.Remove("six");
            list.Remove("eight");
            list.PrintContents();
            Console.WriteLine();

            // Add an element to the end of the list.
            Console.WriteLine("Add an element to the end of the list");
            list.Add("nine");
            list.PrintContents();
            Console.WriteLine();

            // Insert an element into the middle of the list.
            Console.WriteLine("Insert an element into the middle of the list");
            list.Insert(4, "number");
            list.PrintContents();
            Console.WriteLine();

            // Check for specific elements in the list.
            Console.WriteLine("Check for specific elements in the list");
            Console.WriteLine($"List contains \"three\": {list.Contains("three")}");
            Console.WriteLine($"List contains \"ten\": {list.Contains("ten")}");
            list.PrintContents();
            return sw.ToString();
        }
    }
}