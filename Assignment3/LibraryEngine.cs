using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assignment3.Program;

namespace Assignment3
{
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> BList, BookDelegate fPtr)
        {
            foreach (Book B in BList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }

}
