namespace AutoParking.Core.Interfaces
{
    public interface IHashService
    {
        string HashWithSHA256(string input);
    }
} 