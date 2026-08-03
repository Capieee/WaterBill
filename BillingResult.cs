namespace WaterBill
{
    /// <summary>
    /// Kết quả tính tiền nước trả về từ <see cref="BillingCalculator"/>.
    /// </summary>
    public class BillingResult
    {
        /// <summary>Lượng nước tiêu thụ (m³).</summary>
        public int WaterConsumption { get; set; }

        /// <summary>Đơn giá nước (VNĐ/m³).</summary>
        public double BasePrice { get; set; }

        /// <summary>Phí bảo vệ môi trường (cố định theo bảng giá).</summary>
        public double EnvFee { get; set; }

        /// <summary>Thành tiền trước thuế = BasePrice × WaterConsumption.</summary>
        public double SubTotal { get; set; }

        /// <summary>Thuế VAT = 10% × SubTotal.</summary>
        public double VatFee { get; set; }

        /// <summary>Tổng cộng = SubTotal + VatFee + EnvFee.</summary>
        public double Total { get; set; }
    }
}
