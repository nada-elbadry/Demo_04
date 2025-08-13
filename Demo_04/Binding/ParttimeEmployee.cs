using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_04.Binding
{
    internal class ParttimeEmployee : Employee
    {
        #region Properties
        public int CountOfHours { get; set; }

        public decimal HourRate { get; set; }
        #endregion

        #region Constructor

        public ParttimeEmployee(int id, string name, int age,int countOfHours,decimal hourRate):base 

        {
            Id=id;
            Name=name;
            Age=age;
            HourRate=hourRate;
            CountOfHours=countOfHours;
        }
        #endregion

        #region Methods

        public override void GetEmployeeData()
        {
            base.GetEmployeeData();
            Console.WriteLine($"Hour Rate = {HourRate:c} , Count Of Hours = {CountOfHours}");
        }


        public new void GetEmployeeType()
        {
            Console.WriteLine("I am Part Time Employee");
        }
        #endregion
    }
}
