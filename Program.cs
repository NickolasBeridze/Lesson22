using Lesson22.Enums;
using Lesson22.Helpers;
using Lesson22.Models;

Console.OutputEncoding =  System.Text.Encoding.UTF8;

Hotel hotel = new Hotel("Hilton", 5);

List<Room> rooms = new List<Room>()
{
    new Room("101", 150m),
    new Room("102", 200m),
    new Room("201", 120m),
    new Room("202", 180m),
    new Room("301", 250m)
};

List<User> users = new List<User>()
{
    new User("Giorgi Beridze", "giorgi@gmail.com", "Giorgi123", 1000m),
    new User("Nika Kapanadze", "nika@gmail.com", "Nika123", 1500m),
    new User("Ana Maisuradze", "ana@gmail.com", "Ana123", 2000m),
    new User("Mariam Gelashvili", "mariam@gmail.com", "Mariam123", 800m),
    new User("Luka Tsiklauri", "luka@gmail.com", "Luka123", 1200m)
};

hotel.AvailableRooms.AddRange(rooms);

FileHelper<Hotel>.WriteInFile(FILE_TYPE.HOTEL_FILE, hotel, false);
FileHelper<Room>.WriteInFile(FILE_TYPE.ROOM_FILE, rooms, false);
FileHelper<User>.WriteInFile(FILE_TYPE.USER_FILE, users, false);

FileHelper<Hotel>.ReadFromFile(FILE_TYPE.HOTEL_FILE);
Console.WriteLine();
FileHelper<Room>.ReadFromFile(FILE_TYPE.ROOM_FILE);
Console.WriteLine();
FileHelper<User>.ReadFromFile(FILE_TYPE.USER_FILE);

Console.WriteLine();
Console.WriteLine("----- JSON -----");

JsonHelper<Hotel>.WriteInFile(FILE_TYPE.HOTEL_FILE, hotel);
JsonHelper<Room>.WriteInFile(FILE_TYPE.ROOM_FILE, rooms);
JsonHelper<User>.WriteInFile(FILE_TYPE.USER_FILE, users);

JsonHelper<Hotel>.ReadFromFile(
    FILE_TYPE.HOTEL_FILE, out Hotel? hotelFromJson, out List<Hotel>? hotelsFromJson);

if (hotelFromJson != null)
{
    Console.WriteLine(hotelFromJson);
}

if (hotelsFromJson != null)
{
    foreach (Hotel item in hotelsFromJson)
    {
        Console.WriteLine(item);
    }
}

Console.WriteLine();

JsonHelper<Room>.ReadFromFile(
    FILE_TYPE.ROOM_FILE, out Room? roomFromJson, out List<Room>? roomsFromJson);

if (roomFromJson != null)
{
    Console.WriteLine(roomFromJson);
}

if (roomsFromJson != null)
{
    foreach (Room item in roomsFromJson)
    {
        Console.WriteLine(item);
    }
}

Console.WriteLine();

JsonHelper<User>.ReadFromFile(
    FILE_TYPE.USER_FILE, out User? userFromJson, out List<User>? usersFromJson);

if (userFromJson != null)
{
    Console.WriteLine(userFromJson);
}

if (usersFromJson != null)
{
    foreach (User item in usersFromJson)
    {
        Console.WriteLine(item);
    }
}
