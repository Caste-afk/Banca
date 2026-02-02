namespace Banca
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            SemaphoreSlim personeEntrano = new(1);

            List<CPersona> persone = new();
            List<CPersona> personeInBanca = new();


            Console.WriteLine("Inserisci numero N di persone per un gruppo: ");
            int n = int.Parse(Console.ReadLine()!);


            SemaphoreSlim entraInCabina = new(n);
            CCabina cabina = new(entraInCabina, personeEntrano, ref persone);

            CSezioneControllo sezioneControllo = new(personeEntrano, entraInCabina, ref persone, ref personeInBanca);
            int maxPersone = 10;

            Task entraEControlla = Task.Run(async () =>
            {
                while (true)
                {
                    await cabina.FaiEntrare(n);
                    await sezioneControllo.FaiControllo();
                }
            });

            Task faiUscire = Task.Run(async () =>
            {
                while (true)
                {
                    await sezioneControllo.FaiUscireDallaBanca();
                }
            });

            await Task.WhenAll(entraEControlla, faiUscire);
        }
    }
}
