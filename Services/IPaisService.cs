public interface IPaisService {
        Task<List<PaisViewmodel>> FindAll();
        Task<PaisViewmodel?> FindById(int id);
        Task Insert(PaisViewmodel modelo);
        Task Update(PaisViewmodel modelo);
        Task Delete(int id);
}
