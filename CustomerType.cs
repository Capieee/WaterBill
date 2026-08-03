namespace WaterBill
{
    /// <summary>
    /// Loại khách hàng sử dụng nước.
    /// </summary>
    public enum CustomerType
    {
        /// <summary>Hộ dân cư — "Household customer"</summary>
        Household,

        /// <summary>Cơ quan hành chính, dịch vụ công — "Administrative agency, public services"</summary>
        AdministrativeAgency,

        /// <summary>Đơn vị sản xuất — "Production units"</summary>
        ProductionUnit,

        /// <summary>Kinh doanh dịch vụ — "Business services"</summary>
        BusinessService
    }
}
