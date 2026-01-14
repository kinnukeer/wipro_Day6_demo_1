using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Step1: Define a stack to hold integer values ex.  
//Step2: Push some values onto the stack
//Step3: Pop a value from the stack and display it
//Step4: Peek at the top value of the stack without removing it( All fucntinoality are provided by Stack class in System.Collections.Generic namespace)
//Step5: Check if the stack contains a specific value( Searching functionality)
//Step6: Display the current count of items in the stack(Using Count property of Stack class)
//Step7: Clear the stack of all items(Using Clear method of Stack class)
namespace Day6_demo_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // Step1: Define a stack to hold integer values
            Stack<int> stack = new Stack<int>();
            // Step2: Push some values onto the stack
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            Console.WriteLine("Stack after pushing values: " +string.Join(",",stack));
            // Step3: Pop a value from the stack and display it
            int poppedValue = stack.Pop();
            Console.WriteLine("Popped value: " + poppedValue);
            // Step4: Peek at the top value of the stack without removing it
            int topValue = stack.Peek();
            Console.WriteLine("Top value after peek: " + topValue);
            // Step5: Check if the stack contains a specific value
            bool contains20 = stack.Contains(20);
            Console.WriteLine("Stack contains 20: " + contains20);
            // Step6: Display the current count of items in the stack
            int count = stack.Count;
            Console.WriteLine("Current count of items in the stack: " + count);
            //Step7: Clear the stack of all items
            stack.Clear();
            Console.WriteLine("Stack cleared. Current count: " + stack.Count);

            // non- generic stack
            Stack nonGenericStack = new Stack();
            nonGenericStack.Push(100);
            nonGenericStack.Push("Hello");
            Console.WriteLine("Non-generic stack contents:");
            foreach (var item in nonGenericStack)
            {
                Console.WriteLine(item);
            }
            // Popping items from non-generic stack
            Console.WriteLine("Popping items from non-generic stack:");
            while (nonGenericStack.Count > 0)
            {
                Console.WriteLine(nonGenericStack.Pop());

            }
            // peek functionality
            nonGenericStack.Push(500);
            nonGenericStack.Push("World");
            Console.WriteLine("Top item using Peek: " + nonGenericStack.Peek());
            
        }
    }
}
