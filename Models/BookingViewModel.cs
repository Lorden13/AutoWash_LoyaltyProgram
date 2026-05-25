using System;

namespace AutoWashProMVC.Models
{
    public class BookingViewModel
    {
        public string PlateNumber { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string TimeSlot { get; set; } = string.Empty;
        public string BookingDate { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
    }
}
