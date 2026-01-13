using System;

namespace Managament.DTO.Response;

public class StoreStaffDTO
{
    public int StaffId {get; set;}
    public string FullName {get; set;} = null!;
    public string Role {get; set;} = null!;
}
