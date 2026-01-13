using System;
using System.ComponentModel.DataAnnotations;
using Managament.Models.Entities.Store;

namespace Managament.DTO.Request;

public class StoreRequest
{
    [Required(ErrorMessage = "Tên cửa hàng không được để trống")]
    [MaxLength(100, ErrorMessage = "Tên cửa hàng tối đa 100 ký tự")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng chọn loại hình kinh doanh")]
    [EnumDataType(typeof(StoreType), ErrorMessage = "Loại hình kinh doanh không hợp lệ")]
    public StoreType BusinessType { get; set; } // Frontend gửi lên: 0, 1, 2...

    [MaxLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự")]
    public string Address { get; set; }

    [Phone(ErrorMessage = "Số điện thoại không đúng định dạng")]
    [MaxLength(15, ErrorMessage = "Số điện thoại quá dài")]
    public string Phone { get; set; }

    // Lưu ý: DateTime bao gồm cả Ngày + Giờ. 
    // Frontend nên gửi định dạng ISO: "2024-01-01T08:00:00"
    [DataType(DataType.Time)]
    public DateTime OpenTime { get; set; }

    [DataType(DataType.Time)]
    public DateTime CloseTime { get; set; }
}
