namespace Banca
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            SemaphoreSlim personeEntrano = new(1);

            List<CPersona> persone = new();


            Console.WriteLine("Inserisci numero N di persone per un gruppo: ");
            int n = int.Parse(Console.ReadLine()!);


            SemaphoreSlim entraInCabina = new(n);
            CCabina cabina = new(entraInCabina, personeEntrano, ref persone);

            CSezioneControllo sezioneControllo = new(personeEntrano, entraInCabina, ref persone);
            int maxPersone = 10;

            while(maxPersone > 0)
            {
                await cabina.FaiEntrare(n);
                await sezioneControllo.FaiControllo();
                maxPersone -= n;
            }
        }
    }
}
