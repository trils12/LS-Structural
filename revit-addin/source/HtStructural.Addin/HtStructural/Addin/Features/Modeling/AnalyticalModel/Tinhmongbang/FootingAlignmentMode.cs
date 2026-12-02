using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

public enum FootingAlignmentMode
{
	[Description("Đúng tâm")]
	Center,
	[Description("Lệch trái (Bên ngoài lưới)")]
	Left,
	[Description("Lệch phải (Bên trong lưới)")]
	Right
}
