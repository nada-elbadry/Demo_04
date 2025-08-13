using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_04.Overriding
{
    internal class TypeB:TypeA
    {
        #region Properties 
        public int B { get; set; }
        #endregion

        #region Constructor

        public TypeB(int a ,int b):base(a)//constructor chaining
        {
            A = a; 
            B = b;
        }
        #endregion

        #region Methods
        //Using "New" To Hidding Inherited Member TypeA.MyFun01()[New Version -Masking]
        new public void MyFun01()
        {
            Console.WriteLine("This Is MyFun01 Dervied and  i am child");
        }
        //Using keyword "Override" to override inherited member TypeA.MyFun02()
        //TypeA.MyFun02() must be Marked as virtual method  and non-private in its first apperance
        //Dynamic Polymorphism [Run-Time]->Calling Function Based On Object Type
        public override void MyFun02()
        {
            Console.WriteLine($"This is MyFun02 from dervied TypeB:{A},B={B}");
        }

        #endregion
    }
}
