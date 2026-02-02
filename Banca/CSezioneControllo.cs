using System;
using System.Collections.Generic;
using System.Text;

namespace Banca
{
    internal class CSezioneControllo
    {
        readonly SemaphoreSlim personeEntrano;
        readonly SemaphoreSlim personeCheVoglionoEntrare;
        List<CPersona> persone;
        List<CPersona> personeInBanca;

        public CSezioneControllo(SemaphoreSlim personeEntrano, SemaphoreSlim personeCheVoglionoEntrare, ref List<CPersona> persone, ref List<CPersona> personeInBanca)
        {
            this.personeEntrano = personeEntrano;
            this.personeInBanca = personeInBanca;
            this.personeCheVoglionoEntrare = personeCheVoglionoEntrare;
            this.persone = persone;
        }

        public async Task FaiControllo()
        {
            bool metalloTrovato = false;
            await personeEntrano.WaitAsync();
            try
            {
                for (int i = 0; i < persone.Count; i++)
                {
                    await Task.Delay(500);
                    if (persone[i].metallo)
                    {
                        Console.WriteLine($"!!!Persona{i} con metallo individuata!!!");
                        metalloTrovato = true;

                    }
                    else
                    {
                        Console.WriteLine($"Persona{i}, senza metallo");
                    }
                }


                if (metalloTrovato)
                {
                    Console.WriteLine("!!Metallo individuato!! TUTTI ESCONO");
                    FaiUscireTutti();
                }
                else
                {

                    Console.WriteLine("Nessuno ha del metallo, entrano tutti");
                    while(persone.Count > 0)
                    {
                        personeInBanca.Add(persone[0]);
                        persone.RemoveAt(0);
                    }
                }
            }
            finally
            {
                personeEntrano.Release();
            }
        }

        private void FaiUscireTutti()
        {
            while (persone.Count > 0)
            {
                persone.RemoveAt(0);
                personeCheVoglionoEntrare.Release();
            }
            
            Console.WriteLine("\n----Tutte le persone escono!!!----\n");
        }

        public async Task FaiUscireDallaBanca()
        {
            await personeEntrano.WaitAsync();
            try
            {
                if (personeInBanca.Count > 0)
                {
                    await Task.Delay(2000);
                    Console.WriteLine("Il gruppo esce dalla banca");
                    while(personeInBanca.Count > 0)
                    {
                        personeCheVoglionoEntrare.Release();
                        personeInBanca.RemoveAt(0);
                    }
                }
            }
            finally
            {
                personeEntrano.Release();
            }
        }

    }
}