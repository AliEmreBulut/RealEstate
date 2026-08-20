namespace RealEstate_Dapper_UI.Services
{
    /// <summary>
    /// İlan görsellerinin kalıcı depolanmasını soyutlar. Döndürülen değerler
    /// doğrudan view'da kullanılabilen göreli web yollarıdır (örn. "/uploads/properties/xxx.jpg").
    /// </summary>
    public interface IImageStorageService
    {
        /// <summary>
        /// Tek bir dosyayı kaydeder. Dosya boşsa, uzantısı izinli listede değilse
        /// veya boyut sınırını aşıyorsa null döner.
        /// </summary>
        Task<string?> SaveAsync(IFormFile? file, CancellationToken cancellationToken = default);

        /// <summary>
        /// Birden fazla dosyayı kaydeder; yalnızca başarıyla kaydedilenlerin yolları döner.
        /// </summary>
        Task<List<string>> SaveManyAsync(IEnumerable<IFormFile>? files, CancellationToken cancellationToken = default);
    }
}
