using HospitalManagement.DTOs;

namespace HospitalManagement.Service {
    public interface IStoreService {
        Task<IEnumerable<StoreItemDto>> GetAllItemsAsync();
        Task<StoreItemDto?> GetItemByIdAsync(int id);
        Task AddItemAsync(StoreItemDto dto);
        Task UpdateItemAsync(StoreItemDto dto);
        Task DeleteItemAsync(int id);

        Task<IEnumerable<StoreCollectionDto>> GetAllCollectionsAsync();
        Task<StoreCollectionDto?> GetCollectionByIdAsync(int id);
        Task AddCollectionAsync(StoreCollectionDto dto);
        Task UpdateCollectionAsync(StoreCollectionDto dto);
        Task DeleteCollectionAsync(int id);

        
        Task<int> GetTotalItemsAsync();
        Task<int> GetCollectedItemsAsync();
        Task<int> GetRemainingItemsAsync();
        }
    }