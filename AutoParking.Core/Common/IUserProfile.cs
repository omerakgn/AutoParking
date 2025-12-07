namespace AutoParking.Core.Common
{
    public interface IUserProfile
    {
        string Id{ get; }
        string Email { get; }
        string Password { get; }
        string PhoneNumber { get; }
        string Name { get; }
        string Surname { get; }

    }
}