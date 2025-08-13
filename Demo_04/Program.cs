using Demo_04.Binding;
using Demo_04.Overloading;
using Demo_04.Overriding;
using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using Complex = Demo_04.Overloading.Complex;

internal class Program
{
    #region Methods_Overloading
    // Example of Method Overloading (same method name but different parameters)

    // Method with two double parameters
    static double SumNumbers(double x, double y)
    {
        return x + y;
    }

    // Method with two int parameters
    static int SumNumbers(int x, int y)
    {
        return x + y;
    }

    // Method with three int parameters
    static int SumNumbers(int x, int y, int z)
    {
        return x + y + z;
    }

    // Method with int and double parameters
    static double SumNumbers(int x, double y)
    {
        return x + y;
    }

    // ❌ You cannot overload a method by only changing the return type
    #endregion

    #region Binding

    //public static void  ProccessEmployee(FullTimeEmployee employee)//FullTimeEmployee employee=(10,"Nada",21,20000)  Object from FullTimeEmployee
    //{
    //    if(employee is not null)
    //    {
    //        employee.GetEmployeeType();
    //        employee.GetEmployeeData();
    //    }
    //}

    //Is Not Overloading

    //public static void ProccessEmployee(ParttimeEmployee employee)//FullTimeEmployee employee=(10,"Nada",21,20000)  Object from FullTimeEmployee
    //{
    //    if (employee is not null)
    //    {
    //        employee.GetEmployeeType();//Static Polymarphism [Resolve Function Compilation Time [Reference Type]
    //        employee.GetEmployeeData();//Dynamic Polymarphism[Resolve Function RunTime]Based on [Object Type]
    //    }
    //}

    public static void ProccessEmployee(Employee employee)//Binding
    {
        if (employee is not null)
        {
            employee.GetEmployeeType();//Static Binding [Resolve Function Compilation Time [Reference Type]
            employee.GetEmployeeData();//Dynamic Binding[Resolve Function RunTime]Based on [Object Type]
        }
    } 
    #endregion
    static void Main(string[] args)
    {
        #region Overloading
        #region Method Overloading

        int a = 10;
        int b = 20;
        int c = 30;

        // Calling method with 2 int parameters
        int Result = SumNumbers(a, b);
        Console.WriteLine(Result); // Output: 30

        // Calling method with 3 int parameters
        Result = SumNumbers(a, b, c);
        Console.WriteLine(Result); // Output: 60

        // Calling method with named arguments (int, double)
        SumNumbers(y: 2.2, x: 10);

        // Calling method with 2 double parameters
        SumNumbers(y: 2.2, x: 1.2);

        #endregion

        #region Operators Overloading
        // You can overload most operators like +, -, *, /, ==, &&, ||, etc.
        // You must define the operator method inside the class where you want the operator to apply
        // The operator method must be static and has a fixed signature
        #region Binary Operators
        // Example:
        // public static ClassName operator +(ClassName a, ClassName b)
        // {
        //     return new ClassName(...);
        // }
        //Complex C1 = new Complex()
        //{
        //    Real = 10,
        //    Img = 5
        //};
        //Console.WriteLine($"C1 ={C1}");

        //Complex C2 = new Complex()
        //{
        //    Real = 6,
        //    Img = 2
        //};
        //Console.WriteLine($"C2 ={C2}");

        //Complex? C3 = default;
        //C3 = C2 + C1; 
        //C3=C1-C2;
        //C3+=C1;
        Console.WriteLine("=======================");
        //Console.WriteLine($"C3 ={C3}");
        #endregion

        #region Unary Operators
        //C3 = ++C1;
        // Console.WriteLine("After prefix C3 = ++C1");
        //Console.WriteLine($"C1={C1}");
        //Console.WriteLine($"C3={C3}");

        //C3 = C1++;
        // Console.WriteLine("After post C3 = C1++");
        //Console.WriteLine($"C1={C1}");
        //Console.WriteLine($"C3={C3}");
        #endregion

        #region Relational Operators
        // if ( C1 > C2 )
        //Console.WriteLine("C1>C2");
        //else of (C1<C2)
        //Console.WriteLine("C2 >C1");
        //else
        //{
        //Console.WriteLine("C1 Equals C2");
        //}
        //string message = C1 > C2 ? "C1>C2":"C2>C1; 
        #endregion
        #endregion

        #region Casting Operators Overloading

        Complex C1 = new Complex() { Real=10,Img=5};

        int X =(int)C1;//Casting operator

        //string str = C1;
        //str=(string)C1
        //Explicit more recomended 
        #endregion

        User userObj = new User()
        {

            Id = 10,
            FullName = "Nada Elbadry",
            Email = "nadaelbadry1012@gmail.com",
            Password = "P@ss0rd",
            SecurityStamp = Guid.NewGuid(),

        };

        #region UserDefined Casting Operator Overloading
        UserViewModel userViewModel = new UserViewModel();
        //(UserViewModel)=>Castion Operator
        //No Compiler Error Will Happen
        //Will Throw Exception in Runtime Invalid Casting

        //Manual Mapping
        //Model=> ViewModel
        //ViewModel=> Model 
        #endregion
        #endregion


        #region Overriding 
        #region Examble 01
        TypeA typeAObj = new TypeA(1);
        typeAObj.A = 10;
        typeAObj.MyFun01();
        typeAObj.MyFun02();

        TypeB typeBObj = new TypeB(1, 2);
        typeBObj.A = 20;
        typeBObj.B = 30;
        typeBObj.MyFun01();//Static Polymorphism [Compile-Time]->Calling Function Based On Reference Type 
        typeBObj.MyFun02();//Dynamic Polymorphism [Run-Time]->Calling Function Based On Object Type 
        #endregion

        #region Examble 02
        // TypeA refBase = new TypeB(1, 2);
        //Reference Can Refer To An Object From TypeA Or Any Inherit  From  any TypeA
        //Binding: reference from base refer to an  object from child 
        // refBase.A = 20;
        //  refBase.B = 30;//invalid
        //  refBase.MyFun01();//Static Polymorphism-Static Binding - Early Binding
        //Compilation Time 
        //MyFun01() Method Non Virtual , Overrided using "new"
        //Resolve At Compile Time Based On Refrence Type

        //refBase.MyFun02();//Dynamic Polymorphism - Dynamic Binding - Late Binding -Run Time Binding
        //RunTime 
        //MyFun02() Meyhod Virtual Overrided Using "Override"
        //Resolve At RunTime Based On Object Type 

        FullTimeEmployee fullTimeEmployeeObj = new FullTimeEmployee(10,"Nada",21,20000);

        ProccessEmployee(fullTimeEmployeeObj);

        ParttimeEmployee ParttimeEmployeeobj = new ParttimeEmployee(11, "Mona", 30, 100, 250);
        ProccessEmployee(ParttimeEmployeeobj);

        #endregion
        #endregion
    }
}
