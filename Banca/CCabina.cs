using System;
using System.Collections.Generic;
using System.Text;

namespace Banca
{
    internal class CCabina
    {

        readonly SemaphoreSlim personeCheVoglionoEntrare;
        readonly SemaphoreSlim personeEntrano;
        List<CPersona> persone;
        Random rnd = new Random();

        public CCabina(SemaphoreSlim personeCheVoglionoEntrare, SemaphoreSlim personeEntrano,ref List<CPersona> persone)
        {
            this.personeCheVoglionoEntrare = personeCheVoglionoEntrare;
            this.personeEntrano = personeEntrano;
            this.persone = persone;
        }

        public async Task FaiEntrare(int n)
        {
            await personeEntrano.WaitAsync();
            try
            {
                while (n > 0)
                {
                    await personeCheVoglionoEntrare.WaitAsync();
                    try
                    {
                        await Task.Delay(500);
                        persone.Add(CreaPersona());
                        Console.WriteLine("Persona entrata!");
                    }
                    finally
                    {
                        Console.WriteLine("");
                        n--;
                    }
                }
            }
            finally
            {
                personeEntrano.Release();
            }
            Console.WriteLine("Tutte le persone sono entrate");
        }

        private CPersona CreaPersona()
        {
            CPersona p;
            if(rnd.Next(0, 5) == 0)
            {
                p = new(false);
            }
            else
            {
                p = new(true);
            }
            return p;
        }
    }
}
