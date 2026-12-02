using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateInput
{
	internal static object HewNat6MyBjojlDs8mP3;

	public string ConnectionId { get; set; } = "FP01";

	public string PrimaryName { get; set; } = "Dầm chính H400";

	public string SecondaryName { get; set; } = "Dầm phụ H200";

	public string PrimaryUniqueId { get; set; } = "";

	public string SecondaryUniqueId { get; set; } = "";

	public string Source { get; set; } = "Nhập tay; xác nhận vật liệu theo hồ sơ công trình";

	public string ReviewReference { get; set; } = "";

	public string UnsupportedReason { get; set; } = "";

	[FinPlateInputFieldAttribute("0. Cấu hình kiểm toán", "Cấu kiện đỡ liên kết")]
	public FinPlateHostType HostType { get; set; }

	[FinPlateInputFieldAttribute("0. Cấu hình kiểm toán", "Kiểm tra xé khối Block Shear (AISC 360-16)")]
	public bool CheckBlockShearAisc { get; set; }

	[FinPlateInputFieldAttribute("1. Dầm chính (mm, MPa)", "Chiều cao H")]
	public double PrimaryH { get; set; } = 400.0;

	[FinPlateInputFieldAttribute("1. Dầm chính (mm, MPa)", "Bề rộng cánh B")]
	public double PrimaryB { get; set; } = 200.0;

	[FinPlateInputFieldAttribute("1. Dầm chính (mm, MPa)", "Chiều dày bụng tw")]
	public double PrimaryTw { get; set; } = 8.0;

	[FinPlateInputFieldAttribute("1. Dầm chính (mm, MPa)", "Chiều dày cánh tf")]
	public double PrimaryTf { get; set; } = 12.0;

	[FinPlateInputFieldAttribute("1. Dầm chính (mm, MPa)", "Bán kính lượn / dự phòng r")]
	public double PrimaryR { get; set; } = 15.0;

	[FinPlateInputFieldAttribute("1. Dầm chính (mm, MPa)", "Giới hạn bền fu")]
	public double PrimaryFu { get; set; } = 380.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Chiều cao H")]
	public double SecondaryH { get; set; } = 200.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Bề rộng cánh B")]
	public double SecondaryB { get; set; } = 200.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Chiều dày bụng tw")]
	public double SecondaryTw { get; set; } = 8.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Chiều dày cánh tf")]
	public double SecondaryTf { get; set; } = 12.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Bán kính lượn / dự phòng r")]
	public double SecondaryR { get; set; } = 10.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Giới hạn chảy fy")]
	public double SecondaryFy { get; set; } = 240.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Giới hạn bền fu")]
	public double SecondaryFu { get; set; } = 380.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Ép mặt fcb (tra C.5)")]
	public double SecondaryFcb { get; set; } = 513.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Đầu dầm từ mặt hàn x")]
	public double BeamStart { get; set; } = 106.0;

	[FinPlateInputFieldAttribute("2. Dầm phụ (mm, MPa)", "Tâm dầm phụ cao hơn bản mã")]
	public double SecondaryZ { get; set; }

	public string PlateSteelGrade { get; set; } = "SS400";

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Chiều cao h")]
	public double PlateH { get; set; } = 150.0;

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Chiều vươn từ mặt hàn b")]
	public double PlateB { get; set; } = 190.0;

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Chiều dày t")]
	public double PlateT { get; set; } = 8.0;

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Giới hạn chảy fy")]
	public double PlateFy { get; set; } = 240.0;

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Giới hạn bền fu")]
	public double PlateFu { get; set; } = 380.0;

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Ép mặt fcb (tra C.5)")]
	public double PlateFcb { get; set; } = 513.0;

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Hệ số vật liệu γm")]
	public double GammaM { get; set; } = 1.05;

	[FinPlateInputFieldAttribute("3. Bản mã chữ nhật (mm, MPa)", "Hệ số làm việc γc")]
	public double GammaC { get; set; } = 1.0;

	public string BoltPreset { get; set; } = "M16-8.8";

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Đường kính d (mm)")]
	public double BoltD { get; set; } = 16.0;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Đường kính lỗ d0 (mm)")]
	public double HoleD { get; set; } = 18.0;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Diện tích cắt Ab (mm²)")]
	public double BoltArea { get; set; } = 201.0;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Cường độ cắt fvb (MPa)")]
	public double BoltFv { get; set; } = 332.0;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Hệ số làm việc γb")]
	public double GammaB { get; set; } = 0.9;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Số hàng đứng")]
	public int Rows { get; set; } = 2;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Số cột ngang")]
	public int Columns { get; set; } = 1;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Bước đứng p (mm)")]
	public double Pitch { get; set; } = 70.0;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Bước ngang g (mm)")]
	public double Gauge { get; set; } = 60.0;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Mép trên eT (mm)")]
	public double EdgeTop { get; set; } = 40.0;

	[FinPlateInputFieldAttribute("4. Bu lông thường, lỗ tròn B", "Mép ngoài eR (mm)")]
	public double EdgeRight { get; set; } = 40.0;

	public double EdgeBottom => Math.Max(0.0, PlateH - EdgeTop - (double)(Rows - 1) * Pitch);

	public string WeldMethod { get; set; } = "Hàn tay";

	public string WeldRodGrade { get; set; } = "N42";

	[FinPlateInputFieldAttribute("5. Hai đường hàn đứng (mm, MPa)", "Cạnh hàn kf (không phải họng)")]
	public double WeldK { get; set; } = 6.0;

	[FinPlateInputFieldAttribute("5. Hai đường hàn đứng (mm, MPa)", "Chiều dài thực mỗi đường")]
	public double WeldL { get; set; } = 140.0;

	[FinPlateInputFieldAttribute("5. Hai đường hàn đứng (mm, MPa)", "Chiều dài giảm mỗi đường")]
	public double WeldDeduction { get; set; } = 10.0;

	[FinPlateInputFieldAttribute("5. Hai đường hàn đứng (mm, MPa)", "Hệ số βf")]
	public double BetaF { get; set; } = 0.7;

	[FinPlateInputFieldAttribute("5. Hai đường hàn đứng (mm, MPa)", "Hệ số βz")]
	public double BetaZ { get; set; } = 1.0;

	[FinPlateInputFieldAttribute("5. Hai đường hàn đứng (mm, MPa)", "Cường độ kim loại hàn fwf")]
	public double WeldF { get; set; } = 180.0;

	[FinPlateInputFieldAttribute("5. Hai đường hàn đứng (mm, MPa)", "Hệ số làm việc hàn γwf")]
	public double GammaW { get; set; } = 1.0;

	[FinPlateInputFieldAttribute("6. Điểm đặt tải, x→ / y↑ (mm)", "x tải đo từ mặt hàn")]
	public double LoadX { get; set; }

	[FinPlateInputFieldAttribute("6. Điểm đặt tải, x→ / y↑ (mm)", "y tải đo từ tâm bản mã")]
	public double LoadY { get; set; }

	[FinPlateInputFieldAttribute("7. Sức chịu tải kiểm tra riêng", "Dầm chính: NRd (kN), 0=chưa có")]
	public double PrimaryNRd { get; set; }

	[FinPlateInputFieldAttribute("7. Sức chịu tải kiểm tra riêng", "Dầm chính: VRd (kN)")]
	public double PrimaryVRd { get; set; }

	[FinPlateInputFieldAttribute("7. Sức chịu tải kiểm tra riêng", "Dầm chính: MRd (kNm)")]
	public double PrimaryMRd { get; set; }

	[FinPlateInputFieldAttribute("7. Sức chịu tải kiểm tra riêng", "Ổn định bản: σRd (MPa)")]
	public double StabilityStressRd { get; set; }

	public void ApplyConnectionSettingsFrom(FinPlateInput src)
	{
		if (src != null)
		{
			HostType = src.HostType;
			CheckBlockShearAisc = src.CheckBlockShearAisc;
			PlateSteelGrade = src.PlateSteelGrade;
			PlateH = src.PlateH;
			PlateB = src.PlateB;
			PlateT = src.PlateT;
			PlateFy = src.PlateFy;
			PlateFu = src.PlateFu;
			PlateFcb = src.PlateFcb;
			GammaM = src.GammaM;
			GammaC = src.GammaC;
			BoltPreset = src.BoltPreset;
			BoltD = src.BoltD;
			HoleD = src.HoleD;
			BoltArea = src.BoltArea;
			BoltFv = src.BoltFv;
			GammaB = src.GammaB;
			Rows = src.Rows;
			Columns = src.Columns;
			Pitch = src.Pitch;
			Gauge = src.Gauge;
			EdgeTop = src.EdgeTop;
			EdgeRight = src.EdgeRight;
			WeldMethod = src.WeldMethod;
			WeldRodGrade = src.WeldRodGrade;
			WeldK = src.WeldK;
			WeldL = src.WeldL;
			WeldDeduction = src.WeldDeduction;
			BetaF = src.BetaF;
			BetaZ = src.BetaZ;
			WeldF = src.WeldF;
			GammaW = src.GammaW;
			LoadX = src.LoadX;
			LoadY = src.LoadY;
			PrimaryNRd = src.PrimaryNRd;
			PrimaryVRd = src.PrimaryVRd;
			PrimaryMRd = src.PrimaryMRd;
			StabilityStressRd = src.StabilityStressRd;
			ReviewReference = src.ReviewReference;
		}
	}

	public FinPlateInput Copy()
	{
		return (FinPlateInput)MemberwiseClone();
	}

	internal static bool ib9KX96MSw3Ouu31wfub()
	{
		return HewNat6MyBjojlDs8mP3 == null;
	}
}
