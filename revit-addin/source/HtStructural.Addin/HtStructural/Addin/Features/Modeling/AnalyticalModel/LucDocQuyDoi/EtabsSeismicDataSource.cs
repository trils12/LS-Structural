using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public sealed class EtabsSeismicDataSource : ISeismicDataSource, IDisposable, IMaterialStrengthSource
{
	private cOAPI T3nNTPWPFJt;

	private cSapModel gwvNTRKEg9i;

	[CompilerGenerated]
	private string X7mNTJRAD1n;

	[CompilerGenerated]
	private readonly List<SeismicLoadCaseItem> MPENTDm5JDy = new List<SeismicLoadCaseItem>();

	[CompilerGenerated]
	private readonly List<SeismicMemberItem> DM8NTbMOq6C = new List<SeismicMemberItem>();

	private static object gNZM1b6KEvPydKe91imS;

	public string ModelName
	{
		[CompilerGenerated]
		get
		{
			return X7mNTJRAD1n;
		}
		[CompilerGenerated]
		private set
		{
			X7mNTJRAD1n = value;
		}
	}

	public List<SeismicLoadCaseItem> Cases
	{
		[CompilerGenerated]
		get
		{
			return MPENTDm5JDy;
		}
	}

	public List<SeismicMemberItem> Members
	{
		[CompilerGenerated]
		get
		{
			return DM8NTbMOq6C;
		}
	}

	private static void Ok(int code, string action)
	{
		if (code != 0)
		{
			throw new InvalidOperationException(action + ": mã API " + code);
		}
	}

	private static void jeeNTCypfJU(int int_0, params Array[] arrays)
	{
		if (int_0 < 0 || arrays.Any((Array a) => a == null || a.Length < int_0))
		{
			throw new InvalidOperationException("ETABS trả về mảng thiếu dữ liệu.");
		}
	}

	public void Connect()
	{
		T3nNTPWPFJt = (cOAPI)ComLateBindingHelper.Active("CSI.ETABS.API.ETABSObject");
		gwvNTRKEg9i = T3nNTPWPFJt.SapModel;
		ModelName = gwvNTRKEg9i.GetModelFilename();
		if (!string.IsNullOrWhiteSpace(ModelName))
		{
			int NumberNames = 0;
			string[] MyName = null;
			Ok(gwvNTRKEg9i.LoadCases.GetNameList(ref NumberNames, ref MyName), "Danh sách case");
			if (NumberNames > 0)
			{
				jeeNTCypfJU(NumberNames, MyName);
				Cases.AddRange(from x in MyName.Take(NumberNames)
					select new SeismicLoadCaseItem
					{
						Key = x,
						Name = x
					});
			}
			NumberNames = 0;
			MyName = null;
			Ok(gwvNTRKEg9i.RespCombo.GetNameList(ref NumberNames, ref MyName), "Danh sách tổ hợp");
			if (NumberNames > 0)
			{
				jeeNTCypfJU(NumberNames, MyName);
				Cases.AddRange(from x in MyName.Take(NumberNames)
					select new SeismicLoadCaseItem
					{
						Key = x,
						Name = x,
						IsCombo = true
					});
			}
			oJBNTisAsbO(() =>
			{
				gBrNTlmBwgb();
				mOaNTjEeUVZ();
				return true;
			});
			return;
		}
		throw new InvalidOperationException("Hãy lưu mô hình ETABS trước khi kết nối.");
	}

	public void a85hwMPG0eA()
	{
		if (gwvNTRKEg9i == null || gwvNTRKEg9i.GetModelFilename() != ModelName)
		{
			throw new InvalidOperationException("Mô hình ETABS đã đổi. Hãy kết nối và đọc lại.");
		}
		if (!gwvNTRKEg9i.GetModelIsLocked())
		{
			throw new InvalidOperationException("ETABS chưa khóa mô hình phân tích. Hãy phân tích lại trước khi đọc kết quả.");
		}
	}

	private T oJBNTisAsbO<T>(Func<T> func_0)
	{
		eUnits presentUnits = gwvNTRKEg9i.GetPresentUnits();
		try
		{
			Ok(gwvNTRKEg9i.SetPresentUnits(eUnits.kN_m_C), "Đơn vị kN-m");
			return func_0();
		}
		finally
		{
			Ok(gwvNTRKEg9i.SetPresentUnits(presentUnits), "Khôi phục đơn vị ETABS");
		}
	}

	private void gBrNTlmBwgb()
	{
		int NumberNames = 0;
		string[] MyName = null;
		Ok(gwvNTRKEg9i.FrameObj.GetNameList(ref NumberNames, ref MyName), "Danh sách frame");
		if (NumberNames == 0)
		{
			return;
		}
		jeeNTCypfJU(NumberNames, MyName);
		HashSet<string> hashSet = new HashSet<string>();
		int NumberItems = 0;
		int[] ObjectType = null;
		string[] ObjectName = null;
		Ok(gwvNTRKEg9i.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName), "Lựa chọn ETABS");
		if (NumberItems > 0)
		{
			jeeNTCypfJU(NumberItems, ObjectType, ObjectName);
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] == 2)
				{
					hashSet.Add(ObjectName[i]);
				}
			}
		}
		foreach (string item in MyName.Take(NumberNames))
		{
			eFrameDesignOrientation DesignOrientation = eFrameDesignOrientation.Null;
			Ok(gwvNTRKEg9i.FrameObj.GetDesignOrientation(item, ref DesignOrientation), "Loại frame " + item);
			if (DesignOrientation != eFrameDesignOrientation.Column)
			{
				continue;
			}
			SeismicMemberItem seismicMemberItem = new SeismicMemberItem
			{
				Id = item,
				Label = item,
				SourceSelected = hashSet.Contains(item)
			};
			Members.Add(seismicMemberItem);
			try
			{
				string Label = "";
				string Story = "";
				string PropName = "";
				string SAuto = "";
				Ok(gwvNTRKEg9i.FrameObj.GetLabelFromName(item, ref Label, ref Story), "Nhãn cột");
				seismicMemberItem.Label = Label;
				seismicMemberItem.Story = Story;
				Ok(gwvNTRKEg9i.FrameObj.GetSection(item, ref PropName, ref SAuto), "Tiết diện");
				seismicMemberItem.Section = PropName;
				string FileName = "";
				string MatProp = "";
				string Notes = "";
				string GUID = "";
				int Color = 0;
				double T = 0.0;
				double T2 = 0.0;
				if (gwvNTRKEg9i.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) == 0)
				{
					seismicMemberItem.Width = T2;
					seismicMemberItem.Depth = T;
					seismicMemberItem.Area = T2 * T;
				}
				else
				{
					if (gwvNTRKEg9i.PropFrame.GetCircle(PropName, ref FileName, ref MatProp, ref T, ref Color, ref Notes, ref GUID) != 0)
					{
						throw new InvalidOperationException("Chưa hỗ trợ tiết diện này hoặc tiết diện biến đổi.");
					}
					seismicMemberItem.Width = T;
					seismicMemberItem.Depth = T;
					seismicMemberItem.Area = Math.PI * T * T / 4.0;
				}
				seismicMemberItem.Material = MatProp;
				seismicMemberItem.TopArea = seismicMemberItem.Area;
				cEfNTMuIaNb(MatProp);
				SeismicCheckCalculator.sZYNcpHyhOC(seismicMemberItem.Area, "Ac");
			}
			catch (Exception ex)
			{
				seismicMemberItem.Error = ex.Message;
			}
		}
	}

	private void cEfNTMuIaNb(string string_1)
	{
		eMatType MatType = eMatType.Steel;
		int SymType = 0;
		Ok(gwvNTRKEg9i.PropMaterial.GetTypeOAPI(string_1, ref MatType, ref SymType), "Loại vật liệu");
		if (MatType != eMatType.Concrete)
		{
			throw new InvalidOperationException("Vật liệu nguồn không phải bê tông.");
		}
	}

	public SeismicMaterialItem u1qhwC00Ed8(string string_1)
	{
		SeismicMaterialItem BSRBoMF9bmA = new SeismicMaterialItem
		{
			Material = string_1,
			SourceInfo = "ETABS: " + string_1,
			UseSource = true
		};
		return oJBNTisAsbO(() =>
		{
			try
			{
				cEfNTMuIaNb(string_1);
				double Fc = 0.0;
				double FcsFactor = 0.0;
				double StrainAtFc = 0.0;
				double StrainUltimate = 0.0;
				double FrictionAngle = 0.0;
				double DilatationalAngle = 0.0;
				bool IsLightweight = false;
				int SSType = 0;
				int SSHysType = 0;
				Ok(gwvNTRKEg9i.PropMaterial.GetOConcrete(string_1, ref Fc, ref IsLightweight, ref FcsFactor, ref SSType, ref SSHysType, ref StrainAtFc, ref StrainUltimate, ref FrictionAngle, ref DilatationalAngle), "Cường độ bê tông " + string_1);
				BSRBoMF9bmA.SourceFc = Fc / 1000.0;
				BSRBoMF9bmA.SourceInfo = $"ETABS GetOConcrete: {string_1}; fc = {BSRBoMF9bmA.SourceFc:G10} MPa. Dùng fc làm fck; fcd = αcc × fc / γc. Hệ số do người dùng xác nhận.";
				SeismicCheckCalculator.sZYNcpHyhOC(BSRBoMF9bmA.SourceFc.Value, "fc ETABS");
				if (IsLightweight)
				{
					throw new InvalidOperationException("Bê tông nhẹ: cần chỉ định cơ sở cường độ phù hợp trong tool.");
				}
			}
			catch (Exception ex)
			{
				BSRBoMF9bmA.SourceError = ex.Message;
				SeismicMaterialItem seismicMaterialItem2 = BSRBoMF9bmA;
				seismicMaterialItem2.SourceInfo = seismicMaterialItem2.SourceInfo + " | " + ex.Message;
			}
			return BSRBoMF9bmA;
		});
	}

	private static bool tSANT9IR4uA(double double_0, double double_1)
	{
		return Math.Abs(double_0 - double_1) <= Math.Max(1E-10, Math.Abs(double_1) * 1E-08);
	}

	private void assNTxn97bP(SeismicMemberItem i4uM3KNjFixIn7oZAwt8_0)
	{
		string PropName = "";
		string SAuto = "";
		string Label = "";
		string Story = "";
		Ok(gwvNTRKEg9i.FrameObj.GetSection(i4uM3KNjFixIn7oZAwt8_0.Id, ref PropName, ref SAuto), "Kiểm tra tiết diện hiện hành");
		Ok(gwvNTRKEg9i.FrameObj.GetLabelFromName(i4uM3KNjFixIn7oZAwt8_0.Id, ref Label, ref Story), "Kiểm tra tầng hiện hành");
		if (PropName != i4uM3KNjFixIn7oZAwt8_0.Section || Story != i4uM3KNjFixIn7oZAwt8_0.Story || Label != i4uM3KNjFixIn7oZAwt8_0.Label)
		{
			throw new InvalidOperationException("Cột đã đổi tiết diện/tầng/nhãn. Kết nối lại trước khi tính.");
		}
		string FileName = "";
		string MatProp = "";
		string Notes = "";
		string GUID = "";
		int Color = 0;
		double T = 0.0;
		double T2 = 0.0;
		double double_;
		if (gwvNTRKEg9i.PropFrame.GetRectangle(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) != 0)
		{
			if (gwvNTRKEg9i.PropFrame.GetCircle(PropName, ref FileName, ref MatProp, ref T, ref Color, ref Notes, ref GUID) != 0)
			{
				throw new InvalidOperationException("Tiết diện hiện hành chưa được hỗ trợ.");
			}
			double_ = Math.PI * T * T / 4.0;
		}
		else
		{
			double_ = T2 * T;
		}
		cEfNTMuIaNb(MatProp);
		if (MatProp != i4uM3KNjFixIn7oZAwt8_0.Material || !tSANT9IR4uA(double_, i4uM3KNjFixIn7oZAwt8_0.Area))
		{
			throw new InvalidOperationException("Kích thước/vật liệu đã đổi. Kết nối và ánh xạ lại.");
		}
	}

	private void fAYNTmfCnx0(SeismicMemberItem i4uM3KNjFixIn7oZAwt8_0)
	{
		int NumberStories = 0;
		string[] StoryName = null;
		string[] MatProp = null;
		int[] NumAreaObjs = null;
		int[] NumLineObjs = null;
		double[] AxisAngle = null;
		double[] WidthBot = null;
		double[] ThicknessBot = null;
		double[] WidthTop = null;
		double[] ThicknessTop = null;
		double[] CGBotX = null;
		double[] CGBotY = null;
		double[] CGBotZ = null;
		double[] CGTopX = null;
		double[] CGTopY = null;
		double[] CGTopZ = null;
		Ok(gwvNTRKEg9i.PierLabel.GetSectionProperties(i4uM3KNjFixIn7oZAwt8_0.Id, ref NumberStories, ref StoryName, ref AxisAngle, ref NumAreaObjs, ref NumLineObjs, ref WidthBot, ref ThicknessBot, ref WidthTop, ref ThicknessTop, ref MatProp, ref CGBotX, ref CGBotY, ref CGBotZ, ref CGTopX, ref CGTopY, ref CGTopZ), "Kiểm tra pier hiện hành");
		jeeNTCypfJU(NumberStories, StoryName, NumAreaObjs, NumLineObjs, MatProp, WidthBot, ThicknessBot, WidthTop, ThicknessTop);
		int num = Array.IndexOf(StoryName, i4uM3KNjFixIn7oZAwt8_0.Story);
		if (num < 0 || num >= NumberStories || NumAreaObjs[num] != 1 || NumLineObjs[num] != 0 || MatProp[num] != i4uM3KNjFixIn7oZAwt8_0.Material || !tSANT9IR4uA(WidthBot[num] * ThicknessBot[num], i4uM3KNjFixIn7oZAwt8_0.Area) || !tSANT9IR4uA(WidthTop[num] * ThicknessTop[num], i4uM3KNjFixIn7oZAwt8_0.TopArea))
		{
			throw new InvalidOperationException("Hình học/vật liệu pier đã đổi hoặc pier ghép. Kết nối lại trước khi tính.");
		}
		cEfNTMuIaNb(MatProp[num]);
	}

	private void mOaNTjEeUVZ()
	{
		int NumberNames = 0;
		string[] MyName = null;
		Ok(gwvNTRKEg9i.PierLabel.GetNameList(ref NumberNames, ref MyName), "Danh sách pier");
		if (NumberNames == 0)
		{
			return;
		}
		jeeNTCypfJU(NumberNames, MyName);
		foreach (string item in MyName.Take(NumberNames))
		{
			int NumberStories = 0;
			string[] StoryName = null;
			string[] MatProp = null;
			int[] NumAreaObjs = null;
			int[] NumLineObjs = null;
			double[] AxisAngle = null;
			double[] WidthBot = null;
			double[] ThicknessBot = null;
			double[] WidthTop = null;
			double[] ThicknessTop = null;
			double[] CGBotX = null;
			double[] CGBotY = null;
			double[] CGBotZ = null;
			double[] CGTopX = null;
			double[] CGTopY = null;
			double[] CGTopZ = null;
			try
			{
				Ok(gwvNTRKEg9i.PierLabel.GetSectionProperties(item, ref NumberStories, ref StoryName, ref AxisAngle, ref NumAreaObjs, ref NumLineObjs, ref WidthBot, ref ThicknessBot, ref WidthTop, ref ThicknessTop, ref MatProp, ref CGBotX, ref CGBotY, ref CGBotZ, ref CGTopX, ref CGTopY, ref CGTopZ), "Tiết diện pier " + item);
				jeeNTCypfJU(NumberStories, StoryName, MatProp, WidthBot, ThicknessBot, WidthTop, ThicknessTop, NumAreaObjs, NumLineObjs);
				for (int i = 0; i < NumberStories; i++)
				{
					SeismicMemberItem seismicMemberItem = new SeismicMemberItem
					{
						Kind = "Vách",
						Id = item,
						Label = item,
						Story = StoryName[i],
						Section = item,
						Material = MatProp[i],
						Width = ThicknessBot[i],
						Depth = WidthBot[i],
						Area = ThicknessBot[i] * WidthBot[i],
						TopArea = ThicknessTop[i] * WidthTop[i]
					};
					if (NumAreaObjs[i] != 1 || NumLineObjs[i] != 0)
					{
						seismicMemberItem.Error = "Pier ghép/nhiều area: cần Ac thực của mặt cắt; chưa dùng kích thước bao để kết luận.";
					}
					try
					{
						cEfNTMuIaNb(MatProp[i]);
					}
					catch (Exception ex)
					{
						seismicMemberItem.Error = ex.Message;
					}
					Members.Add(seismicMemberItem);
				}
			}
			catch (Exception ex2)
			{
				Members.Add(new SeismicMemberItem
				{
					Kind = "Vách",
					Id = item,
					Label = item,
					Error = ex2.Message
				});
			}
		}
	}

	private T CHINTN5hjsL<T>(List<SeismicLoadCaseItem> list_2, Func<T> func_0)
	{
		a85hwMPG0eA();
		Dictionary<SeismicLoadCaseItem, bool> dictionary = new Dictionary<SeismicLoadCaseItem, bool>();
		foreach (SeismicLoadCaseItem @case in Cases)
		{
			bool Selected = false;
			Ok((!@case.IsCombo) ? gwvNTRKEg9i.Results.Setup.GetCaseSelectedForOutput(@case.Key, ref Selected) : gwvNTRKEg9i.Results.Setup.GetComboSelectedForOutput(@case.Key, ref Selected), "Đọc lựa chọn đầu ra");
			dictionary.Add(@case, Selected);
		}
		try
		{
			Ok(gwvNTRKEg9i.Results.Setup.DeselectAllCasesAndCombosForOutput(), "Bỏ chọn đầu ra tạm thời");
			foreach (SeismicLoadCaseItem item in list_2)
			{
				Ok((!item.IsCombo) ? gwvNTRKEg9i.Results.Setup.SetCaseSelectedForOutput(item.Key) : gwvNTRKEg9i.Results.Setup.SetComboSelectedForOutput(item.Key), "Chọn " + item.Name);
			}
			return oJBNTisAsbO(func_0);
		}
		finally
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<SeismicLoadCaseItem, bool> item2 in dictionary)
			{
				try
				{
					Ok((!item2.Key.IsCombo) ? gwvNTRKEg9i.Results.Setup.SetCaseSelectedForOutput(item2.Key.Key, item2.Value) : gwvNTRKEg9i.Results.Setup.SetComboSelectedForOutput(item2.Key.Key, item2.Value), "Khôi phục " + item2.Key.Name);
				}
				catch (Exception ex)
				{
					list.Add(ex.Message);
				}
			}
			if (list.Count > 0)
			{
				throw new InvalidOperationException("Không khôi phục đầy đủ lựa chọn ETABS: " + string.Join("; ", list));
			}
		}
	}

	public List<MemberAxialForceRecord> DI5hw9GkRXJ(List<SeismicMemberItem> list_2, List<SeismicLoadCaseItem> list_3)
	{
		return CHINTN5hjsL(list_3, () =>
		{
			List<MemberAxialForceRecord> list = new List<MemberAxialForceRecord>();
			foreach (SeismicMemberItem m in list_2.Where((SeismicMemberItem x) => x.Kind == "Cột"))
			{
				try
				{
					if (!string.IsNullOrEmpty(m.Error))
					{
						throw new InvalidOperationException(m.Error);
					}
					assNTxn97bP(m);
					int NumberResults = 0;
					string[] Obj = null;
					string[] Elm = null;
					string[] LoadCase = null;
					string[] StepType = null;
					double[] ObjSta = null;
					double[] ElmSta = null;
					double[] StepNum = null;
					double[] P = null;
					double[] V = null;
					double[] V2 = null;
					double[] T = null;
					double[] M = null;
					double[] M2 = null;
					Ok(gwvNTRKEg9i.Results.FrameForce(m.Id, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2), "FrameForce " + m.Id);
					jeeNTCypfJU(NumberResults, LoadCase, StepType, StepNum, ObjSta, P);
					for (int num = 0; num < NumberResults; num++)
					{
						list.Add(new MemberAxialForceRecord
						{
							Member = m,
							Case = LoadCase[num],
							Position = ObjSta[num].ToString("G12", CultureInfo.InvariantCulture) + " m",
							Step = StepType[num] + " " + StepNum[num].ToString("G12", CultureInfo.InvariantCulture),
							RawKn = P[num],
							Area = m.Area
						});
					}
					foreach (SeismicLoadCaseItem c in list_3)
					{
						if (!list.Any((MemberAxialForceRecord r) => r.Member == m && r.Case == c.Key))
						{
							list.Add(new MemberAxialForceRecord
							{
								Member = m,
								Case = c.Key,
								Error = "Không có kết quả."
							});
						}
					}
				}
				catch (Exception ex)
				{
					list.Add(new MemberAxialForceRecord
					{
						Member = m,
						Error = ex.Message
					});
				}
			}
			if (list_2.Any((SeismicMemberItem x) => x.Kind == "Vách"))
			{
				int NumberResults2 = 0;
				string[] StoryName = null;
				string[] PierName = null;
				string[] LoadCase2 = null;
				string[] Location = null;
				double[] P2 = null;
				double[] V3 = null;
				double[] V4 = null;
				double[] T2 = null;
				double[] M3 = null;
				double[] M4 = null;
				Ok(gwvNTRKEg9i.Results.PierForce(ref NumberResults2, ref StoryName, ref PierName, ref LoadCase2, ref Location, ref P2, ref V3, ref V4, ref T2, ref M3, ref M4), "PierForce");
				jeeNTCypfJU(NumberResults2, StoryName, PierName, LoadCase2, Location, P2);
				foreach (SeismicMemberItem m2 in list_2.Where((SeismicMemberItem x) => x.Kind == "Vách"))
				{
					try
					{
						fAYNTmfCnx0(m2);
					}
					catch (Exception ex2)
					{
						list.Add(new MemberAxialForceRecord
						{
							Member = m2,
							Error = ex2.Message
						});
						continue;
					}
					for (int num2 = 0; num2 < NumberResults2; num2++)
					{
						if (StoryName[num2] == m2.Story && PierName[num2] == m2.Id)
						{
							list.Add(new MemberAxialForceRecord
							{
								Member = m2,
								Case = LoadCase2[num2],
								Position = Location[num2],
								RawKn = P2[num2],
								Area = ((!(Location[num2] == "Top")) ? m2.Area : m2.TopArea),
								Error = ((Location[num2] != "Top" && Location[num2] != "Bottom") ? "Vị trí pier không xác định." : ""),
								Step = "PierForce; bao lực P tại Top/Bottom"
							});
						}
					}
					foreach (SeismicLoadCaseItem c2 in list_3)
					{
						if (!list.Any((MemberAxialForceRecord r) => r.Member == m2 && r.Case == c2.Key))
						{
							list.Add(new MemberAxialForceRecord
							{
								Member = m2,
								Case = c2.Key,
								Error = "Không có kết quả pier."
							});
						}
					}
				}
			}
			return list;
		});
	}

	private List<Dictionary<string, string>> K8BNTTM5L82(string string_1)
	{
		string[] FieldKeyList = null;
		string[] FieldsKeysIncluded = null;
		string[] TableData = null;
		int TableVersion = 0;
		int NumberRecords = 0;
		Ok(gwvNTRKEg9i.DatabaseTables.GetTableForDisplayArray(string_1, ref FieldKeyList, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData), string_1);
		if (NumberRecords == 0 || FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0 || TableData == null || TableData.Length != NumberRecords * FieldsKeysIncluded.Length)
		{
			throw new InvalidOperationException("Bảng " + string_1 + " trống hoặc sai cấu trúc.");
		}
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		for (int i = 0; i < NumberRecords; i++)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			for (int j = 0; j < FieldsKeysIncluded.Length; j++)
			{
				dictionary[FieldsKeysIncluded[j]] = TableData[i * FieldsKeysIncluded.Length + j];
			}
			list.Add(dictionary);
		}
		return list;
	}

	private static string Text(Dictionary<string, string> row, string key)
	{
		if (!row.TryGetValue(key, out var value))
		{
			throw new InvalidOperationException("Bảng ETABS thiếu trường " + key);
		}
		return value;
	}

	private static double Number(Dictionary<string, string> row, string key)
	{
		if (!double.TryParse(Text(row, key), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !SeismicCheckCalculator.L4iNcd7Hxhm(result))
		{
			throw new InvalidOperationException("Không đọc được số tại " + key);
		}
		return result;
	}

	private bool NmjNT3qe2cp(SeismicLoadCaseItem seismicLoadCaseItem_0, bool bool_0, HashSet<string> hashSet_0)
	{
		string item = ((!seismicLoadCaseItem_0.IsCombo) ? "Case:" : "Combo:") + seismicLoadCaseItem_0.Key;
		if (hashSet_0.Add(item))
		{
			try
			{
				if (!seismicLoadCaseItem_0.IsCombo)
				{
					eLoadCaseType CaseType = eLoadCaseType.LinearStatic;
					int SubType = 0;
					Ok(gwvNTRKEg9i.LoadCases.GetTypeOAPI(seismicLoadCaseItem_0.Key, ref CaseType, ref SubType), "Loại case " + seismicLoadCaseItem_0.Key);
					if (!((CaseType == eLoadCaseType.ResponseSpectrum) & bool_0))
					{
						if (CaseType != eLoadCaseType.LinearStatic)
						{
							throw new InvalidOperationException("P-Delta cần case tuyến tính hoặc phổ phản ứng đơn; không đọc bao phi tuyến/lịch sử thời gian.");
						}
						return false;
					}
					return true;
				}
				int ComboType = -1;
				Ok(gwvNTRKEg9i.RespCombo.GetTypeCombo(seismicLoadCaseItem_0.Key, ref ComboType), "Loại tổ hợp");
				if (ComboType != 0 && ComboType != 1)
				{
					throw new InvalidOperationException("P-Delta chỉ hỗ trợ tổ hợp cộng tuyến tính (Linear Add) hoặc tổ hợp bao (Envelope). Chọn case/combo phù hợp.");
				}
				bool result = ComboType == 1;
				int NumberItems = 0;
				eCNameType[] CNameType = null;
				string[] CName = null;
				double[] SF = null;
				Ok(gwvNTRKEg9i.RespCombo.GetCaseList(seismicLoadCaseItem_0.Key, ref NumberItems, ref CNameType, ref CName, ref SF), "Thành phần tổ hợp");
				jeeNTCypfJU(NumberItems, CNameType, CName, SF);
				if (NumberItems == 0)
				{
					throw new InvalidOperationException("Tổ hợp trống.");
				}
				for (int i = 0; i < NumberItems; i++)
				{
					NmjNT3qe2cp(new SeismicLoadCaseItem
					{
						Key = CName[i],
						IsCombo = (CNameType[i] == eCNameType.LoadCombo)
					}, bool_0, hashSet_0);
				}
				return result;
			}
			finally
			{
				hashSet_0.Remove(item);
			}
		}
		throw new InvalidOperationException("Tổ hợp lặp vòng.");
	}

	public List<StoryDeltaInput> B7QhwxWSg7d(SeismicLoadCaseItem seismicLoadCaseItem_0, SeismicLoadCaseItem seismicLoadCaseItem_1, SeismicLoadCaseItem seismicLoadCaseItem_2)
	{
		return CHINTN5hjsL(new List<SeismicLoadCaseItem> { seismicLoadCaseItem_0, seismicLoadCaseItem_1, seismicLoadCaseItem_2 }, () =>
		{
			NmjNT3qe2cp(seismicLoadCaseItem_0, bool_0: false, new HashSet<string>());
			bool flag = NmjNT3qe2cp(seismicLoadCaseItem_1, bool_0: true, new HashSet<string>());
			bool flag2 = NmjNT3qe2cp(seismicLoadCaseItem_2, bool_0: true, new HashSet<string>());
			int NumberSelectedLoadCases = 0;
			int NumberSelectedLoadCombinations = 0;
			string[] LoadCaseList = null;
			string[] LoadCombinationList = null;
			Ok(gwvNTRKEg9i.DatabaseTables.GetLoadCasesSelectedForDisplay(ref NumberSelectedLoadCases, ref LoadCaseList), "Đọc case bảng");
			Ok(gwvNTRKEg9i.DatabaseTables.GetLoadCombinationsSelectedForDisplay(ref NumberSelectedLoadCombinations, ref LoadCombinationList), "Đọc combo bảng");
			try
			{
				SeismicLoadCaseItem[] source = new SeismicLoadCaseItem[3] { seismicLoadCaseItem_0, seismicLoadCaseItem_1, seismicLoadCaseItem_2 };
				string[] LoadCaseList2 = (from c in source
					where !c.IsCombo
					select c.Key).Distinct().ToArray();
				string[] LoadCombinationList2 = (from c in source
					where c.IsCombo
					select c.Key).Distinct().ToArray();
				Ok(gwvNTRKEg9i.DatabaseTables.SetLoadCasesSelectedForDisplay(ref LoadCaseList2), "Chọn case bảng");
				Ok(gwvNTRKEg9i.DatabaseTables.SetLoadCombinationsSelectedForDisplay(ref LoadCombinationList2), "Chọn combo bảng");
				List<Dictionary<string, string>> forces = K8BNTTM5L82("Story Forces");
				int NumberStories = 0;
				string[] StoryNames = null;
				string[] SimilarToStory = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				double[] SpliceHeight = null;
				bool[] IsMasterStory = null;
				bool[] SpliceAbove = null;
				double BaseElevation = 0.0;
				int[] color = null;
				Ok(gwvNTRKEg9i.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color), "Danh sách tầng");
				jeeNTCypfJU(NumberStories, StoryNames, StoryElevations, StoryHeights);
				int yLVBobvCdK0 = 0;
				string[] S5UBovUy8wr = null;
				string[] uKVBoBMc4cY = null;
				string[] StepType = null;
				string[] kbPBoGWYFt2 = null;
				string[] Label = null;
				double[] StepNum = null;
				double[] UlCBohwCnv8 = null;
				double[] X = null;
				double[] Y = null;
				double[] Z = null;
				Ok(gwvNTRKEg9i.Results.StoryDrifts(ref yLVBobvCdK0, ref S5UBovUy8wr, ref uKVBoBMc4cY, ref StepType, ref StepNum, ref kbPBoGWYFt2, ref UlCBohwCnv8, ref Label, ref X, ref Y, ref Z), "StoryDrifts");
				jeeNTCypfJU(yLVBobvCdK0, S5UBovUy8wr, uKVBoBMc4cY, kbPBoGWYFt2, StepType, StepNum, UlCBohwCnv8);
				List<StoryDeltaInput> list = new List<StoryDeltaInput>();
				for (int num = 0; num < NumberStories; num++)
				{
					if (StoryHeights[num] > 0.0)
					{
						StoryDeltaInput R1OBorI9bK7 = new StoryDeltaInput
						{
							Story = StoryNames[num],
							Height = StoryHeights[num],
							Elevation = StoryElevations[num],
							GravityCase = seismicLoadCaseItem_0.Name,
							XCase = seismicLoadCaseItem_1.Name,
							YCase = seismicLoadCaseItem_2.Name
						};
						list.Add(R1OBorI9bK7);
						try
						{
							Func<SeismicLoadCaseItem, string, bool, double> func = (SeismicLoadCaseItem c, string component, bool spectrum) =>
							{
								List<Dictionary<string, string>> list2 = forces.Where((Dictionary<string, string> f) => Text(f, "Story") == R1OBorI9bK7.Story && Text(f, "OutputCase") == c.Key && Text(f, "Location") == "Bottom").ToList();
								if (list2.Count == 0)
								{
									throw new InvalidOperationException("Không tìm thấy lực tầng (Story Forces) cho: " + c.Name);
								}
								return list2.Max((Dictionary<string, string> f) => Math.Abs(Number(f, component)));
							};
							Func<SeismicLoadCaseItem, string, bool, double> func2 = (SeismicLoadCaseItem c, string direction, bool spectrum) =>
							{
								List<int> list2 = (from j in Enumerable.Range(0, yLVBobvCdK0)
									where S5UBovUy8wr[j] == R1OBorI9bK7.Story && uKVBoBMc4cY[j] == c.Key && kbPBoGWYFt2[j] == direction
									select j).ToList();
								if (list2.Count == 0)
								{
									throw new InvalidOperationException("Không tìm thấy chuyển vị lệch tầng (StoryDrifts) cho: " + c.Name);
								}
								return list2.Max((int j) => Math.Abs(UlCBohwCnv8[j])) * R1OBorI9bK7.Height * 1000.0;
							};
							R1OBorI9bK7.Ptot = func(seismicLoadCaseItem_0, "P", arg3: false);
							R1OBorI9bK7.Vx = func(seismicLoadCaseItem_1, "VX", flag);
							R1OBorI9bK7.Vy = func(seismicLoadCaseItem_2, "VY", flag2);
							R1OBorI9bK7.DreX = func2(seismicLoadCaseItem_1, "X", flag);
							R1OBorI9bK7.DreY = func2(seismicLoadCaseItem_2, "Y", flag2);
							R1OBorI9bK7.Provenance = "ETABS Story Forces / Bottom; StoryDrifts (tỷ số) × h → mm. " + ((!(flag | flag2)) ? "Trạng thái tuyến tính đơn. " : "Tự động trích xuất biên độ cực đại Max(|V|) và Max(|dr|) từ Envelope/Phổ. ") + "Cần xác nhận Ptot thuộc tổ hợp trọng lực động đất và chuyển vị bậc nhất.";
						}
						catch (Exception ex)
						{
							R1OBorI9bK7.Error = ex.Message;
						}
					}
				}
				return list;
			}
			finally
			{
				LoadCaseList = LoadCaseList ?? new string[0];
				LoadCombinationList = LoadCombinationList ?? new string[0];
				int num2 = gwvNTRKEg9i.DatabaseTables.SetLoadCasesSelectedForDisplay(ref LoadCaseList);
				int num3 = gwvNTRKEg9i.DatabaseTables.SetLoadCombinationsSelectedForDisplay(ref LoadCombinationList);
				if (num2 != 0 || num3 != 0)
				{
					throw new InvalidOperationException("Không khôi phục được bộ lọc bảng ETABS.");
				}
			}
		});
	}

	public List<SeismicComboItem> kjvhwmncZmu()
	{
		a85hwMPG0eA();
		List<SeismicComboItem> list = new List<SeismicComboItem>();
		int NumberNames = 0;
		string[] MyName = null;
		if (gwvNTRKEg9i.RespCombo.GetNameList(ref NumberNames, ref MyName) != 0 || NumberNames == 0 || MyName == null)
		{
			return list;
		}
		Dictionary<string, (string, string, string)> XQlBo57QPnv = new Dictionary<string, (string, string, string)>(StringComparer.OrdinalIgnoreCase);
		Action<string> qGkBoODYMK1 = (string cName) =>
		{
			if (!XQlBo57QPnv.ContainsKey(cName))
			{
				string item = "Tĩnh tuyến tính";
				string item2 = "Tải trọng";
				string item3 = "Không";
				try
				{
					eLoadCaseType CaseType = eLoadCaseType.LinearStatic;
					int SubType = 0;
					if (gwvNTRKEg9i.LoadCases.GetTypeOAPI(cName, ref CaseType, ref SubType) == 0)
					{
						switch (CaseType)
						{
						case eLoadCaseType.ResponseSpectrum:
						{
							item = "Phổ phản ứng (Response Spectrum)";
							item2 = "Động đất (Quake)";
							int NumberLoads2 = 0;
							string[] LoadName2 = null;
							string[] Func = null;
							string[] CSys = null;
							double[] SF3 = null;
							double[] Ang = null;
							if (gwvNTRKEg9i.LoadCases.ResponseSpectrum.GetLoads(cName, ref NumberLoads2, ref LoadName2, ref Func, ref SF3, ref CSys, ref Ang) == 0 && NumberLoads2 > 0 && LoadName2 != null)
							{
								if (Enumerable.Contains(LoadName2, "U1"))
								{
									item3 = "X";
								}
								else if (!Enumerable.Contains(LoadName2, "U2"))
								{
									if (Enumerable.Contains(LoadName2, "U3"))
									{
										item3 = "Z";
									}
								}
								else
								{
									item3 = "Y";
								}
							}
							break;
						}
						default:
							if (CaseType.ToString().IndexOf("TimeHistory", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								item = "Lịch sử thời gian";
								item2 = "Động lực học";
							}
							else
							{
								item = CaseType.ToString();
							}
							break;
						case eLoadCaseType.LinearStatic:
						{
							item = "Tĩnh tuyến tính";
							int NumberLoads = 0;
							string[] LoadType = null;
							string[] LoadName = null;
							double[] SF2 = null;
							if (gwvNTRKEg9i.LoadCases.StaticLinear.GetLoads(cName, ref NumberLoads, ref LoadType, ref LoadName, ref SF2) == 0 && NumberLoads > 0 && LoadName != null)
							{
								List<string> list4 = new List<string>();
								for (int i = 0; i < NumberLoads; i++)
								{
									eLoadPatternType MyType = eLoadPatternType.Dead;
									if (gwvNTRKEg9i.LoadPatterns.GetLoadType(LoadName[i], ref MyType) == 0)
									{
										list4.Add(MyType.ToString());
									}
								}
								item2 = ((!list4.Any((string p) => p.IndexOf("Dead", StringComparison.OrdinalIgnoreCase) >= 0)) ? (list4.Any((string p) => p.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0) ? "Hoạt tải (Live)" : (list4.Any((string p) => p.IndexOf("Quake", StringComparison.OrdinalIgnoreCase) >= 0) ? "Động đất (Quake)" : (list4.Any((string p) => p.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0) ? "Gió (Wind)" : string.Join("+", list4.Distinct())))) : "Tĩnh tải (Dead)");
							}
							break;
						}
						case eLoadCaseType.Modal:
							item = "Dao động (Modal)";
							item2 = "Dao động";
							break;
						case eLoadCaseType.NonlinearStatic:
							item = "Tĩnh phi tuyến (P-Delta)";
							item2 = "Tải trọng";
							break;
						}
					}
					else if (cName.IndexOf("DEAD", StringComparison.OrdinalIgnoreCase) >= 0 || cName.IndexOf("TT", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						item2 = "Tĩnh tải (Dead)";
					}
					else if (cName.IndexOf("LIVE", StringComparison.OrdinalIgnoreCase) >= 0 || cName.IndexOf("HT", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						item2 = "Hoạt tải (Live)";
					}
					else if (cName.IndexOf("EX", StringComparison.OrdinalIgnoreCase) < 0 && cName.IndexOf("EQX", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (cName.IndexOf("EY", StringComparison.OrdinalIgnoreCase) < 0 && cName.IndexOf("EQY", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (cName.IndexOf("W", StringComparison.OrdinalIgnoreCase) >= 0 || cName.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								item2 = "Gió (Wind)";
							}
						}
						else
						{
							item2 = "Động đất (Quake)";
							item3 = "Y";
						}
					}
					else
					{
						item2 = "Động đất (Quake)";
						item3 = "X";
					}
				}
				catch
				{
					if (cName.IndexOf("DEAD", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (cName.IndexOf("LIVE", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (cName.IndexOf("EX", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (cName.IndexOf("EY", StringComparison.OrdinalIgnoreCase) >= 0)
								{
									item2 = "Động đất (Quake)";
									item3 = "Y";
								}
							}
							else
							{
								item2 = "Động đất (Quake)";
								item3 = "X";
							}
						}
						else
						{
							item2 = "Hoạt tải (Live)";
						}
					}
					else
					{
						item2 = "Tĩnh tải (Dead)";
					}
				}
				XQlBo57QPnv[cName] = (item, item2, item3);
			}
		};
		Dictionary<string, (int, List<(string, bool, double)>)> XiIBo1lnC8j = new Dictionary<string, (int, List<(string, bool, double)>)>(StringComparer.OrdinalIgnoreCase);
		for (int num = 0; num < NumberNames; num++)
		{
			string text = MyName[num];
			int ComboType = 0;
			gwvNTRKEg9i.RespCombo.GetTypeOAPI(text, ref ComboType);
			int NumberItems = 0;
			eCNameType[] CNameType = null;
			string[] CName = null;
			double[] SF = null;
			gwvNTRKEg9i.RespCombo.GetCaseList(text, ref NumberItems, ref CNameType, ref CName, ref SF);
			List<(string, bool, double)> list2 = new List<(string, bool, double)>();
			if (NumberItems > 0 && CName != null && SF != null)
			{
				for (int num2 = 0; num2 < NumberItems; num2++)
				{
					bool flag = CNameType != null && CNameType[num2] == eCNameType.LoadCombo;
					list2.Add((CName[num2], flag, SF[num2]));
					if (!flag)
					{
						qGkBoODYMK1(CName[num2]);
					}
				}
			}
			XiIBo1lnC8j[text] = (ComboType, list2);
		}
		Action<string, double, HashSet<string>, List<DecomposedLoadCase>, Action<string>> pMnBo7JTQ9R = null;
		pMnBo7JTQ9R = (string comboName, double currentSf, HashSet<string> visited, List<DecomposedLoadCase> outCases, Action<string> setWarning) =>
		{
			if (!visited.Contains(comboName))
			{
				visited.Add(comboName);
				if (XiIBo1lnC8j.TryGetValue(comboName, out var value2))
				{
					if (value2.Item1 != 0)
					{
						setWarning($"Chứa tổ hợp không phải cộng tuyến tính (mã {value2.Item1}) lồng bên trong, không thể tuyến tính hóa đơn thuần.");
					}
					foreach (var JhFBogXjTcl in value2.Item2)
					{
						double num3 = currentSf * JhFBogXjTcl.Item3;
						if (!JhFBogXjTcl.Item2)
						{
							qGkBoODYMK1(JhFBogXjTcl.Item1);
							(string, string, string) tuple = XQlBo57QPnv[JhFBogXjTcl.Item1];
							DecomposedLoadCase decomposedLoadCase2 = outCases.FirstOrDefault((DecomposedLoadCase x) => string.Equals(x.CaseName, JhFBogXjTcl.Item1, StringComparison.OrdinalIgnoreCase));
							if (decomposedLoadCase2 == null)
							{
								outCases.Add(new DecomposedLoadCase
								{
									CaseName = JhFBogXjTcl.Item1,
									AnalysisType = tuple.Item1,
									LoadType = tuple.Item2,
									Direction = tuple.Item3,
									TotalFactor = num3
								});
							}
							else
							{
								decomposedLoadCase2.TotalFactor += num3;
							}
						}
						else
						{
							pMnBo7JTQ9R(JhFBogXjTcl.Item1, num3, visited, outCases, setWarning);
						}
					}
					visited.Remove(comboName);
				}
				else
				{
					setWarning("Không tìm thấy định nghĩa tổ hợp: " + comboName);
					visited.Remove(comboName);
				}
			}
			else
			{
				setWarning("Phát hiện vòng lặp tổ hợp lồng nhau: " + comboName);
			}
		};
		foreach (KeyValuePair<string, (int, List<(string, bool, double)>)> item4 in XiIBo1lnC8j)
		{
			string key = item4.Key;
			(int, List<(string, bool, double)>) value = item4.Value;
			string comboType = "Cộng tuyến tính (Linear Add)";
			switch (value.Item1)
			{
			case 4:
				comboType = "Range Add";
				break;
			case 1:
				comboType = "Bao (Envelope)";
				break;
			case 2:
				comboType = "Cộng tuyệt đối (Absolute Add)";
				break;
			case 3:
				comboType = "SRSS";
				break;
			}
			SeismicComboItem hxHUn8NcfkJ0jvdgF1Z7 = new SeismicComboItem
			{
				Name = key,
				ComboType = comboType,
				Components = value.Item2.Select(((string name, bool isCombo, double sf) x) => new ComboComponentItem
				{
					Name = x.name,
					Type = ((!x.isCombo) ? "Load Case" : "Load Combo"),
					Factor = x.sf
				}).ToList()
			};
			string lvuBoKe8kge = null;
			List<DecomposedLoadCase> list3 = new List<DecomposedLoadCase>();
			pMnBo7JTQ9R(key, 1.0, new HashSet<string>(StringComparer.OrdinalIgnoreCase), list3, (string w) =>
			{
				lvuBoKe8kge = w;
			});
			hxHUn8NcfkJ0jvdgF1Z7.DecomposedCases = list3;
			bool flag2 = list3.Any((DecomposedLoadCase c) => c.LoadType.IndexOf("Dead", StringComparison.OrdinalIgnoreCase) >= 0);
			bool flag3 = list3.Any((DecomposedLoadCase c) => c.LoadType.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0);
			bool flag4 = list3.Any((DecomposedLoadCase c) => c.LoadType.IndexOf("Quake", StringComparison.OrdinalIgnoreCase) >= 0 || c.CaseName.IndexOf("EQ", StringComparison.OrdinalIgnoreCase) >= 0 || c.CaseName.IndexOf("SPEC", StringComparison.OrdinalIgnoreCase) >= 0);
			bool flag5 = list3.Any((DecomposedLoadCase c) => c.LoadType.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || c.CaseName.StartsWith("W", StringComparison.OrdinalIgnoreCase));
			bool flag6 = list3.Any((DecomposedLoadCase c) => c.Direction == "X" || c.CaseName.IndexOf("X", StringComparison.OrdinalIgnoreCase) >= 0);
			bool flag7 = list3.Any((DecomposedLoadCase c) => c.Direction == "Y" || c.CaseName.IndexOf("Y", StringComparison.OrdinalIgnoreCase) >= 0);
			if (value.Item1 != 1)
			{
				if (!(flag4 & flag2))
				{
					if (!flag4)
					{
						hxHUn8NcfkJ0jvdgF1Z7.SeismicCheckSuitability = "Không phù hợp (thiếu tác động động đất)";
					}
					else
					{
						hxHUn8NcfkJ0jvdgF1Z7.SeismicCheckSuitability = "Cần xác nhận (có E nhưng thiếu tĩnh tải G)";
					}
				}
				else
				{
					hxHUn8NcfkJ0jvdgF1Z7.SeismicCheckSuitability = ((!flag3) ? "Có thể dùng (G + E)" : "Hợp lệ cho Cột/Vách (G + ψ₂Q + E)");
				}
				if (!flag2 || flag4 || flag5)
				{
					if (!(flag4 | flag5))
					{
						hxHUn8NcfkJ0jvdgF1Z7.PtotSuitability = "Cần xác nhận";
					}
					else
					{
						hxHUn8NcfkJ0jvdgF1Z7.PtotSuitability = "Không phù hợp làm Ptot (có chứa lực ngang)";
					}
				}
				else
				{
					hxHUn8NcfkJ0jvdgF1Z7.PtotSuitability = ((!flag3) ? "Hợp lệ làm Ptot (G đứng thuần túy)" : "Hợp lệ làm Ptot (G + ψ₂Q đứng thuần túy)");
				}
				if (!((!flag2 && !flag3) & flag4))
				{
					hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Không phải lực ngang thuần túy";
				}
				else if (!flag6 || flag7)
				{
					if (!flag7 || flag6)
					{
						if (!(flag6 & flag7))
						{
							hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Động đất (chưa rõ phương)";
						}
						else
						{
							hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Tổ hợp 2 phương (X + 0.3Y hoặc tương đương)";
						}
					}
					else
					{
						hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Hợp lệ làm EY (phương Y thuần túy)";
					}
				}
				else
				{
					hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Hợp lệ làm EX (phương X thuần túy)";
				}
				if (string.IsNullOrEmpty(lvuBoKe8kge))
				{
					if (hxHUn8NcfkJ0jvdgF1Z7.IsSeismicCandidate || hxHUn8NcfkJ0jvdgF1Z7.IsPtotCandidate || hxHUn8NcfkJ0jvdgF1Z7.IsEXCandidate || hxHUn8NcfkJ0jvdgF1Z7.IsEYCandidate)
					{
						hxHUn8NcfkJ0jvdgF1Z7.Status = "Có thể dùng";
						hxHUn8NcfkJ0jvdgF1Z7.EvaluationReason = "Tổ hợp hợp lệ, cấu trúc rõ ràng phù hợp mục đích tính toán.";
					}
					else
					{
						hxHUn8NcfkJ0jvdgF1Z7.Status = "Cần xác nhận";
						hxHUn8NcfkJ0jvdgF1Z7.EvaluationReason = "Cấu trúc tổ hợp chưa xác định rõ mục đích hoặc chứa thành phần hỗn hợp.";
					}
				}
				else
				{
					hxHUn8NcfkJ0jvdgF1Z7.Status = "Không dùng được";
					hxHUn8NcfkJ0jvdgF1Z7.EvaluationReason = lvuBoKe8kge;
				}
			}
			else
			{
				hxHUn8NcfkJ0jvdgF1Z7.SeismicCheckSuitability = "Tổ hợp bao (Envelope) — Không khuyến nghị kiểm tra từng thanh độc lập";
				hxHUn8NcfkJ0jvdgF1Z7.PtotSuitability = "Không phù hợp (tổ hợp bao)";
				hxHUn8NcfkJ0jvdgF1Z7.LateralSuitability = "Không phù hợp (tổ hợp bao)";
				hxHUn8NcfkJ0jvdgF1Z7.Status = "Cần xác nhận";
				hxHUn8NcfkJ0jvdgF1Z7.EvaluationReason = "Tổ hợp bao không giữ đúng tương quan dấu nội lực đồng thời; cần thận trọng khi kiểm tra Cột/Vách.";
			}
			list.Add(hxHUn8NcfkJ0jvdgF1Z7);
		}
		return list;
	}

	public void Dispose()
	{
		ComLateBindingHelper.Release(gwvNTRKEg9i);
		ComLateBindingHelper.Release(T3nNTPWPFJt);
		gwvNTRKEg9i = null;
		T3nNTPWPFJt = null;
	}

	[CompilerGenerated]
	private bool fXfNTZuEonF()
	{
		gBrNTlmBwgb();
		mOaNTjEeUVZ();
		return true;
	}

	internal static bool pduMk86K4XlKasp9UBio()
	{
		return gNZM1b6KEvPydKe91imS == null;
	}
}
