using System;
using Managament.Models.Entities.Store;

namespace Managament.DTO.Response;

public class StoreResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string BusinessType { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime OpenTime { get; set; }
    public DateTime CloseTime { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<StoreStaffDTO> Staffs {get; set;} = new List<StoreStaffDTO>();
}
