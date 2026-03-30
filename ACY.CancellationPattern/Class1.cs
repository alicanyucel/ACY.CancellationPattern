using System;
using System.Threading;
using System.Threading.Tasks;

namespace ACY.CancellationPattern
{
    // Ortak interface: iptal edilebilir iş
    public interface ICancellableWork
    {
        Task ExecuteAsync(CancellationToken cancellationToken);
    }

    // Örnek Worker sınıfı
    public class Worker : ICancellableWork
    {
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            for (int i = 0; i < 10; i++)
            {
                // İptal kontrolü
                cancellationToken.ThrowIfCancellationRequested();

                Console.WriteLine($"Step {i + 1} çalışıyor...");
                await Task.Delay(1000, cancellationToken); // iptal edilebilir bekleme
            }

            Console.WriteLine("İş tamamlandı!");
        }
    }

    // Dispatcher: iptal destekli çalıştırıcı
    public class CancellationDispatcher
    {
        public async Task RunAsync(ICancellableWork work, CancellationToken cancellationToken)
        {
            try
            {
                await work.ExecuteAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("İşlem iptal edildi!");
            }
        }
    }
}
