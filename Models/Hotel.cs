namespace Lesson22.Models
{
    internal class Hotel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StarCount { get; set; }
        public List<Room> AvailableRooms { get; set; } = new List<Room>();
        public static int HotelCount { get; set; } = 0;

        public Hotel(string name, int starCount)
        {
            HotelCount++;
            Id = HotelCount;
            Name = name;
            StarCount = starCount;
        }

        public override string ToString()
        {
            return $"{Id}|{Name}|{StarCount}";
        }
    }
}
