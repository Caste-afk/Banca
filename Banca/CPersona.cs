using System;
using System.Collections.Generic;
using System.Text;

namespace Banca
{
    internal class CPersona
    {
        public bool metallo;

        public CPersona()
        {
            Random rnd = new Random();
            if (rnd.Next(0, 7) == 0)
            {
                metallo = true;
            }
            else
            {
                metallo = false;
            }
        }
    }
}
