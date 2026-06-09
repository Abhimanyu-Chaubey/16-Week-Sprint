using System.Text;

namespace BasicFundamental
{
    // VALUE TYPE (Stack)
    public struct MyValueType {
        public int Number;
    }

    // REFERENCE TYPE (Heap)
    public class MyReferenceType {
        public int Number;
    }

    public class BasicFundamental
    {
        public static void Main(string[] args)
        {
            
            MyValueType val1 = new MyValueType { Number = 10 };
            MyValueType val2 = val1; 
            val2.Number = 99;
            Console.WriteLine($"Value Type Original: {val1.Number}"); 

            // Reference Type Test
            MyReferenceType ref1 = new MyReferenceType { Number = 10 };
            MyReferenceType ref2 = ref1; 
            ref2.Number = 99;
            Console.WriteLine($"Reference Type Original: {ref1.Number}"); 


            int myInt = 42;
            object boxedInt = myInt;       
            int unboxedInt = (int)boxedInt; 


            int r = 7;
            double v = r;            
            double crtV = 3.14;
            int piv = (int)crtV;     
            string str = "Hello World!";
            string a = "";
            StringBuilder sb = new StringBuilder();
            
            foreach(char s in str) { a += s; }
            foreach(char s in str) { sb.Append(s); }

            Console.WriteLine(a);
            Console.WriteLine(sb.ToString());
        }
    }
}