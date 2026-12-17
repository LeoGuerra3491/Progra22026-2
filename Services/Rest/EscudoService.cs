public class EscudoService : IEscudoService {
        private string BaseUrl { get; set; }

        public LigaService(IConfiguration configuracion) {
            BaseUrl = $"{configuracion["RestApi:BaseUrl"]!}/escudos" ;
        }

        public async Task<List<LigaViewModel>> FindAll() {
            string url = BaseUrl;
            List<LigaDTO> ligas = 
                await HttpUtils.DoGet<List<LigaDTO>>(url);

            return ToViewModels(ligas);
        }
        public async Task<List<LigaViewModel>> FilterByName(string nombre) {
            string url = QueryHelpers.AddQueryString(BaseUrl,
                new Dictionary<string, string> {
                    { "nombre", nombre }
                });

            List<LigaDTO> ligas =
                await HttpUtils.DoGet<List<LigaDTO>>(url);

            return ToViewModels(ligas);
        }
        public async Task<ProductoViewModel?> FindById(int id) {
            string url = $"{BaseUrl}/{id}";
            LigaDTO liga =
                await HttpUtils.DoGet<LigaDTO>(url);

            return ToViewModel(liga);
        }

        public async Task Insert(LigaViewModel modelo) {
            string url = BaseUrl;
            await HttpUtils.DoPost<LigaDTO, LigaDTO>(url, ToDto(modelo));
        }

        public async Task Update(LigaViewModel modelo) {
            string url = $"{BaseUrl}/{modelo.Id}";
            await HttpUtils.DoPut<LigaDTO, LigaDTO>(url, ToDto(modelo));
        }

        public async Task Delete(int id) {
            string url = $"{BaseUrl}/{id}";
            await HttpUtils.DoDelete(url);
        }

        private List<LigaViewModel> ToViewModels(List<LigaDTO> dtos) {
            List<LigaViewModel> ligas = [];
            foreach (LigaDTO dto in dtos) {
                ligas.Add(ToViewModel(dto));
            }
            return ligas;
        }

        private LigaViewModel ToViewModel(LigaDTO dto) {
            return new LigaViewModel {
                Id = dto.Id,
                Nombre = dto.Nombre,
             IdPais = dto.Pais?.Id ?? 0,
                UnidadMedida = Enum.Parse<UnidadMedida>(dto.UnidadMedida),
                Precio = dto.Precio,
                IsActivo = dto.Activo
            };
        }

        private LigaDTO ToDto(LigaViewModel liga) {
            return new ProductoDTO {
                Id = producto.Id,
                Nombre = producto.Nombre,
              Pais = liga.Idpais > 0 ? new() { Id = liga.Idpais } : null,
                UnidadMedida = producto.UnidadMedida.ToString(),
                Precio = producto.Precio,
                Activo = producto.IsActivo
            };
        }
    }
