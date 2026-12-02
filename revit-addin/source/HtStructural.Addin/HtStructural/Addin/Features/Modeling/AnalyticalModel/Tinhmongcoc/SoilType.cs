using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public enum SoilType
{
	[Description("Đất sỏi sạn")]
	SoiSan,
	[Description("Cát thô")]
	CatTho,
	[Description("Cát vừa")]
	CatVua,
	[Description("Cát mịn")]
	CatMin,
	[Description("Cát bụi")]
	CatBui,
	[Description("Cát pha")]
	CatPha,
	[Description("Sét pha")]
	SetPha,
	[Description("Sét")]
	Set
}
