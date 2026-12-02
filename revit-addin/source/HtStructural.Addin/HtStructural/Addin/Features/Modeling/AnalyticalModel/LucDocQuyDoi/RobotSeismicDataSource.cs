using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public sealed class RobotSeismicDataSource : ISeismicDataSource, IDisposable
{
	private object QvjNTw8SXxV;

	private object Y92NTQWtXQ9;

	private object ugtNT6SFV3l;

	private readonly List<Tuple<int, string, double, double>> fYxNTrFxFMo = new List<Tuple<int, string, double, double>>();

	[CompilerGenerated]
	private string IvwNTX6FoO8;

	[CompilerGenerated]
	private readonly List<SeismicLoadCaseItem> ryxNT0OnL0e = new List<SeismicLoadCaseItem>();

	[CompilerGenerated]
	private readonly List<SeismicMemberItem> AdYNT2LwGEs = new List<SeismicMemberItem>();

	internal static object ThHFtf6Kk8rAgta9q4lV;

	public string ModelName
	{
		[CompilerGenerated]
		get
		{
			return IvwNTX6FoO8;
		}
		[CompilerGenerated]
		private set
		{
			IvwNTX6FoO8 = value;
		}
	}

	public List<SeismicLoadCaseItem> Cases
	{
		[CompilerGenerated]
		get
		{
			return ryxNT0OnL0e;
		}
	}

	public List<SeismicMemberItem> Members
	{
		[CompilerGenerated]
		get
		{
			return AdYNT2LwGEs;
		}
	}

	private static double D(object o, string p)
	{
		return ComLateBindingHelper.Number(ComLateBindingHelper.Get(o, p));
	}

	private static int I(object o, string p)
	{
		return Convert.ToInt32(ComLateBindingHelper.Get(o, p));
	}

	private static string S(object o, string p)
	{
		return Convert.ToString(ComLateBindingHelper.Get(o, p), CultureInfo.InvariantCulture);
	}

	public void Connect()
	{
		try
		{
			QvjNTw8SXxV = ComLateBindingHelper.Active("Robot.Application");
		}
		catch (COMException)
		{
			int num = 0;
			Process[] processesByName = Process.GetProcessesByName("robot");
			foreach (Process process in processesByName)
			{
				using (process)
				{
					if (process.MainWindowHandle != IntPtr.Zero)
					{
						num++;
					}
				}
			}
			if (num != 1)
			{
				throw new InvalidOperationException("Hãy mở đúng một cửa sổ Robot có mô hình đã lưu, cùng mức quyền với Revit, rồi kết nối lại.");
			}
			Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (typeFromProgID == null)
			{
				throw new InvalidOperationException("Robot chưa đăng ký COM API.");
			}
			QvjNTw8SXxV = Activator.CreateInstance(typeFromProgID);
			if (I(QvjNTw8SXxV, "Visible") == 0)
			{
				throw new InvalidOperationException("COM không trả về phiên Robot có giao diện. Không đọc mô hình ẩn.");
			}
		}
		Y92NTQWtXQ9 = ComLateBindingHelper.Get(QvjNTw8SXxV, "Project");
		ugtNT6SFV3l = ComLateBindingHelper.Get(Y92NTQWtXQ9, "Structure");
		ModelName = S(Y92NTQWtXQ9, "FileName");
		if (!string.IsNullOrWhiteSpace(ModelName))
		{
			object obj = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Cases"), "GetAll");
			for (int j = 1; j <= I(obj, "Count"); j++)
			{
				object o = ComLateBindingHelper.eAFNTn7xW0T(obj, "Get", j);
				Cases.Add(new SeismicLoadCaseItem
				{
					Key = I(o, "Number").ToString(CultureInfo.InvariantCulture),
					Name = I(o, "Number") + " - " + S(o, "Name"),
					IsCombo = (I(o, "Type") != 0)
				});
			}
			object obj2 = ComLateBindingHelper.Get(ugtNT6SFV3l, "Storeys");
			for (int k = 1; k <= I(obj2, "Count"); k++)
			{
				object o2 = ComLateBindingHelper.eAFNTn7xW0T(obj2, "Get", k);
				fYxNTrFxFMo.Add(Tuple.Create(k, S(o2, "Name"), D(o2, "Level"), D(o2, "Height")));
			}
			object obj3 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Bars"), "GetAll");
			object object_ = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Selections"), "Get", 1);
			for (int l = 1; l <= I(obj3, "Count"); l++)
			{
				object obj4 = ComLateBindingHelper.eAFNTn7xW0T(obj3, "Get", l);
				int num2 = I(obj4, "Number");
				object o3 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Nodes"), "Get", I(obj4, "StartNode"));
				object o4 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Nodes"), "Get", I(obj4, "EndNode"));
				if (!(Math.Abs(D(o3, "X") - D(o4, "X")) <= 0.01) || Math.Abs(D(o3, "Y") - D(o4, "Y")) > 0.01 || Math.Abs(D(o3, "Z") - D(o4, "Z")) < 0.1)
				{
					continue;
				}
				SeismicMemberItem seismicMemberItem = new SeismicMemberItem();
				seismicMemberItem.Id = num2.ToString(CultureInfo.InvariantCulture);
				seismicMemberItem.Label = S(obj4, "Name");
				seismicMemberItem.Story = Story(Math.Min(D(o3, "Z"), D(o4, "Z")));
				seismicMemberItem.SourceSelected = Convert.ToBoolean(ComLateBindingHelper.eAFNTn7xW0T(object_, "Contains", num2));
				SeismicMemberItem seismicMemberItem2 = seismicMemberItem;
				Members.Add(seismicMemberItem2);
				try
				{
					object obj5 = ComLateBindingHelper.eAFNTn7xW0T(obj4, "GetLabel", 3);
					object obj6 = ComLateBindingHelper.Get(obj5, "Data");
					seismicMemberItem2.Section = S(obj5, "Name");
					if (Convert.ToBoolean(ComLateBindingHelper.Get(obj6, "IsConcrete")))
					{
						if (I(obj6, "NonstdCount") <= 1)
						{
							seismicMemberItem2.Material = S(obj6, "MaterialName");
							if (Convert.ToBoolean(ComLateBindingHelper.eAFNTn7xW0T(obj4, "HasLabel", 8)))
							{
								seismicMemberItem2.Material = Convert.ToString(ComLateBindingHelper.eAFNTn7xW0T(obj4, "GetLabelName", 8));
							}
							seismicMemberItem2.Area = ComLateBindingHelper.Number(ComLateBindingHelper.eAFNTn7xW0T(obj6, "GetValue", 0));
							seismicMemberItem2.TopArea = seismicMemberItem2.Area;
							seismicMemberItem2.Depth = ComLateBindingHelper.Number(ComLateBindingHelper.eAFNTn7xW0T(obj6, "GetValue", 12));
							seismicMemberItem2.Width = ComLateBindingHelper.Number(ComLateBindingHelper.eAFNTn7xW0T(obj6, "GetValue", 13));
							SeismicCheckCalculator.sZYNcpHyhOC(seismicMemberItem2.Area, "Ac");
							continue;
						}
						throw new InvalidOperationException("Chưa hỗ trợ tiết diện biến đổi.");
					}
					throw new InvalidOperationException("Tiết diện không phải bê tông.");
				}
				catch (Exception ex2)
				{
					seismicMemberItem2.Error = ex2.Message;
				}
			}
			object obj7 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Objects"), "GetAll");
			for (int m = 1; m <= I(obj7, "Count"); m++)
			{
				object obj8 = ComLateBindingHelper.eAFNTn7xW0T(obj7, "Get", m);
				if (I(obj8, "StructuralType") != 5)
				{
					continue;
				}
				SeismicMemberItem seismicMemberItem3 = new SeismicMemberItem
				{
					Kind = "Vách",
					Id = I(obj8, "Number").ToString(CultureInfo.InvariantCulture),
					Label = S(obj8, "Name")
				};
				Members.Add(seismicMemberItem3);
				try
				{
					object obj9 = ComLateBindingHelper.eAFNTn7xW0T(obj8, "GetLabel", 11);
					object obj10 = ComLateBindingHelper.Get(obj9, "Data");
					seismicMemberItem3.Section = S(obj9, "Name");
					seismicMemberItem3.Material = S(obj10, "MaterialName");
					if (I(obj10, "ThicknessType") == 0)
					{
						object o5 = ComLateBindingHelper.Get(obj10, "Data");
						if (I(o5, "Type") == 0)
						{
							seismicMemberItem3.Width = D(o5, "ThickConst");
							SeismicCheckCalculator.sZYNcpHyhOC(seismicMemberItem3.Width, "Chiều dày vách");
							if (I(ComLateBindingHelper.Get(ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Labels"), "Get", 8, seismicMemberItem3.Material), "Data"), "Type") != 2)
							{
								throw new InvalidOperationException("Vật liệu vách không phải bê tông.");
							}
							seismicMemberItem3.Story = "Panel " + seismicMemberItem3.Id;
							continue;
						}
						throw new InvalidOperationException("Vách thay đổi chiều dày chưa được hỗ trợ.");
					}
					throw new InvalidOperationException("Vách nhiều lớp chưa được hỗ trợ.");
				}
				catch (Exception ex3)
				{
					seismicMemberItem3.Error = ex3.Message;
				}
			}
			return;
		}
		throw new InvalidOperationException("Hãy lưu mô hình Robot trước khi kết nối.");
	}

	private string Story(double baseZ)
	{
		List<Tuple<int, string, double, double>> list = fYxNTrFxFMo.Where((Tuple<int, string, double, double> x) => Math.Abs(x.Item3 - baseZ) < 0.02).ToList();
		if (list.Count == 1)
		{
			return list[0].Item2;
		}
		return "Z=" + baseZ.ToString("G8", CultureInfo.InvariantCulture) + " m";
	}

	public void a85hwMPG0eA()
	{
		if (Y92NTQWtXQ9 == null || S(ComLateBindingHelper.Get(QvjNTw8SXxV, "Project"), "FileName") != ModelName)
		{
			throw new InvalidOperationException("Mô hình Robot đã đổi. Hãy kết nối lại.");
		}
		if (I(ComLateBindingHelper.Get(ugtNT6SFV3l, "Results"), "Status") == 1)
		{
			object obj = ComLateBindingHelper.Get(ugtNT6SFV3l, "Storeys");
			if (I(obj, "Count") == fYxNTrFxFMo.Count)
			{
				{
					foreach (Tuple<int, string, double, double> item in fYxNTrFxFMo)
					{
						object o = ComLateBindingHelper.eAFNTn7xW0T(obj, "Get", item.Item1);
						if (S(o, "Name") != item.Item2 || Math.Abs(D(o, "Level") - item.Item3) > 1E-08 || Math.Abs(D(o, "Height") - item.Item4) > 1E-08)
						{
							throw new InvalidOperationException("Hình học tầng Robot đã đổi. Kết nối lại.");
						}
					}
					return;
				}
			}
			throw new InvalidOperationException("Danh sách tầng Robot đã đổi. Kết nối lại.");
		}
		throw new InvalidOperationException("Robot chưa có kết quả hiện hành. Hãy phân tích lại.");
	}

	private void r3mNTGdp1Ng(SeismicMemberItem i4uM3KNjFixIn7oZAwt8_0)
	{
		int num = int.Parse(i4uM3KNjFixIn7oZAwt8_0.Id, CultureInfo.InvariantCulture);
		if (!(i4uM3KNjFixIn7oZAwt8_0.Kind == "Cột"))
		{
			object obj = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Objects"), "Get", num);
			object obj2 = ComLateBindingHelper.Get(ComLateBindingHelper.eAFNTn7xW0T(obj, "GetLabel", 11), "Data");
			if (I(obj, "StructuralType") != 5 || I(obj2, "ThicknessType") != 0 || S(obj2, "MaterialName") != i4uM3KNjFixIn7oZAwt8_0.Material)
			{
				throw new InvalidOperationException("Loại vách/vật liệu đã đổi. Kết nối lại.");
			}
			object o = ComLateBindingHelper.Get(obj2, "Data");
			if (I(o, "Type") != 0 || Math.Abs(D(o, "ThickConst") - i4uM3KNjFixIn7oZAwt8_0.Width) > 1E-08)
			{
				throw new InvalidOperationException("Chiều dày vách đã đổi. Kết nối lại.");
			}
			return;
		}
		object object_ = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Bars"), "Get", num);
		object obj3 = ComLateBindingHelper.eAFNTn7xW0T(object_, "GetLabel", 3);
		object obj4 = ComLateBindingHelper.Get(obj3, "Data");
		string text = S(obj4, "MaterialName");
		if (Convert.ToBoolean(ComLateBindingHelper.eAFNTn7xW0T(object_, "HasLabel", 8)))
		{
			text = Convert.ToString(ComLateBindingHelper.eAFNTn7xW0T(object_, "GetLabelName", 8));
		}
		double num2 = ComLateBindingHelper.Number(ComLateBindingHelper.eAFNTn7xW0T(obj4, "GetValue", 0));
		if (S(obj3, "Name") != i4uM3KNjFixIn7oZAwt8_0.Section || text != i4uM3KNjFixIn7oZAwt8_0.Material || !Convert.ToBoolean(ComLateBindingHelper.Get(obj4, "IsConcrete")) || I(obj4, "NonstdCount") > 1 || Math.Abs(num2 - i4uM3KNjFixIn7oZAwt8_0.Area) > Math.Max(1E-10, i4uM3KNjFixIn7oZAwt8_0.Area * 1E-08))
		{
			throw new InvalidOperationException("Tiết diện/vật liệu Robot đã đổi. Kết nối và ánh xạ lại.");
		}
	}

	private void orjNTh6C33W(int int_0, HashSet<int> hashSet_0)
	{
		if (hashSet_0.Add(int_0))
		{
			try
			{
				object obj = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Cases"), "Get", int_0);
				switch (I(obj, "Type"))
				{
				default:
					throw new InvalidOperationException("Chưa hỗ trợ tổ hợp quy phạm/mobile nhiều thành phần.");
				case 0:
				{
					int num = I(obj, "AnalizeType");
					if (num != 1 && num != 9)
					{
						throw new InvalidOperationException("Chỉ hỗ trợ case tĩnh tuyến tính/ELF; case động, nhiều thành phần cần tách tổ hợp đã kiểm chứng.");
					}
					break;
				}
				case 1:
				{
					if (I(obj, "Quadratic") != 0)
					{
						throw new InvalidOperationException("Chưa hỗ trợ tổ hợp bậc hai/phổ qua đường đọc này.");
					}
					object obj2 = ComLateBindingHelper.Get(obj, "CaseFactors");
					if (I(obj2, "Count") == 0)
					{
						throw new InvalidOperationException("Tổ hợp trống.");
					}
					for (int i = 1; i <= I(obj2, "Count"); i++)
					{
						orjNTh6C33W(I(ComLateBindingHelper.eAFNTn7xW0T(obj2, "Get", i), "CaseNumber"), hashSet_0);
					}
					break;
				}
				}
				return;
			}
			finally
			{
				hashSet_0.Remove(int_0);
			}
		}
		throw new InvalidOperationException("Tổ hợp lặp vòng.");
	}

	public List<MemberAxialForceRecord> DI5hw9GkRXJ(List<SeismicMemberItem> list_3, List<SeismicLoadCaseItem> list_4)
	{
		a85hwMPG0eA();
		List<MemberAxialForceRecord> list = new List<MemberAxialForceRecord>();
		foreach (SeismicMemberItem item in list_3)
		{
			foreach (SeismicLoadCaseItem item2 in list_4)
			{
				try
				{
					int num = int.Parse(item.Id, CultureInfo.InvariantCulture);
					int num2 = int.Parse(item2.Key, CultureInfo.InvariantCulture);
					orjNTh6C33W(num2, new HashSet<int>());
					if (string.IsNullOrEmpty(item.Error))
					{
						r3mNTGdp1Ng(item);
						if (!(item.Kind == "Cột"))
						{
							object object_ = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Objects"), "Get", num);
							int[] array = new int[2] { 1, 3 };
							foreach (int num3 in array)
							{
								object o = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ComLateBindingHelper.Get(ugtNT6SFV3l, "Results"), "FiniteElems"), "Reduced", num, num3, num2);
								double num4 = D(o, "Length");
								double num5 = D(o, "Height");
								SeismicCheckCalculator.sZYNcpHyhOC(num4, "Chiều dài mặt cắt");
								SeismicCheckCalculator.sZYNcpHyhOC(num5, "Chiều cao vách");
								double num6 = ComLateBindingHelper.Number(ComLateBindingHelper.eAFNTn7xW0T(object_, "CalcArea"));
								if (Math.Abs(num6 - num4 * num5) <= Math.Max(0.0001, num6 * 0.001))
								{
									object o2 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Nodes"), "Get", I(o, "NodeLeftBottom"));
									object o3 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Nodes"), "Get", I(o, "NodeRightBottom"));
									object o4 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ugtNT6SFV3l, "Nodes"), "Get", I(o, "NodeLeftTop"));
									if (!(Math.Abs(D(o2, "Z") - D(o3, "Z")) <= 0.001) || !(Math.Abs(D(o4, "Z") - D(o2, "Z") - num5) <= 0.01))
									{
										throw new InvalidOperationException("Trục mặt cắt vách chưa phù hợp phương đứng toàn cục.");
									}
									item.Story = Story(D(o2, "Z"));
									item.Depth = num4;
									double area = (item.TopArea = item.Width * num4);
									item.Area = area;
									list.Add(new MemberAxialForceRecord
									{
										Member = item,
										Case = item2.Key,
										RawKn = D(o, "NX") / 1000.0,
										Area = item.Area,
										Position = ((num3 != 1) ? "Top" : "Bottom"),
										Step = "Reduced.NX; cần xác nhận dấu lực vách"
									});
									continue;
								}
								throw new InvalidOperationException("Vách không chữ nhật/ có lỗ: cần tích phân mặt cắt riêng.");
							}
							continue;
						}
						object obj = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(QvjNTw8SXxV, "CmpntFactory"), "Create", 42);
						try
						{
							ComLateBindingHelper.I1cNTsvhhic(obj, "ValueType", 165);
							ComLateBindingHelper.I1cNTsvhhic(obj, "BarDivision", 100);
							object object_2 = ComLateBindingHelper.Get(obj, "Selection");
							ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.eAFNTn7xW0T(object_2, "Get", 1), "FromText", item.Id);
							ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.eAFNTn7xW0T(object_2, "Get", 2), "FromText", item2.Key);
							string[] array2 = new string[2] { "MinValue", "MaxValue" };
							foreach (string text in array2)
							{
								object obj2 = ComLateBindingHelper.eAFNTn7xW0T(ComLateBindingHelper.Get(ComLateBindingHelper.Get(ugtNT6SFV3l, "Results"), "Extremes"), text, obj);
								if (Convert.ToBoolean(ComLateBindingHelper.Get(obj2, "IsAvailable")))
								{
									list.Add(new MemberAxialForceRecord
									{
										Member = item,
										Case = item2.Key,
										RawKn = D(obj2, "Value") / 1000.0,
										Area = item.Area,
										Position = "x/L=" + D(obj2, "Position").ToString("G12", CultureInfo.InvariantCulture),
										Step = text + "; component=" + I(obj2, "CaseCmpnt") + "; API 100 phân đoạn"
									});
									continue;
								}
								throw new InvalidOperationException("Không có cực trị lực dọc.");
							}
						}
						finally
						{
							ComLateBindingHelper.Release(obj);
						}
						continue;
					}
					throw new InvalidOperationException(item.Error);
				}
				catch (Exception ex)
				{
					list.Add(new MemberAxialForceRecord
					{
						Member = item,
						Case = item2.Key,
						Error = ex.Message
					});
				}
			}
		}
		return list;
	}

	public List<StoryDeltaInput> B7QhwxWSg7d(SeismicLoadCaseItem seismicLoadCaseItem_0, SeismicLoadCaseItem seismicLoadCaseItem_1, SeismicLoadCaseItem seismicLoadCaseItem_2)
	{
		a85hwMPG0eA();
		int num = int.Parse(seismicLoadCaseItem_0.Key);
		int num2 = int.Parse(seismicLoadCaseItem_1.Key);
		int num3 = int.Parse(seismicLoadCaseItem_2.Key);
		int[] array = new int[3] { num, num2, num3 };
		foreach (int int_ in array)
		{
			orjNTh6C33W(int_, new HashSet<int>());
		}
		List<StoryDeltaInput> list = new List<StoryDeltaInput>();
		object object_ = ComLateBindingHelper.Get(ComLateBindingHelper.Get(ugtNT6SFV3l, "Results"), "Storeys");
		foreach (Tuple<int, string, double, double> item in fYxNTrFxFMo)
		{
			StoryDeltaInput storyDeltaInput = new StoryDeltaInput
			{
				Story = item.Item2,
				Height = item.Item4,
				Elevation = item.Item3 + item.Item4,
				GravityCase = seismicLoadCaseItem_0.Name,
				XCase = seismicLoadCaseItem_1.Name,
				YCase = seismicLoadCaseItem_2.Name
			};
			list.Add(storyDeltaInput);
			try
			{
				object o = ComLateBindingHelper.eAFNTn7xW0T(object_, "ReducedForces", item.Item1, num);
				object o2 = ComLateBindingHelper.eAFNTn7xW0T(object_, "ReducedForces", item.Item1, num2);
				object o3 = ComLateBindingHelper.eAFNTn7xW0T(object_, "ReducedForces", item.Item1, num3);
				object o4 = ComLateBindingHelper.eAFNTn7xW0T(object_, "Displacements", item.Item1, num2);
				object o5 = ComLateBindingHelper.eAFNTn7xW0T(object_, "Displacements", item.Item1, num3);
				storyDeltaInput.Ptot = Math.Abs(D(o, "FZ")) / 1000.0;
				storyDeltaInput.Vx = Math.Abs(D(o2, "FX")) / 1000.0;
				storyDeltaInput.Vy = Math.Abs(D(o3, "FY")) / 1000.0;
				storyDeltaInput.DreX = Math.Abs(D(o4, "DrUX")) * 1000.0;
				storyDeltaInput.DreY = Math.Abs(D(o5, "DrUY")) * 1000.0;
				storyDeltaInput.Provenance = "Robot Storeys.ReducedForces: N → kN; Displacements.DrUX/DrUY: m → mm. Kiểm tra định nghĩa tầng/các đối tượng tầng trước khi chấp nhận.";
			}
			catch (Exception ex)
			{
				storyDeltaInput.Error = ex.Message;
			}
		}
		if (list.Count == 0)
		{
			throw new InvalidOperationException("Robot chưa định nghĩa tầng.");
		}
		return list;
	}

	public List<SeismicComboItem> kjvhwmncZmu()
	{
		List<SeismicComboItem> list = new List<SeismicComboItem>();
		try
		{
			a85hwMPG0eA();
			ComLateBindingHelper.Get(ugtNT6SFV3l, "Cases");
			foreach (SeismicLoadCaseItem item in Cases.Where((SeismicLoadCaseItem x) => x.IsCombo))
			{
				SeismicComboItem hxHUn8NcfkJ0jvdgF1Z7 = new SeismicComboItem
				{
					Name = item.Name,
					ComboType = "Tổ hợp Robot",
					Status = "Có thể dùng",
					EvaluationReason = "Đọc từ danh mục tổ hợp Robot: " + item.Name
				};
				if (item.Name.IndexOf("EQ", StringComparison.OrdinalIgnoreCase) >= 0 || item.Name.IndexOf("DC", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					hxHUn8NcfkJ0jvdgF1Z7.SeismicCheckSuitability = "Hợp lệ cho Cột/Vách (có ký hiệu động đất)";
				}
				else
				{
					hxHUn8NcfkJ0jvdgF1Z7.SeismicCheckSuitability = "Cần xác nhận thành phần";
				}
				if (item.Name.IndexOf("TT", StringComparison.OrdinalIgnoreCase) < 0 || item.Name.IndexOf("EQ", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					hxHUn8NcfkJ0jvdgF1Z7.PtotSuitability = "Cần xác nhận";
				}
				else
				{
					hxHUn8NcfkJ0jvdgF1Z7.PtotSuitability = "Hợp lệ làm Ptot (tải trọng đứng)";
				}
				if (item.Name.IndexOf("EX", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (item.Name.IndexOf("EY", StringComparison.OrdinalIgnoreCase) < 0)
					{
						hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Chưa rõ phương";
					}
					else
					{
						hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Hợp lệ làm EY";
					}
				}
				else
				{
					hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Hợp lệ làm EX";
				}
				list.Add(hxHUn8NcfkJ0jvdgF1Z7);
			}
		}
		catch
		{
		}
		return list;
	}

	public void Dispose()
	{
		ComLateBindingHelper.Release(ugtNT6SFV3l);
		ComLateBindingHelper.Release(Y92NTQWtXQ9);
		ComLateBindingHelper.Release(QvjNTw8SXxV);
		ugtNT6SFV3l = (Y92NTQWtXQ9 = (QvjNTw8SXxV = null));
	}

	internal static bool s4j8c56KAqsFqrojKcVo()
	{
		return ThHFtf6Kk8rAgta9q4lV == null;
	}
}
