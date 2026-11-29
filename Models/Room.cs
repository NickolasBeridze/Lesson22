using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson22.Models
{
    internal class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsOccupied { get; set; } = false;
        public User? User { get; set; } = null;
        public static int RoomCount { get; set; } = 0;

        public Room(string roomNumber, decimal price)
        {
            RoomCount++;
            Id = RoomCount;
            RoomNumber = roomNumber;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Id}|{RoomNumber}|{Price}|{IsOccupied}";
        }
    }
}
