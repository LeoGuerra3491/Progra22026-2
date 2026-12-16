public interface ILigaService {
        Task<List<LigaViewModel>> FindAll();
        Task<LigaViewModel?> FindById(int id);
        Task Insert(LigaViewModel modelo);
        Task Update(LigaViewModel modelo);
        Task Delete(int id);
}
