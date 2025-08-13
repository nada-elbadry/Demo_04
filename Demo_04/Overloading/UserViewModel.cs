using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_04.Overloading
{
    //ViewModel : is a class that represent data that will be  render in view [HTML]
    internal class UserViewModel
    {
        #region Properties
        public int Id { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public string? Email { get; set; }
        #endregion

        public static explicit operator UserViewModel(User user)
        {
            string[]? names = user?.FullName?.Split(" ");
            return new UserViewModel()
            {
                Id = user?.Id ?? 0,
                Email = user?.Email,
                FirstName = names?[0],
                LastName = names?.Length > 1 ? names?[1]:null,

            };

        }


    }
}
