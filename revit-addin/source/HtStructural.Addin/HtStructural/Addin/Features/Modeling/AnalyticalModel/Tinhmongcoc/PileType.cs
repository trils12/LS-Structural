using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public enum PileType
{
	[Description("Cọc đóng/ép")]
	CocDongEp,
	[Description("Cọc khoan (không nút nhồi)")]
	CocKhoan,
	[Description("Cọc nhồi")]
	CocNhoi,
	[Description("Cọc vít")]
	CocVit,
	[Description("Cọc đào thả")]
	CocDaoTha
}
