using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public enum ImportanceClass
{
	[Description("C1 (Nhà tạm, phụ trợ) - γn = 0.87")]
	C1,
	[Description("C2 (Dân dụng thông thường) - γn = 1.00")]
	C2,
	[Description("C3 (Nhà cao tầng, quan trọng) - γn = 1.15")]
	C3
}
