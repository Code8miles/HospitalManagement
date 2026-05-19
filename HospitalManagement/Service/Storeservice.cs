// Service/StoreService.cs
using AutoMapper;
using HospitalManagement.Data;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Service {
    public class StoreService : IStoreService {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StoreService(AppDbContext context, IMapper mapper) {
            _context = context;
            _mapper = mapper;
            }



        public async Task<IEnumerable<StoreItemDto
            >> GetAllItemsAsync() {
            var items = await _context.StoreItems.AsNoTracking().ToListAsync();
            return _mapper.Map<IEnumerable<StoreItemDto>>(items);
            }

        public async Task<int> GetTotalItemsAsync() =>
      await _context.StoreItems.SumAsync(i => i.QuantityLeft);

        public async Task<int> GetCollectedItemsAsync() =>
            await _context.StoreCollections.SumAsync(c => c.QuantityCollected);

        public async Task<int> GetRemainingItemsAsync() =>
            await GetTotalItemsAsync() - await GetCollectedItemsAsync();



        public async Task<StoreItemDto?> GetItemByIdAsync(int id) {
            var item = await _context.StoreItems.FindAsync(id);
            if (item == null) return null;
            return _mapper.Map<StoreItemDto>(item);
            }

        public async Task AddItemAsync(StoreItemDto dto) {
            if (await _context.StoreItems.AnyAsync(i => i.Name == dto.Name))
                throw new InvalidOperationException("An item with this name already exists.");

            var item = _mapper.Map<StoreItem>(dto);
            item.QuantityLeft = dto.TotalQuantity;     // ✅ fixed typo
            item.QuantityCollected = 0;

            _context.StoreItems.Add(item);
            await _context.SaveChangesAsync();
            }

        public async Task UpdateItemAsync(StoreItemDto dto) {
            var item = await _context.StoreItems.FindAsync(dto.Id);
            if (item == null)
                throw new InvalidOperationException("Item not found.");

            item.Name = dto.Name;
            item.TotalQuantity = dto.TotalQuantity;
            item.QuantityLeft = dto.TotalQuantity - item.QuantityCollected; // ✅ fixed typo
            item.DateAdded = dto.DateAdded;                                 // ✅ fixed casing

            if (item.QuantityLeft < 0)
                throw new InvalidOperationException(
                    "Total quantity cannot be less than quantity already collected.");

            await _context.SaveChangesAsync();
            }

        public async Task DeleteItemAsync(int id) {
            var item = await _context.StoreItems.FindAsync(id);
            if (item == null)
                throw new InvalidOperationException("Item not found.");

            _context.StoreItems.Remove(item);
            await _context.SaveChangesAsync();
            }

        public async Task<IEnumerable<StoreCollectionDto>> GetAllCollectionsAsync() {
            var collections = await _context.StoreCollections  // ✅ plural
                .AsNoTracking()
                .Include(c => c.StoreItem)                     // ✅ PascalCase
                .ToListAsync();
            return _mapper.Map<IEnumerable<StoreCollectionDto>>(collections);
            }

        public async Task<StoreCollectionDto?> GetCollectionByIdAsync(int id) {
            var collection = await _context.StoreCollections
                .Include(c => c.StoreItem)  // ✅ already there — keep it
                .FirstOrDefaultAsync(c => c.Id == id);

            if (collection == null) return null;
            return _mapper.Map<StoreCollectionDto>(collection);
            }

        public async Task AddCollectionAsync(StoreCollectionDto dto) {
            var item = await _context.StoreItems.FindAsync(dto.StoreItemId);
            if (item == null)
                throw new InvalidOperationException("Store item not found.");

            if (dto.QuantityCollected > item.QuantityLeft)     // ✅ fixed typo
                throw new InvalidOperationException(
                    $"Cannot collect {dto.QuantityCollected}. Only {item.QuantityLeft} left in stock.");

            item.QuantityCollected += dto.QuantityCollected;
            item.QuantityLeft -= dto.QuantityCollected;        // ✅ fixed typo

            var collection = _mapper.Map<StoreCollection>(dto);
            collection.ItemName = item.Name;

            _context.StoreCollections.Add(collection);         // ✅ plural
            await _context.SaveChangesAsync();
            }

        // Service/StoreService.cs — replace UpdateCollectionAsync
        public async Task UpdateCollectionAsync(StoreCollectionDto dto) {
            // ✅ Include StoreItem so we can update its quantities
            var collection = await _context.StoreCollections
                .Include(c => c.StoreItem)
                .FirstOrDefaultAsync(c => c.Id == dto.Id);

            if (collection == null)
                throw new InvalidOperationException("Collection record not found.");

            if (dto.QuantityCollected <= 0)
                throw new InvalidOperationException("Quantity collected cannot be zero or less.");

            // ✅ Calculate the difference between old and new quantity
            int difference = dto.QuantityCollected - collection.QuantityCollected;

            // ✅ Check if enough stock is available for the increase
            if (difference > 0 && difference > collection.StoreItem.QuantityLeft)
                throw new InvalidOperationException(
                    $"Cannot increase by {difference}. Only {collection.StoreItem.QuantityLeft} left in stock.");

            // ✅ Adjust the StoreItem quantities based on the difference
            collection.StoreItem.QuantityCollected += difference;
            collection.StoreItem.QuantityLeft -= difference;

            // ✅ Update the collection record
            collection.QuantityCollected = dto.QuantityCollected;
            collection.DateCollected = dto.DateCollected;

            await _context.SaveChangesAsync();
            }

        public async Task DeleteCollectionAsync(int id) {
            var collection = await _context.StoreCollections   // ✅ plural
                .Include(c => c.StoreItem)                     // ✅ PascalCase
                .FirstOrDefaultAsync(c => c.Id == id);

            if (collection == null)
                throw new InvalidOperationException("Collection record not found.");

            collection.StoreItem.QuantityCollected -= collection.QuantityCollected; // ✅ PascalCase
            collection.StoreItem.QuantityLeft += collection.QuantityCollected;      // ✅ fixed typo

            _context.StoreCollections.Remove(collection);      // ✅ plural
            await _context.SaveChangesAsync();
            }


        }
    }