using System.ComponentModel.DataAnnotations;

namespace BanVeTau.Models.Entities
{
    /// <summary>Trạng thái chuyến tàu</summary>
    public enum TripStatus
    {
        [Display(Name = "Đang mở bán")]
        Open = 0,

        [Display(Name = "Đã hủy")]
        Cancelled = 1
    }

    /// <summary>Trạng thái vé</summary>
    public enum TicketStatus
    {
        [Display(Name = "Đã thanh toán")]
        Paid = 0,

        [Display(Name = "Đã hủy")]
        Cancelled = 1
    }

    /// <summary>Hình thức thanh toán (mô phỏng, không kết nối cổng thanh toán thật)</summary>
    public enum PaymentMethod
    {
        [Display(Name = "Tiền mặt tại quầy")]
        Cash = 0,

        [Display(Name = "Chuyển khoản ngân hàng")]
        BankTransfer = 1,

        [Display(Name = "Ví điện tử")]
        EWallet = 2
    }
}
