using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public enum CapacityCalculationMethod
{
	[Description("Theo kết quả SPT (Phụ lục D)")]
	SPT,
	[Description("Theo cơ lý đất (Bảng 2, 3)")]
	CoLyDat,
	[Description("Nhập tay (Sức chịu tải cho trước)")]
	NhapTay
}
