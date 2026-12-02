using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public static class SeismicCheckCalculator
{
	internal static object ajY8Y26K77TTXM5k8f0F;

	public static bool L4iNcd7Hxhm(double double_0)
	{
		if (double.IsNaN(double_0))
		{
			return false;
		}
		return !double.IsInfinity(double_0);
	}

	public static void sZYNcpHyhOC(double double_0, string string_0)
	{
		if (!L4iNcd7Hxhm(double_0) || double_0 <= 0.0)
		{
			throw new ArgumentException(string_0 + " phải là số hữu hạn lớn hơn 0.");
		}
	}

	public static double Limit(string kind, string ductility)
	{
		if (ductility != "DCM" && ductility != "DCH")
		{
			throw new ArgumentException("DCL không áp dụng giới hạn DCM/DCH.");
		}
		if (kind == "Vách")
		{
			if (!(ductility == "DCM"))
			{
				return 0.35;
			}
			return 0.4;
		}
		if (!(ductility == "DCM"))
		{
			return 0.55;
		}
		return 0.65;
	}

	public static NormalizedAxialForceResult Axial(SeismicMemberItem member, IEnumerable<MemberAxialForceRecord> samples, SeismicMaterialItem material, string ductility, bool compressionPositive)
	{
		NormalizedAxialForceResult normalizedAxialForceResult2 = new NormalizedAxialForceResult
		{
			Story = member.Story,
			Id = member.Id,
			Label = member.Label,
			Section = member.Section,
			Material = member.Material,
			Status = "CHƯA ĐỦ DỮ LIỆU"
		};
		try
		{
			if (!string.IsNullOrEmpty(member.Error))
			{
				throw new ArgumentException(member.Error);
			}
			if (ductility == "DCL")
			{
				normalizedAxialForceResult2.Status = "KHÔNG ÁP DỤNG";
				normalizedAxialForceResult2.Detail = "DCL: không tự gán giới hạn DCM/DCH.";
				return normalizedAxialForceResult2;
			}
			double num = Limit(member.Kind, ductility);
			if (material == null)
			{
				throw new ArgumentException("Chưa ánh xạ vật liệu.");
			}
			if (material.UseSource && !string.IsNullOrEmpty(material.SourceError))
			{
				throw new ArgumentException(material.SourceError);
			}
			if (!(material.Mode == "EN 1992"))
			{
				if (material.Mode != "TCVN 5574 (Rb)" && material.Mode != "fcd trực tiếp")
				{
					throw new ArgumentException("Cơ sở vật liệu không hợp lệ.");
				}
			}
			else
			{
				sZYNcpHyhOC(material.Fck, "fck");
				sZYNcpHyhOC(material.Alpha, "alpha_cc");
				sZYNcpHyhOC(material.Gamma, "gamma_c");
			}
			double strength = material.Strength;
			if (!L4iNcd7Hxhm(strength) || strength <= 0.0)
			{
				material.VAhNNmBS9GN(material.Mode);
				strength = material.Strength;
			}
			sZYNcpHyhOC(strength, "Cường độ");
			List<MemberAxialForceRecord> list = samples.ToList();
			if (list.Count == 0)
			{
				throw new ArgumentException("Không có kết quả nội lực.");
			}
			foreach (MemberAxialForceRecord item in list)
			{
				if (string.IsNullOrEmpty(item.Error))
				{
					sZYNcpHyhOC(item.Area, "Ac");
					if (L4iNcd7Hxhm(item.RawKn))
					{
						double num2 = Math.Max(0.0, (!compressionPositive) ? (0.0 - item.RawKn) : item.RawKn);
						double num3 = item.Area * strength * 1000.0;
						sZYNcpHyhOC(num3, "Ac × cường độ");
						double num4 = num2 / num3;
						if (L4iNcd7Hxhm(num4))
						{
							if (!normalizedAxialForceResult2.Nu.HasValue || !(num4 <= normalizedAxialForceResult2.Nu.Value))
							{
								normalizedAxialForceResult2.Case = item.Case;
								normalizedAxialForceResult2.Position = item.Position;
								normalizedAxialForceResult2.Step = item.Step;
								normalizedAxialForceResult2.RawKn = item.RawKn;
								normalizedAxialForceResult2.Compression = num2;
								normalizedAxialForceResult2.Area = item.Area;
								normalizedAxialForceResult2.Strength = strength;
								normalizedAxialForceResult2.Nu = num4;
								normalizedAxialForceResult2.Limit = num;
								normalizedAxialForceResult2.Utilization = num4 / num;
							}
							continue;
						}
						throw new ArgumentException("Tỷ số nén không hữu hạn.");
					}
					throw new ArgumentException("Lực dọc không hữu hạn.");
				}
				throw new ArgumentException(item.Case + ": " + item.Error);
			}
			normalizedAxialForceResult2.Status = ((!(normalizedAxialForceResult2.Nu <= num)) ? "KHÔNG ĐẠT" : "ĐẠT");
			normalizedAxialForceResult2.Detail = $"{member.Kind} {member.Story}/{member.Label} [{member.Id}]\n{normalizedAxialForceResult2.Case}; {normalizedAxialForceResult2.Position}; {normalizedAxialForceResult2.Step}\nNén {((!compressionPositive) ? "âm" : "dương")}; NEd = {normalizedAxialForceResult2.Compression:0.###} kN\nνd = {normalizedAxialForceResult2.Compression:0.###} / ({normalizedAxialForceResult2.Area:0.###} × {strength:0.###} × 1000) = {normalizedAxialForceResult2.Nu:0.000}\n{ductility}: giới hạn {num:0.000}; U = {normalizedAxialForceResult2.Utilization:0.000}\n{material.Description}\n" + "Chỉ kết luận điều kiện lực dọc tương đối trên tập cột/vách và tổ hợp đã chọn.";
		}
		catch (ArgumentException ex)
		{
			normalizedAxialForceResult2.Status = "CHƯA ĐỦ DỮ LIỆU";
			normalizedAxialForceResult2.Detail = ex.Message;
			double? nu = (normalizedAxialForceResult2.Utilization = null);
			normalizedAxialForceResult2.Nu = nu;
		}
		return normalizedAxialForceResult2;
	}

	public static PDeltaCheckResult Delta(StoryDeltaInput input, string direction, double qd, bool alreadyDesign)
	{
		PDeltaCheckResult pDeltaCheckResult2 = new PDeltaCheckResult
		{
			Story = input.Story,
			Elevation = input.Elevation,
			Direction = direction,
			Ptot = input.Ptot,
			Height = input.Height,
			Dre = ((direction == "X") ? input.DreX : input.DreY),
			Vtot = ((!(direction == "X")) ? input.Vy : input.Vx),
			Qd = (alreadyDesign ? 1.0 : qd),
			Status = "CHƯA ĐỦ DỮ LIỆU"
		};
		try
		{
			if (!string.IsNullOrEmpty(input.Error))
			{
				throw new ArgumentException(input.Error);
			}
			sZYNcpHyhOC(pDeltaCheckResult2.Ptot, "Ptot");
			sZYNcpHyhOC(pDeltaCheckResult2.Height, "h");
			sZYNcpHyhOC(pDeltaCheckResult2.Vtot, "Vtot");
			sZYNcpHyhOC(pDeltaCheckResult2.Qd, "qd");
			if (!L4iNcd7Hxhm(pDeltaCheckResult2.Dre) || !(pDeltaCheckResult2.Dre >= 0.0))
			{
				throw new ArgumentException("Chuyển vị lệch tầng phải hữu hạn và không âm.");
			}
			double num = pDeltaCheckResult2.Ptot / pDeltaCheckResult2.Vtot * (pDeltaCheckResult2.Dre / (pDeltaCheckResult2.Height * 1000.0)) * pDeltaCheckResult2.Qd;
			if (!L4iNcd7Hxhm(num))
			{
				throw new ArgumentException("Theta không hữu hạn.");
			}
			pDeltaCheckResult2.Theta = num;
			if (num > 0.1)
			{
				if (num > 0.2)
				{
					if (num > 0.3)
					{
						pDeltaCheckResult2.Status = "VƯỢT GIỚI HẠN 0,30";
					}
					else
					{
						pDeltaCheckResult2.Status = "CẦN PHÂN TÍCH BẬC HAI";
					}
				}
				else
				{
					pDeltaCheckResult2.Status = "KHUẾCH ĐẠI GẦN ĐÚNG";
					pDeltaCheckResult2.Amplification = 1.0 / (1.0 - num);
				}
			}
			else
			{
				pDeltaCheckResult2.Status = "BỎ QUA BẬC HAI";
				pDeltaCheckResult2.Amplification = 1.0;
			}
			pDeltaCheckResult2.Detail = $"{input.Story} / {direction}; Ptot: {input.GravityCase}; động đất: {((direction == "X") ? input.XCase : input.YCase)}\nθ = ({pDeltaCheckResult2.Ptot:0.###} × {pDeltaCheckResult2.Qd:0.###} × {pDeltaCheckResult2.Dre:0.000}) / ({pDeltaCheckResult2.Vtot:0.###} × {pDeltaCheckResult2.Height:0.###} × 1000) = {num:0.000}\n{pDeltaCheckResult2.Status}; hệ số gần đúng: {((!pDeltaCheckResult2.Amplification.HasValue) ? "không áp dụng" : pDeltaCheckResult2.Amplification.Value.ToString("0.000"))}\n{input.Provenance}\nPtot là tổng tải trọng đứng tại tầng và phía trên; không cộng dồn lại lực cắt đứng tầng.";
		}
		catch (ArgumentException ex)
		{
			pDeltaCheckResult2.Theta = null;
			pDeltaCheckResult2.Detail = ex.Message;
		}
		return pDeltaCheckResult2;
	}

	internal static bool YQcuAf6KOKPjZD2Uq21P()
	{
		return ajY8Y26K77TTXM5k8f0F == null;
	}
}
