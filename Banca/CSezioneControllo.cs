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

        public CSezioneControllo(SemaphoreSlim personeEntrano, SemaphoreSlim personeCheVoglionoEntrare, ref List<CPersona> persone)
        {
            this.personeEntrano = personeEntrano;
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
                }
                else
                {

                    Console.WriteLine("Nessuno ha del metallo, entrano tutti");
                    await Task.Delay(1000);
                    Console.WriteLine("Finito, escono tutti");
                }
            }
            finally
            {
                personeEntrano.Release();
            }
            await FaiUscireTutti();
        }

        private async Task FaiUscireTutti()
        {
            await personeEntrano.WaitAsync();
            try
            {
                while (persone.Count > 0)
                {
                    persone.RemoveAt(0);
                    personeCheVoglionoEntrare.Release();
                }

                Console.WriteLine("\n----Tutte le persone escono!!!----\n");
            }
            finally
            {
                personeEntrano.Release();
            }
        }

    }
}
