namespace FleetService.Models
{
	public class Vehicle
	{
		public int Id { get; set; }
		public string EquipmentNumber { get; set; } = string.Empty; // e.g. "HT-102"
		public string Type { get; set; } = string.Empty;            // e.g. "Haul Truck"
		public string Status { get; set; } = "Active";
		public double Hours { get; set; }

		// Foreign key — Vehicle belongs to one Fleet
		public int FleetId { get; set; }
		public Fleet? Fleet { get; set; }
	}
}