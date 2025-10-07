using System.Diagnostics.Contracts;

namespace FleetService.Models
{
	//The term “Fleet” in mining (or heavy equipment operations) refers to:
	//A collection or group of assets (vehicles, machines, or equipment) managed together for operations, tracking, and maintenance.
	//Example:
	//	A mining site might have:
	//Fleet 1 – Haul Trucks(CAT 793F, Komatsu 830E)
	//Fleet 2 – Excavators(CAT 6060, Hitachi EX8000)
	//Fleet 3 – Support Equipment(Dozers, Graders, Water Trucks)
	//Each Fleet is basically a category or group of vehicles, often assigned to a location, pit, or contractor.

	public class Fleet
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
	}
}