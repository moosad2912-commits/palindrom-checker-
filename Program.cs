using System.Runtime.InteropServices.Marshalling;

namespace ConsoleApp17
{
    using System;
    using System.Linq;
        
    internal class Program
    {
        static void Main(string[] args)  
            


        {
            while (true)
            {
                Console.Write("Please enter a word to check is it palindrom or not :");
                string word =  Console.ReadLine();
                // it is okay about the capital or small letters ;
                word = word.ToLower();
                // if the user enter this word "exit " the compiler will break the program;
                if (word == "exit")
                    break;
                // Remove all kinds of WhiteSpaces ;
                word=string.Concat(word.Where(m => !char.IsWhiteSpace(m)));
                bool ispalindrome = false;
                int i;
                // loop to check 
                for ( i = 0; i < word.Length / 2; i++)
                {
                    if (word[i] != word[word.Length - i - 1])
                    break;
                    
                }
                if (i == word.Length / 2)
                    ispalindrome = true;
                // print the word after checking is it true or false ;
                Console.WriteLine($"ISpalindrom = {ispalindrome}");
            }
        }
    }
}
