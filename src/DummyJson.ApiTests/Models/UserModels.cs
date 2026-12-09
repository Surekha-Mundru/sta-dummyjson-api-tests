namespace DummyJson.ApiTests.Models;

public sealed record Hair(string Color, string Type);

public sealed record Coordinates(double Lat, double Lng);

public sealed record UserAddress(
    string Address,
    string City,
    string State,
    string StateCode,
    string PostalCode,
    Coordinates Coordinates,
    string Country);

public sealed record NewUserRequest(
    string FirstName,
    string LastName,
    int Age,
    string Gender,
    Hair Hair,
    UserAddress Address);

public sealed record User(int Id, string FirstName, string LastName, int Age, string Gender, Hair? Hair, UserAddress? Address);

public sealed record UserListResponse(List<User> Users, int Total, int Skip, int Limit);
