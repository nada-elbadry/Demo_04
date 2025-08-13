using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Demo_04.Overloading
{
    // Example: 2 + 5i (Complex Number Representation)
    internal class Complex
    {
        #region Properties
        public int Real { get; set; } // Real part of the complex number
        public int Img { get; set; }  // Imaginary part of the complex number
        #endregion

        #region Methods
        public override string ToString()
        {
            // String representation of the complex number
            return $"Real : {Real} + Img : {Img}i";
        }
        #endregion

        #region Operators Overloading
        // Overloading the '+' operator for adding two Complex numbers
        //public static Complex operator +(Complex left, Complex right)
        //{
        //    // Create a new Complex object to store the result
        //    Complex Result = new Complex();

        //    // Add the real parts together
        //    Result.Real = left.Real + right.Real;

        //    // Add the imaginary parts together
        //    Result.Img = left.Img + right.Img;

        //    // Return the resulting complex number
        //    return Result;
        //}

        #endregion

        #region OPERATOR OVERLOADING
        public static Complex operator +(Complex left, Complex right)
        {
            return new Complex()
            {
                Real = (left?.Real ?? 0) + (right?.Real ?? 0),
                //Operator '+' Get Evaluated Before The Null Coalescing Operator '??'
                Img = left?.Img ?? 0 + right?.Img ?? 0
            };
        }

        public static Complex operator -(Complex left, Complex right)
        {
            return new Complex()
            {
                Real = (left?.Real ?? 0) - (right?.Real ?? 0),
                Img = (left?.Img ?? 0) - (right?.Img ?? 0)
            };
        }

        public static Complex operator ++(Complex c)
        {
            //return new Complex()
            //{

            //    Real = (c?.Real ?? 0) + 1,
            //    Img = (c?.Img ?? 0)
            //};
            if( c is not null)
            {
                return new Complex()
                {

                    Real = (c?.Real ?? 0) + 1,
                    Img = (c?.Img ?? 0)
                };
            }
            else
            {
                return new Complex();
            }

        }

        public static Complex operator --(Complex c)
        {
            //return new Complex()
            //{

            //    Real = (c?.Real ?? 0) - 1,
            //    Img = (c?.Img ?? 0)
            //};
            if (c is not null)
            {
                return new Complex()
                {

                    Real = (c?.Real ?? 0) - 1,
                    Img = (c?.Img ?? 0)
                };
            }
            else
            {
                return new Complex();
            }

        }

        public static bool  operator > (Complex left , Complex right)
        {
            //Left.Real>right.Real=>True
            //Left.Real<right.Real=>False
            //Left.Real == right.real=>
            //Left.Img> right.Img=>true
            //Left.Img < right.Img=>false
            if(left?.Real==right?.Real)
                return left?.Img>right?.Img;
            else
                return left?.Real>right?.Real;
        }

        public static bool operator <(Complex left, Complex right)
        {
            //Left.Real>right.Real=>True
            //Left.Real<right.Real=>False
            //Left.Real == right.real=>
            //Left.Img> right.Img=>true
            //Left.Img < right.Img=>false
            if (left?.Real == right?.Real)
                return left?.Img <right?.Img;
            else
                return left?.Real < right?.Real;
        }

        #region Casting Operators Overloading

        public static explicit operator int(Complex c)
        { 
        
        return c?.Real??0;
        }
        public static implicit operator string (Complex c)
        {
            //return c.ToString()??string.Empty;

            //if (c is not null)
            //    return $"{c.Real}+{c.Img}i";
            //else
            //    // return $"{c.Real}+{c.Img} ";
            //    return c.ToString();
        }
        #endregion

        #endregion
    }
}
//مش عارفه ليه هنا ظهر ايرور
/*
 Real = left.Real + right.Real,
Img = left.Img + right.Img
*/
