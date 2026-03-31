using LayerBusiness.Interface;
using LayerDataBase.Interface;
using LayerEntity;
using LayerEntity.Enum;

namespace LayerBusiness.Implementation;

public class NegocioService : INegocioService
{
    private readonly IGenericRepository<Negocio> _negocioRepository;
    private readonly Dictionary<TypeStorage, IProviderStorage> _providerStorage;
    private readonly IUtilitiesService _utilitiesService;

    public NegocioService
    (
        IGenericRepository<Negocio> negocioRepository,
        IEnumerable<IProviderStorage> providerStorage,
        IUtilitiesService UtilitiesService
    )
    {
        _negocioRepository = negocioRepository;
        _providerStorage = providerStorage.ToDictionary(provider => provider.TypeStorage, provider => provider);
        _utilitiesService = UtilitiesService;
    }

    public async Task<Negocio> Get()
    {
        try
        {
            Negocio negocio_Encontrado = await _negocioRepository.Get(n => n.IdNegocio == 1);
            return negocio_Encontrado;
        }
        catch
        {
            throw;
        }
    }

    public async Task<(Negocio, bool)> SaveChanges(Negocio entidad, Stream logo = null, string nombreLogo = "")
    {
        try
        {
            Negocio negocio_encontrado = await _negocioRepository.Get(n => n.IdNegocio == 1);
            bool isStorageLocal = false;

            negocio_encontrado.NumeroDocumento = entidad.NumeroDocumento;
            negocio_encontrado.Nombre = entidad.Nombre;
            negocio_encontrado.Responsable = entidad.Responsable;
            negocio_encontrado.Correo = entidad.Correo;
            negocio_encontrado.Direccion = entidad.Direccion;
            negocio_encontrado.Telefono = entidad.Telefono;
            negocio_encontrado.PorcentajeImpuesto = entidad.PorcentajeImpuesto;
            negocio_encontrado.SimboloMoneda = entidad.SimboloMoneda;

            negocio_encontrado.NombreLogo = string.IsNullOrEmpty(negocio_encontrado.NombreLogo)
                    ? nombreLogo
                    : negocio_encontrado.NombreLogo;

            if (logo != null)
            {
                TypeStorage typeStorage = await _utilitiesService.GetStorageType();
                var servicesStorage = _providerStorage[typeStorage];
                string urlFoto = await servicesStorage.LoadStorage(logo, "carpeta_logo", negocio_encontrado.NombreLogo);
                negocio_encontrado.UrlLogo = urlFoto;
                isStorageLocal = typeStorage == TypeStorage.Local ? true : false;
            }

            await _negocioRepository.Update(negocio_encontrado);

            return (negocio_encontrado, isStorageLocal);

        }
        catch
        {
            throw;
        }
    }
}
