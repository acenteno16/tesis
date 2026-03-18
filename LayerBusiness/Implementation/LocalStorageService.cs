using LayerBusiness.Interface;
using LayerDataBase.Interface;
using LayerEntity;
using LayerEntity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Implementation
{
    public class LocalStorageService : IProviderStorage
    {

        private readonly IGenericRepository<Configuracion> _repository;

        public LocalStorageService(IGenericRepository<Configuracion> repository)
        {
            _repository = repository;
        }

        public async Task<string> LoadStorage(Stream streamFile, string destinationFolder, string fileName)
        {
            try
            {
                string pathLocalStorage = (await _repository.Get(c => c.Propiedad.Equals("pathLocalStorage"))).Valor;
                if (string.IsNullOrWhiteSpace(pathLocalStorage)) throw new InvalidOperationException("pathLocalStorage no configurado.");

                string dirPath = Path.Combine(pathLocalStorage, destinationFolder);
                Directory.CreateDirectory(dirPath); // asegura existencia del directorio

                string destPath = Path.Combine(dirPath, fileName);

                // Si el stream es seekable, asegúrate de posicionarlo al inicio
                if (streamFile.CanSeek) streamFile.Position = 0;

                using var fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
                await streamFile.CopyToAsync(fileStream);
                await fileStream.FlushAsync();

                // Devuelve la ruta o URL según tu lógica
                return $"/images/{destinationFolder}/{fileName}";

            }
            catch (Exception ex) {
                return "";
            }
        }

        public TypeStorage TypeStorage => TypeStorage.Local;

        public async Task<bool> DeleteStorage(string destinationFolder, string fileName)
        {
            try
            {
                string pathLocalStorage = (await _repository.Get(c => c.Propiedad.Equals("pathLocalStorage"))).Valor;
                string fullPath = Path.Combine(pathLocalStorage, destinationFolder, fileName);
                File.Delete(Path.Combine(fullPath));
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
