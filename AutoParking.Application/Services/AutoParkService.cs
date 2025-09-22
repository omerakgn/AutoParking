using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Http;
using AutoParking.Core.Enums;

namespace AutoParking.Application.Services
{
public class AutoParkService : IAutoParkService
{
    private readonly IFirebaseService _firebaseService;
    private readonly IAuthenticatedUserService _authUserService;
    private readonly IConfiguration _configuration;
    private readonly IFileStorageService _fileStorageService;
    private readonly string autoparkCollection;
    private readonly string parkingSpotsCollection;
    private readonly string vehicleCollection;
    private readonly string pricingSubCollection;
    private readonly string workersSubCollection;
    private readonly string imagesSubCollection;

    public AutoParkService(
        IFirebaseService firebaseService, 
        IConfiguration configuration, 
        IAuthenticatedUserService authUserService, 
        IFileStorageService fileStorageService)
    {
        _firebaseService = firebaseService;
        _configuration = configuration;
        _fileStorageService = fileStorageService;
        _authUserService = authUserService;

        autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
        parkingSpotsCollection = _configuration["FbCollectionNames:ParkingSpotCollection"] ?? "";
        vehicleCollection = _configuration["FbCollectionNames:VehicleCollection"] ?? "";
        pricingSubCollection = _configuration["FbCollectionNames:PricingCollection"] ?? "";
        workersSubCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "";
        imagesSubCollection = _configuration["FbCollectionNames:ImagesCollection"] ?? "images";
    }

    public async Task<IEnumerable<AutoPark>> GetAllAutoParks()
    {
        return await _firebaseService.GetAllDocuments<AutoPark>(autoparkCollection);
    }

    public async Task<AutoPark?> GetAutoParkByIdAsync(string id)
    {
        return await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
    }

    public async Task<string> CreateAutoParkWithToken(AutoPark autoPark, string token)
    {
        var uid = await _authUserService.GetUidFromToken(token);
        
        autoPark.Info.OwnerId = uid;
        autoPark.Info.CreatedAt = DateTime.UtcNow;
        
        return await _firebaseService.AddDocument(autoparkCollection, autoPark);
    }

    public async Task UpdateAutoPark(string id, AutoPark autoPark)
    {
        var existing = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
        if (existing == null)
            throw new KeyNotFoundException($"AutoPark with ID {id} not found");

        // autoPark.Id = id;
        // autoPark.Info.CreatedAt = existing.Info.CreatedAt;
        // autoPark.Info.UpdatedAt = DateTime.UtcNow;
        
        await _firebaseService.UpdateDocument(autoparkCollection, id, autoPark);
    }

    public async Task<bool> DeleteAutoPark(string id)
    {
        var existing = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
        if (existing == null)
            throw new KeyNotFoundException($"AutoPark with ID {id} not found");

        await _firebaseService.DeleteDocument(autoparkCollection, id);
        return true;
    }

    public async Task<IEnumerable<AutoPark>> GetParkingLotsByOwnerIdAsync(string ownerId)
    {
        try
        {
            Console.WriteLine($"Aranan OwnerId: {ownerId}");
            
            var result = await _firebaseService.GetDocumentsByField<AutoPark>(
                autoparkCollection, 
                "Info.OwnerId", 
                ownerId
            );
            
            Console.WriteLine($"Firebase'den dönen sonuç sayısı: {result.Count()}");
            return result;
        }
        catch (Exception ex)
        {
            throw new Exception($"Kullanıcının otoparkları getirilemedi: {ex.Message}");
        }
    }

    public async Task<IEnumerable<AutoPark>> GetParkingLotsByTokenAsync(string token)
    {
        try
        {
            var uid = await _authUserService.GetUidFromToken(token);
            Console.WriteLine($"Token'dan elde edilen UID: {uid}");
            
            var result = await GetParkingLotsByOwnerIdAsync(uid);
            Console.WriteLine($"Bulunan otopark sayısı: {result.Count()}");
            
            return result;
        }
        catch (Exception ex)
        {
            throw new Exception($"Token ile otoparklar getirilemedi: {ex.Message}");
        }
    }

    public async Task<IEnumerable<AutoPark>> GetActiveParkingLotsByOwnerIdAsync(string ownerId)
    {
        try
        {
            var conditions = new Dictionary<string, object>
            {
                { "Info.OwnerId", ownerId },
                { "Info.IsActive", true }
            };

            return await _firebaseService.GetDocumentsByFields<AutoPark>(autoparkCollection, conditions);
        }
        catch (Exception ex)
        {
            throw new Exception($"Aktif otoparklar getirilemedi: {ex.Message}");
        }
    }

    public async Task<IEnumerable<AutoPark>> GetActiveParkingLotsByTokenAsync(string token)
    {
        var uid = await _authUserService.GetUidFromToken(token);
        return await GetActiveParkingLotsByOwnerIdAsync(uid);
    }

    // Yeni metodlar - FirebaseService pattern ile
    public async Task<object> GetCompleteAutoParkWithToken(string id, string token)
    {
        try
        {
            // Authorization kontrolü
            var uid = await _authUserService.GetUidFromToken(token);
            var autoPark = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
            
            if (autoPark?.Info.OwnerId != uid)
                throw new UnauthorizedAccessException("Bu otopark size ait değil");

            // Subcollection'ları getir
            var workers = await _firebaseService.GetSubCollectionDocuments<Worker>(
                autoparkCollection, id, workersSubCollection);
            
            var parkingSpots = await _firebaseService.GetSubCollectionDocuments<ParkingSpot>(
                autoparkCollection, id, parkingSpotsCollection);
            
            var pricing = await _firebaseService.GetSubCollectionDocuments<Pricing>(
                autoparkCollection, id, pricingSubCollection);
            
            var images = await _firebaseService.GetSubCollectionDocuments<ParkingLotImageData>(
                autoparkCollection, id, imagesSubCollection);

            return new
            {
                AutoPark = autoPark,
                Workers = workers.ToList(),
                ParkingSpots = parkingSpots.ToList(),
                Pricing = pricing.ToList(),
                Images = images.OrderBy(x => x.Order).ToList()
            };
        }
        catch (Exception ex)
        {
            throw new Exception($"Complete AutoPark getirilemedi: {ex.Message}", ex);
        }
    }

    public async Task<IEnumerable<AutoPark>> GetAutoParksByCity(string city)
    {
        return await _firebaseService.GetDocumentsByField<AutoPark>(
            autoparkCollection, 
            "Info.Address.City", 
            city);
    }

    public async Task<IEnumerable<AutoPark>> GetAutoParksByStatus(bool isActive)
    {
        return await _firebaseService.GetDocumentsByField<AutoPark>(
            autoparkCollection, 
            "Info.IsActive", 
            isActive);
    }

    public async Task<IEnumerable<AutoPark>> SearchAutoParks(Dictionary<string, object> searchCriteria)
    {
        return await _firebaseService.GetDocumentsByFields<AutoPark>(
            autoparkCollection, 
            searchCriteria);
    }

    // Custom query için advanced filtering
    public async Task<IEnumerable<AutoPark>> GetAutoParksWithCustomQuery(Func<CollectionReference, Query> queryBuilder)
    {
        return await _firebaseService.GetDocumentsWithCustomQuery<AutoPark>(
            autoparkCollection, 
            queryBuilder);
    }



    }
} 