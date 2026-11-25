using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matematyka.Core
{
    public class test_jan
    {
        public bool CzyJestParzysta(int liczba)
        {
            return liczba % 2 == 0;
        }

        public string CzyJestDodatnia(int liczba)
        {
            if (liczba > 0)
            {
                return "Liczba jest dodatnia.";
            }
            else if (liczba < 0)
            {
                return "Liczba jest ujemna.";
            }
            else
            {
                return "Liczba jest równa zero.";
            }
        }
    }
}
