using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class McnMongDonAnnotator
{
	private class j5fr5KRbcgb90W3Sw0uo
	{
		[CompilerGenerated]
		private BoundingBoxXYZ faSRbT2PIHe;

		[CompilerGenerated]
		private double OutRb3pVFJ3;

		[CompilerGenerated]
		private double hrwRbZommlr;

		[CompilerGenerated]
		private double x8mRbPo2221;

		[CompilerGenerated]
		private double pJ0RbRTtN4G;

		[CompilerGenerated]
		private double yF5RbJSvCl1;

		[CompilerGenerated]
		private ElementId OwIRbDCUBhE;

		[CompilerGenerated]
		private double KEDRbbHqOEX;

		[CompilerGenerated]
		private double Ks3RbvFxmYf;

		[CompilerGenerated]
		private double yXwRbBM1UMi;

		[CompilerGenerated]
		private double YoNRbGCiHxU;

		[CompilerGenerated]
		private Element nPPRbhCxtCq;

		[CompilerGenerated]
		private double ttQRbwfOV5d;

		[CompilerGenerated]
		private double LORRbQWcT9W;

		[CompilerGenerated]
		private double WD7Rb6nmA4h;

		[CompilerGenerated]
		private double r6BRbrtE5Ar;

		[CompilerGenerated]
		private List<Element> vIyRbX10Ko6 = new List<Element>();

		[CompilerGenerated]
		private XYZ jj9Rb0FL0gW;

		[CompilerGenerated]
		private XYZ yNORb2nroHy;

		[CompilerGenerated]
		private XYZ VQnRbfpsC6a;

		[CompilerGenerated]
		private XYZ v6HRbI0ibgF;

		[CompilerGenerated]
		private Reference IRGRbyjEiSf;

		[CompilerGenerated]
		private Reference NjoRbS5uHs9;

		[CompilerGenerated]
		private Reference i9ARbW1VrCX;

		[CompilerGenerated]
		private Reference J5QRb8pXPt7;

		[CompilerGenerated]
		private Reference PHiRb53rpRP;

		[CompilerGenerated]
		private Reference xBERbuoYPuQ;

		[CompilerGenerated]
		private Reference OmlRb1SKJe4;

		[CompilerGenerated]
		private Reference xKLRb7Sslu5;

		[CompilerGenerated]
		private Element Y4tRbOI6nkt;

		[CompilerGenerated]
		private List<Element> shxRbqFHbU7 = new List<Element>();

		[CompilerGenerated]
		private double Ja3RbgGr7jg;

		[CompilerGenerated]
		private double gYDRbagTyAy;

		[CompilerGenerated]
		private double ViSRbKnuZPf;

		[CompilerGenerated]
		private double PxZRbE2qcDR;

		[CompilerGenerated]
		private Element W0vRb4ZoedG;

		[CompilerGenerated]
		private List<Element> BlFRboYSgsm = new List<Element>();

		[CompilerGenerated]
		private double GtfRbkoTI6n;

		internal static object txrVkD2l7tTbXaWdeLT4;

		public BoundingBoxXYZ BBox
		{
			[CompilerGenerated]
			get
			{
				return faSRbT2PIHe;
			}
			[CompilerGenerated]
			set
			{
				faSRbT2PIHe = value;
			}
		}

		public double TopZ
		{
			[CompilerGenerated]
			get
			{
				return OutRb3pVFJ3;
			}
			[CompilerGenerated]
			set
			{
				OutRb3pVFJ3 = value;
			}
		}

		public double BottomZ
		{
			[CompilerGenerated]
			get
			{
				return hrwRbZommlr;
			}
			[CompilerGenerated]
			set
			{
				hrwRbZommlr = value;
			}
		}

		public double LeftX
		{
			[CompilerGenerated]
			get
			{
				return x8mRbPo2221;
			}
			[CompilerGenerated]
			set
			{
				x8mRbPo2221 = value;
			}
		}

		public double RightX
		{
			[CompilerGenerated]
			get
			{
				return pJ0RbRTtN4G;
			}
			[CompilerGenerated]
			set
			{
				pJ0RbRTtN4G = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return yF5RbJSvCl1;
			}
			[CompilerGenerated]
			set
			{
				yF5RbJSvCl1 = value;
			}
		}

		public ElementId FoundationId
		{
			[CompilerGenerated]
			get
			{
				return OwIRbDCUBhE;
			}
			[CompilerGenerated]
			set
			{
				OwIRbDCUBhE = value;
			}
		}

		public double WorldTopZ
		{
			[CompilerGenerated]
			get
			{
				return KEDRbbHqOEX;
			}
			[CompilerGenerated]
			set
			{
				KEDRbbHqOEX = value;
			}
		}

		public double WorldBottomZ
		{
			[CompilerGenerated]
			get
			{
				return Ks3RbvFxmYf;
			}
			[CompilerGenerated]
			set
			{
				Ks3RbvFxmYf = value;
			}
		}

		public double WorldLeftX
		{
			[CompilerGenerated]
			get
			{
				return yXwRbBM1UMi;
			}
			[CompilerGenerated]
			set
			{
				yXwRbBM1UMi = value;
			}
		}

		public double WorldRightX
		{
			[CompilerGenerated]
			get
			{
				return YoNRbGCiHxU;
			}
			[CompilerGenerated]
			set
			{
				YoNRbGCiHxU = value;
			}
		}

		public Element LeanConcrete
		{
			[CompilerGenerated]
			get
			{
				return nPPRbhCxtCq;
			}
			[CompilerGenerated]
			set
			{
				nPPRbhCxtCq = value;
			}
		}

		public double LeanConcreteTopZ
		{
			[CompilerGenerated]
			get
			{
				return ttQRbwfOV5d;
			}
			[CompilerGenerated]
			set
			{
				ttQRbwfOV5d = value;
			}
		}

		public double LeanConcreteBottomZ
		{
			[CompilerGenerated]
			get
			{
				return LORRbQWcT9W;
			}
			[CompilerGenerated]
			set
			{
				LORRbQWcT9W = value;
			}
		}

		public double LeanConcreteLeftX
		{
			[CompilerGenerated]
			get
			{
				return WD7Rb6nmA4h;
			}
			[CompilerGenerated]
			set
			{
				WD7Rb6nmA4h = value;
			}
		}

		public double LeanConcreteRightX
		{
			[CompilerGenerated]
			get
			{
				return r6BRbrtE5Ar;
			}
			[CompilerGenerated]
			set
			{
				r6BRbrtE5Ar = value;
			}
		}

		public List<Element> IntersectingGrids
		{
			[CompilerGenerated]
			get
			{
				return vIyRbX10Ko6;
			}
			[CompilerGenerated]
			set
			{
				vIyRbX10Ko6 = value;
			}
		}

		public XYZ ViewRight
		{
			[CompilerGenerated]
			get
			{
				return jj9Rb0FL0gW;
			}
			[CompilerGenerated]
			set
			{
				jj9Rb0FL0gW = value;
			}
		}

		public XYZ ViewUp
		{
			[CompilerGenerated]
			get
			{
				return yNORb2nroHy;
			}
			[CompilerGenerated]
			set
			{
				yNORb2nroHy = value;
			}
		}

		public XYZ ViewDirection
		{
			[CompilerGenerated]
			get
			{
				return VQnRbfpsC6a;
			}
			[CompilerGenerated]
			set
			{
				VQnRbfpsC6a = value;
			}
		}

		public XYZ ViewOrigin
		{
			[CompilerGenerated]
			get
			{
				return v6HRbI0ibgF;
			}
			[CompilerGenerated]
			set
			{
				v6HRbI0ibgF = value;
			}
		}

		public Reference TopRef
		{
			[CompilerGenerated]
			get
			{
				return IRGRbyjEiSf;
			}
			[CompilerGenerated]
			set
			{
				IRGRbyjEiSf = value;
			}
		}

		public Reference BottomRef
		{
			[CompilerGenerated]
			get
			{
				return NjoRbS5uHs9;
			}
			[CompilerGenerated]
			set
			{
				NjoRbS5uHs9 = value;
			}
		}

		public Reference LeftRef
		{
			[CompilerGenerated]
			get
			{
				return i9ARbW1VrCX;
			}
			[CompilerGenerated]
			set
			{
				i9ARbW1VrCX = value;
			}
		}

		public Reference RightRef
		{
			[CompilerGenerated]
			get
			{
				return J5QRb8pXPt7;
			}
			[CompilerGenerated]
			set
			{
				J5QRb8pXPt7 = value;
			}
		}

		public Reference LeanConcreteTopRef
		{
			[CompilerGenerated]
			get
			{
				return PHiRb53rpRP;
			}
			[CompilerGenerated]
			set
			{
				PHiRb53rpRP = value;
			}
		}

		public Reference LeanConcreteBottomRef
		{
			[CompilerGenerated]
			get
			{
				return xBERbuoYPuQ;
			}
			[CompilerGenerated]
			set
			{
				xBERbuoYPuQ = value;
			}
		}

		public Reference LeanConcreteLeftRef
		{
			[CompilerGenerated]
			get
			{
				return OmlRb1SKJe4;
			}
			[CompilerGenerated]
			set
			{
				OmlRb1SKJe4 = value;
			}
		}

		public Reference LeanConcreteRightRef
		{
			[CompilerGenerated]
			get
			{
				return xKLRb7Sslu5;
			}
			[CompilerGenerated]
			set
			{
				xKLRb7Sslu5 = value;
			}
		}

		public Element ColumnAbove
		{
			[CompilerGenerated]
			get
			{
				return Y4tRbOI6nkt;
			}
			[CompilerGenerated]
			set
			{
				Y4tRbOI6nkt = value;
			}
		}

		public List<Element> AllColumnsAbove
		{
			[CompilerGenerated]
			get
			{
				return shxRbqFHbU7;
			}
			[CompilerGenerated]
			set
			{
				shxRbqFHbU7 = value;
			}
		}

		public double ColumnLeftX
		{
			[CompilerGenerated]
			get
			{
				return Ja3RbgGr7jg;
			}
			[CompilerGenerated]
			set
			{
				Ja3RbgGr7jg = value;
			}
		}

		public double ColumnRightX
		{
			[CompilerGenerated]
			get
			{
				return gYDRbagTyAy;
			}
			[CompilerGenerated]
			set
			{
				gYDRbagTyAy = value;
			}
		}

		public double ColumnTopZ
		{
			[CompilerGenerated]
			get
			{
				return ViSRbKnuZPf;
			}
			[CompilerGenerated]
			set
			{
				ViSRbKnuZPf = value;
			}
		}

		public double ColumnBottomZ
		{
			[CompilerGenerated]
			get
			{
				return PxZRbE2qcDR;
			}
			[CompilerGenerated]
			set
			{
				PxZRbE2qcDR = value;
			}
		}

		public Element BeamAbove
		{
			[CompilerGenerated]
			get
			{
				return W0vRb4ZoedG;
			}
			[CompilerGenerated]
			set
			{
				W0vRb4ZoedG = value;
			}
		}

		public List<Element> AllIntersectingBeams
		{
			[CompilerGenerated]
			get
			{
				return BlFRboYSgsm;
			}
			[CompilerGenerated]
			set
			{
				BlFRboYSgsm = value;
			}
		}

		public double ColumnBreakLineV
		{
			[CompilerGenerated]
			get
			{
				return GtfRbkoTI6n;
			}
			[CompilerGenerated]
			set
			{
				GtfRbkoTI6n = value;
			}
		}

		internal static bool bMFc4B2lOwjAEp2NjRyg()
		{
			return txrVkD2l7tTbXaWdeLT4 == null;
		}
	}

	private class htbCLpRbAVeARcsd1l1d
	{
		[CompilerGenerated]
		private double Kt2RbFFYtHZ;

		[CompilerGenerated]
		private Reference NvYRbYrW8Ut;

		internal static object GGnwhl2lgs6ejBfJf1nH;

		public double Value
		{
			[CompilerGenerated]
			get
			{
				return Kt2RbFFYtHZ;
			}
			[CompilerGenerated]
			set
			{
				Kt2RbFFYtHZ = value;
			}
		}

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return NvYRbYrW8Ut;
			}
			[CompilerGenerated]
			set
			{
				NvYRbYrW8Ut = value;
			}
		}

		internal static bool RrRcvJ2la45Shymq83Ac()
		{
			return GGnwhl2lgs6ejBfJf1nH == null;
		}
	}

	private class MLE67YRbdWMDpover4OZ
	{
		[CompilerGenerated]
		private Rebar NRpRbphTIPR;

		[CompilerGenerated]
		private string M2gRbtFR3tD;

		[CompilerGenerated]
		private bool lDJRbzZEP49;

		[CompilerGenerated]
		private Reference PujRvVOBHoP;

		[CompilerGenerated]
		private XYZ GiLRvn0t10b;

		[CompilerGenerated]
		private FamilySymbol sxBRvsWkEdK;

		[CompilerGenerated]
		private double oPeRvHmdWUt;

		internal static object E3jVNe2lE9qwfgWnjY9O;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return NRpRbphTIPR;
			}
			[CompilerGenerated]
			set
			{
				NRpRbphTIPR = value;
			}
		}

		public string LayerType
		{
			[CompilerGenerated]
			get
			{
				return M2gRbtFR3tD;
			}
			[CompilerGenerated]
			set
			{
				M2gRbtFR3tD = value;
			}
		}

		public bool IsDot
		{
			[CompilerGenerated]
			get
			{
				return lDJRbzZEP49;
			}
			[CompilerGenerated]
			set
			{
				lDJRbzZEP49 = value;
			}
		}

		public Reference TagReference
		{
			[CompilerGenerated]
			get
			{
				return PujRvVOBHoP;
			}
			[CompilerGenerated]
			set
			{
				PujRvVOBHoP = value;
			}
		}

		public XYZ LeaderEnd
		{
			[CompilerGenerated]
			get
			{
				return GiLRvn0t10b;
			}
			[CompilerGenerated]
			set
			{
				GiLRvn0t10b = value;
			}
		}

		public FamilySymbol TagType
		{
			[CompilerGenerated]
			get
			{
				return sxBRvsWkEdK;
			}
			[CompilerGenerated]
			set
			{
				sxBRvsWkEdK = value;
			}
		}

		public double Z_Score
		{
			[CompilerGenerated]
			get
			{
				return oPeRvHmdWUt;
			}
			[CompilerGenerated]
			set
			{
				oPeRvHmdWUt = value;
			}
		}

		internal static bool LGY9Mh2l4aHGwcLl6nK6()
		{
			return E3jVNe2lE9qwfgWnjY9O == null;
		}
	}

	private readonly UIApplication vtRiTntD6G5;

	private readonly UIDocument mqTiTsa4p9C;

	private readonly Document v0viTHTZ7bh;

	private readonly McnMongDonSettings WYLiTUOSp0e;

	[CompilerGenerated]
	private ElementId Ba8iTLjTikn = ElementId.InvalidElementId;

	private static object yrNP4bQVyQCkWABdwga8;

	public ElementId TargetFoundationElementId
	{
		[CompilerGenerated]
		get
		{
			return Ba8iTLjTikn;
		}
		[CompilerGenerated]
		set
		{
			Ba8iTLjTikn = value;
		}
	}

	public McnMongDonAnnotator(UIDocument uidocument_1, McnMongDonSettings mcnMongDonSettings_1)
	{
		mqTiTsa4p9C = uidocument_1;
		vtRiTntD6G5 = mqTiTsa4p9C.Application;
		v0viTHTZ7bh = mqTiTsa4p9C.Document;
		WYLiTUOSp0e = mcnMongDonSettings_1;
	}

	private void Log(string message)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "McnMongDon.log"), $"{DateTime.Now:HH:mm:ss} - {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	public void RinicXmOnJq(ViewSection viewSection_0 = null)
	{
		ViewSection viewSection = viewSection_0 ?? (v0viTHTZ7bh.ActiveView as ViewSection);
		if (viewSection == null)
		{
			TaskDialog.Show(Strings.Common_Dialog_Warning, "Vui lòng chạy lệnh trên View Section/Detail hoặc chọn Sheet chứa section view.");
			return;
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(Path.Combine(text, "McnMongDon.log"), $"=== START RUN: {DateTime.Now} ==={Environment.NewLine}");
		}
		catch
		{
		}
		Log($"Active View: {viewSection.Name} (Id: {viewSection.Id})");
		using Transaction transaction = new Transaction(v0viTHTZ7bh, "Auto Dim/Tag MCN Móng Cọc");
		transaction.Start();
		try
		{
			ElementId viewTemplateId = viewSection.ViewTemplateId;
			bool flag = false;
			bool bool_ = false;
			try
			{
				if (viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
				{
					viewSection.ViewTemplateId = ElementId.InvalidElementId;
					flag = true;
					Log("View Template removed temporarily for annotation.");
				}
				if (viewSection.DetailLevel != ViewDetailLevel.Fine)
				{
					viewSection.DetailLevel = ViewDetailLevel.Fine;
				}
				v0viTHTZ7bh.Regenerate();
				bool_ = true;
			}
			catch (Exception ex)
			{
				Log("WARNING: Could not modify view settings: " + ex.Message);
			}
			Log("0. Cleanup Existing Elements...");
			if (WYLiTUOSp0e.CleanupTags || WYLiTUOSp0e.CleanupDimensions || WYLiTUOSp0e.CleanupDetailLines || WYLiTUOSp0e.CleanupDetailComponents)
			{
				try
				{
					hd5ic0cpHbm(viewSection);
				}
				catch (Exception ex2)
				{
					Log("ERROR Cleanup: " + ex2.Message);
				}
			}
			v0viTHTZ7bh.Regenerate();
			Log("1. Finding Target Foundation...");
			Element element = aeoic26PBVB(viewSection);
			if (element != null)
			{
				Log($"Using Foundation: {element.Name} (Id: {element.Id})");
			}
			if (element != null)
			{
				Log($"FOUND Foundation: {element.Name} (Id: {element.Id})");
				Log("2. Analyzing Geometry...");
				j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo2 = ej9icfBVMo4(viewSection, element);
				if (j5fr5KRbcgb90W3Sw0uo2 != null)
				{
					Log($"Geometry Analyzed. BBox: {j5fr5KRbcgb90W3Sw0uo2.BBox.Min} - {j5fr5KRbcgb90W3Sw0uo2.BBox.Max}");
					Log($"Refs Status: Top={j5fr5KRbcgb90W3Sw0uo2.TopRef != null}, Bottom={j5fr5KRbcgb90W3Sw0uo2.BottomRef != null}, Left={j5fr5KRbcgb90W3Sw0uo2.LeftRef != null}, Right={j5fr5KRbcgb90W3Sw0uo2.RightRef != null}");
					Log($"Grids: {j5fr5KRbcgb90W3Sw0uo2.IntersectingGrids.Count}, LeanConcrete: {((j5fr5KRbcgb90W3Sw0uo2.LeanConcrete == null) ? "No" : "Yes")}");
					if (WYLiTUOSp0e.IsCreateDimHeight)
					{
						Log("3. Creating Height Dims...");
						try
						{
							IGWicaUhx8b(viewSection, element, j5fr5KRbcgb90W3Sw0uo2);
						}
						catch (Exception ex3)
						{
							Log("ERROR Step 3: " + ex3.Message);
						}
					}
					if (WYLiTUOSp0e.IsCreateDimBottom)
					{
						Log("4. Creating Bottom Dims...");
						try
						{
							Ut7ic4HVENv(viewSection, element, j5fr5KRbcgb90W3Sw0uo2);
						}
						catch (Exception ex4)
						{
							Log("ERROR Step 4: " + ex4.Message);
						}
					}
					if (WYLiTUOSp0e.IsCreateSpotElevation)
					{
						Log("5. Creating Spot Elevations...");
						try
						{
							OTCickbp6V5(viewSection, element, j5fr5KRbcgb90W3Sw0uo2);
						}
						catch (Exception ex5)
						{
							Log("ERROR Step 5: " + ex5.Message);
						}
					}
					Log("6. Tagging Rebars...");
					try
					{
						LvnicAo1V1N(viewSection, element, j5fr5KRbcgb90W3Sw0uo2, bool_);
					}
					catch (Exception ex6)
					{
						Log("ERROR Step 6: " + ex6.Message);
					}
					if (WYLiTUOSp0e.IsCreateBreakLine)
					{
						Log("7. Creating Break Lines...");
						try
						{
							CNeicpp3605(viewSection, j5fr5KRbcgb90W3Sw0uo2);
						}
						catch (Exception ex7)
						{
							Log("ERROR Step 7: " + ex7.Message);
						}
					}
					Log("8. Expanding crop box for annotations...");
					try
					{
						xMdiczkTvvo(viewSection, j5fr5KRbcgb90W3Sw0uo2);
					}
					catch (Exception ex8)
					{
						Log("ERROR Step 8: " + ex8.Message);
					}
					if (flag && viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
					{
						try
						{
							viewSection.ViewTemplateId = viewTemplateId;
							Log("View Template restored.");
						}
						catch (Exception ex9)
						{
							Log("WARNING: Could not restore View Template: " + ex9.Message);
						}
					}
					Log("Committing Transaction...");
					transaction.Commit();
					Log("SUCCESS.");
				}
				else
				{
					Log("ERROR: Geometry Analysis failed (returns null).");
					transaction.RollBack();
					TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể phân tích Geometry của Móng.\n(BoundingBox is null?)");
				}
			}
			else
			{
				Log("ERROR: No Foundation found.");
				transaction.RollBack();
				Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon"), "McnMongDon.log");
				TaskDialog.Show("Error", "Không tìm thấy móng nào trong View này! (Xem log)");
			}
		}
		catch (Exception ex10)
		{
			Log($"EXCEPTION FATAL: {ex10}");
			transaction.RollBack();
			Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon"), "McnMongDon.log");
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex10.Message));
		}
	}

	private void hd5ic0cpHbm(ViewSection viewSection_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (WYLiTUOSp0e.CleanupTags)
		{
			ICollection<ElementId> collection = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfClass(typeof(IndependentTag)).ToElementIds();
			list.AddRange(collection);
		}
		if (WYLiTUOSp0e.CleanupDimensions)
		{
			ICollection<ElementId> collection2 = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfClass(typeof(Dimension)).ToElementIds();
			list.AddRange(collection2);
			ICollection<ElementId> collection3 = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfClass(typeof(SpotDimension)).ToElementIds();
			list.AddRange(collection3);
		}
		if (WYLiTUOSp0e.CleanupDetailLines)
		{
			ICollection<ElementId> collection4 = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Lines).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection4);
		}
		if (WYLiTUOSp0e.CleanupDetailComponents)
		{
			ICollection<ElementId> collection5 = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_DetailComponents).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection5);
			list.AddRange(new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfClass(typeof(FilledRegion)).WhereElementIsNotElementType().ToElementIds());
		}
		foreach (ElementId item in list)
		{
			try
			{
				v0viTHTZ7bh.Delete(item);
			}
			catch
			{
			}
		}
	}

	private Element aeoic26PBVB(ViewSection viewSection_0)
	{
		if (TargetFoundationElementId != null && TargetFoundationElementId != ElementId.InvalidElementId)
		{
			Element element = v0viTHTZ7bh.GetElement(TargetFoundationElementId);
			if (element != null)
			{
				return element;
			}
		}
		string qfYRvMUSrEj = WYLiTUOSp0e.SelectedFoundationTypeName;
		Log("FindTargetFoundation: TargetTypeName='" + (qfYRvMUSrEj ?? "(auto)") + "'");
		List<Element> list = (from e in new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
			where e.get_BoundingBox((View)viewSection_0) != null
			select e).Where((Element e) =>
		{
			string name = e.Name;
			Element element2 = v0viTHTZ7bh.GetElement(e.GetTypeId());
			object obj;
			if (element2 == null)
			{
				obj = null;
			}
			else
			{
				obj = element2.Name;
				if (obj != null)
				{
					goto IL_002b;
				}
			}
			obj = "";
			goto IL_002b;
			IL_002b:
			string text = (string)obj;
			return name.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) < 0;
		}).ToList();
		if (!string.IsNullOrEmpty(qfYRvMUSrEj))
		{
			List<Element> list2 = list.Where((Element e) => e.Name == qfYRvMUSrEj).ToList();
			Log($"Filter by TypeName '{qfYRvMUSrEj}': {list2.Count}/{list.Count} matches.");
			if (list2.Count > 0)
			{
				list = list2;
			}
		}
		list = list.OrderByDescending((Element e) =>
		{
			BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)viewSection_0);
			return (boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X) * (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z);
		}).ToList();
		Log($"Found {list.Count} Visible Foundations in View.");
		foreach (Element item in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)viewSection_0);
			double value = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z);
			Log($" - Candidate: {item.Name} (Id: {item.Id}), Area: {value:F2}");
		}
		return list.FirstOrDefault();
	}

	private j5fr5KRbcgb90W3Sw0uo ej9icfBVMo4(ViewSection viewSection_0, Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)viewSection_0);
		if (boundingBoxXYZ != null)
		{
			j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo2 = new j5fr5KRbcgb90W3Sw0uo
			{
				BBox = boundingBoxXYZ,
				TopZ = boundingBoxXYZ.Max.Z,
				BottomZ = boundingBoxXYZ.Min.Z,
				Height = boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z,
				LeftX = boundingBoxXYZ.Min.X,
				RightX = boundingBoxXYZ.Max.X,
				FoundationId = element_0.Id,
				ViewRight = viewSection_0.RightDirection,
				ViewUp = viewSection_0.UpDirection,
				ViewDirection = viewSection_0.ViewDirection,
				ViewOrigin = viewSection_0.Origin,
				ColumnLeftX = boundingBoxXYZ.Min.X + 0.5,
				ColumnRightX = boundingBoxXYZ.Max.X - 0.5,
				WorldTopZ = boundingBoxXYZ.Max.Z,
				WorldBottomZ = boundingBoxXYZ.Min.Z,
				WorldLeftX = boundingBoxXYZ.Min.X,
				WorldRightX = boundingBoxXYZ.Max.X
			};
			j5fr5KRbcgb90W3Sw0uo2.TopRef = null;
			j5fr5KRbcgb90W3Sw0uo2.BottomRef = null;
			j5fr5KRbcgb90W3Sw0uo2.LeftRef = null;
			j5fr5KRbcgb90W3Sw0uo2.RightRef = null;
			d3FicI0msxJ(viewSection_0, element_0, j5fr5KRbcgb90W3Sw0uo2);
			vByic8Kea0b(viewSection_0, j5fr5KRbcgb90W3Sw0uo2);
			u6oic5XCWRy(viewSection_0, j5fr5KRbcgb90W3Sw0uo2);
			wOgicukUhoW(viewSection_0, j5fr5KRbcgb90W3Sw0uo2);
			return j5fr5KRbcgb90W3Sw0uo2;
		}
		return null;
	}

	private void d3FicI0msxJ(ViewSection viewSection_0, Element element_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		Options options = new Options
		{
			View = viewSection_0,
			ComputeReferences = true,
			IncludeNonVisibleObjects = false
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return;
		}
		Log($"Analyzing Geometry for Element {element_0.Id}: Name={element_0.Name}");
		List<Solid> list = new List<Solid>();
		List<(Solid, Transform)> list2 = new List<(Solid, Transform)>();
		foreach (GeometryObject item3 in geometryElement)
		{
			if (item3 is Solid { Volume: not (<=0.0) } solid)
			{
				list.Add(solid);
			}
			else
			{
				if (!(item3 is GeometryInstance geometryInstance))
				{
					continue;
				}
				GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
				Transform transform = geometryInstance.Transform;
				if (!(symbolGeometry != null))
				{
					continue;
				}
				foreach (GeometryObject item4 in symbolGeometry)
				{
					if (item4 is Solid { Volume: >0.0 } solid2)
					{
						list2.Add((solid2, transform));
					}
				}
			}
		}
		foreach (Solid item5 in list)
		{
			string text = IvFicyED6y2(item5);
			Log($" - Top-level Solid found. SubCat: {text}, Faces: {item5.Faces.Size}");
			wGIicSmiLZK(item5, j5fr5KRbcgb90W3Sw0uo_0, bool_0: false, Transform.Identity, text);
		}
		foreach (var item6 in list2)
		{
			Solid item = item6.Item1;
			Transform item2 = item6.Item2;
			string text2 = IvFicyED6y2(item);
			Log($" - Symbol Solid found. SubCat: {text2}, Faces: {item.Faces.Size}");
			wGIicSmiLZK(item, j5fr5KRbcgb90W3Sw0uo_0, bool_0: true, item2, text2);
		}
	}

	private string IvFicyED6y2(Solid solid_0)
	{
		if (!(solid_0.GraphicsStyleId != ElementId.InvalidElementId) || !(v0viTHTZ7bh.GetElement(solid_0.GraphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle))
		{
			return "";
		}
		return graphicsStyle.GraphicsStyleCategory.Name;
	}

	private void wGIicSmiLZK(Solid solid_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0, bool bool_0, Transform transform_0, string string_0)
	{
		foreach (Face face in solid_0.Faces)
		{
			if (!(face is PlanarFace planarFace))
			{
				continue;
			}
			XYZ xYZ = (bool_0 ? transform_0.OfVector(planarFace.FaceNormal) : planarFace.FaceNormal);
			XYZ xYZ2 = (bool_0 ? transform_0.OfPoint(planarFace.Origin) : planarFace.Origin);
			Log($"   - Face Normal: {xYZ}, OriginZ: {xYZ2.Z:F2} (transformed={bool_0})");
			double num = xYZ.DotProduct(new XYZ(0.0, 0.0, 1.0));
			if (!(string_0 == "BTL"))
			{
				if (num <= 0.9)
				{
					if (num >= -0.9)
					{
						double num2 = xYZ.DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
						Log($"     -> DotX with ViewRight: {num2:F2}");
						if (num2 >= -0.9)
						{
							if (num2 > 0.9)
							{
								double num3 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
								if (j5fr5KRbcgb90W3Sw0uo_0.RightRef == null || num3 > j5fr5KRbcgb90W3Sw0uo_0.RightX)
								{
									j5fr5KRbcgb90W3Sw0uo_0.RightRef = planarFace.Reference;
									j5fr5KRbcgb90W3Sw0uo_0.RightX = num3;
									Log($"     -> MATCHED RIGHT (ViewX={j5fr5KRbcgb90W3Sw0uo_0.RightX:F2})");
								}
							}
						}
						else
						{
							double num4 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
							if (j5fr5KRbcgb90W3Sw0uo_0.LeftRef == null || num4 < j5fr5KRbcgb90W3Sw0uo_0.LeftX)
							{
								j5fr5KRbcgb90W3Sw0uo_0.LeftRef = planarFace.Reference;
								j5fr5KRbcgb90W3Sw0uo_0.LeftX = num4;
								Log($"     -> MATCHED LEFT (ViewX={j5fr5KRbcgb90W3Sw0uo_0.LeftX:F2})");
							}
						}
					}
					else
					{
						double num5 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewUp);
						if (j5fr5KRbcgb90W3Sw0uo_0.BottomRef == null || num5 < j5fr5KRbcgb90W3Sw0uo_0.BottomZ)
						{
							j5fr5KRbcgb90W3Sw0uo_0.BottomRef = planarFace.Reference;
							j5fr5KRbcgb90W3Sw0uo_0.BottomZ = num5;
							Log($"     -> MATCHED BOTTOM (ViewZ={j5fr5KRbcgb90W3Sw0uo_0.BottomZ:F2})");
						}
					}
				}
				else
				{
					double num6 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewUp);
					if (j5fr5KRbcgb90W3Sw0uo_0.TopRef == null || num6 > j5fr5KRbcgb90W3Sw0uo_0.TopZ)
					{
						j5fr5KRbcgb90W3Sw0uo_0.TopRef = planarFace.Reference;
						j5fr5KRbcgb90W3Sw0uo_0.TopZ = num6;
						Log($"     -> MATCHED TOP (ViewZ={j5fr5KRbcgb90W3Sw0uo_0.TopZ:F2})");
					}
				}
			}
			else if (!(num <= 0.9))
			{
				double num7 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewUp);
				if (j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteTopRef == null || num7 > j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteTopZ)
				{
					j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteTopRef = planarFace.Reference;
					j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteTopZ = num7;
				}
			}
			else if (num >= -0.9)
			{
				double num8 = xYZ.DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
				if (num8 >= -0.9)
				{
					if (num8 > 0.9)
					{
						double num9 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
						if (j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightRef == null || num9 > j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightX)
						{
							j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightRef = planarFace.Reference;
							j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightX = num9;
							Log($"     -> MATCHED BTL RIGHT (ViewX={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightX:F2})");
						}
					}
				}
				else
				{
					double num10 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
					if (j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftRef == null || num10 < j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftX)
					{
						j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftRef = planarFace.Reference;
						j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftX = num10;
						Log($"     -> MATCHED BTL LEFT (ViewX={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftX:F2})");
					}
				}
			}
			else
			{
				double num11 = (xYZ2 - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewUp);
				if (j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomRef == null || num11 < j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomZ)
				{
					j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomRef = planarFace.Reference;
					j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomZ = num11;
				}
			}
		}
	}

	private bool rcPicWckBgR(XYZ xyz_0, XYZ xyz_1, double double_0 = 0.01)
	{
		return Math.Abs(Math.Abs(xyz_0.DotProduct(xyz_1)) - 1.0) < double_0;
	}

	private void vByic8Kea0b(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		double num = 0.49212598425196846;
		Log($"FindLeanConcrete: Looking for StructuralFoundation with thickness < 150mm, WorldBottomZ={j5fr5KRbcgb90W3Sw0uo_0.WorldBottomZ:F4}");
		List<Element> list = (from e in new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
			where e.Id != j5fr5KRbcgb90W3Sw0uo_0.FoundationId
			select e).ToList();
		Log($"FindLeanConcrete: {list.Count} other StructuralFoundation elements in view");
		List<Element> list2 = new List<Element>();
		foreach (Element item in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
			double z;
			double num2;
			double value;
			object obj;
			if (boundingBoxXYZ != null)
			{
				z = boundingBoxXYZ.Max.Z;
				num2 = boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z;
				value = num2 * 304.8;
				if (!(item is FamilyInstance { Symbol: var symbol }))
				{
					obj = "";
				}
				else
				{
					if (symbol != null)
					{
						obj = symbol.FamilyName;
						if (obj != null)
						{
							goto IL_0149;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
				}
				goto IL_0149;
			}
			Log($"  Element {item.Id}: BBox=null, skipped");
			continue;
			IL_0170:
			object obj2;
			string value2 = (string)obj2;
			bool flag = Math.Abs(z - j5fr5KRbcgb90W3Sw0uo_0.WorldBottomZ) < 0.5;
			bool flag2 = num2 < num;
			string value3;
			Log($"  Element {item.Id} '{value3}' Type='{value2}': WorldTopZ={z:F4}, Height={value:F0}mm, topNear={flag}, thin={flag2}");
			if (flag & flag2)
			{
				list2.Add(item);
				Log("    -> MATCHED as BT lót!");
			}
			continue;
			IL_0149:
			value3 = (string)obj;
			if (item is FamilyInstance { Symbol: var symbol2 })
			{
				if (symbol2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = symbol2.Name;
					if (obj2 != null)
					{
						goto IL_0170;
					}
				}
				obj2 = "";
			}
			else
			{
				obj2 = "";
			}
			goto IL_0170;
		}
		if (list2.Any())
		{
			j5fr5KRbcgb90W3Sw0uo_0.LeanConcrete = list2.First();
			BoundingBoxXYZ boundingBoxXYZ2 = list2.First().get_BoundingBox((View)null);
			double z2 = boundingBoxXYZ2.Min.Z;
			double z3 = boundingBoxXYZ2.Max.Z;
			Log($"FindLeanConcrete: FOUND! Id={j5fr5KRbcgb90W3Sw0uo_0.LeanConcrete.Id}, WorldTopZ={z3:F4}, WorldBottomZ={z2:F4}");
			Options options = new Options
			{
				View = viewSection_0,
				ComputeReferences = true
			};
			GeometryElement geometryElement = j5fr5KRbcgb90W3Sw0uo_0.LeanConcrete.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item2 in geometryElement)
				{
					if (!(item2 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace)
						{
							double num3 = planarFace.FaceNormal.DotProduct(new XYZ(0.0, 0.0, 1.0));
							if (num3 < -0.9 && Math.Abs(planarFace.Origin.Z - z2) < 0.1)
							{
								j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomRef = planarFace.Reference;
								j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomZ = (planarFace.Origin - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewUp);
							}
							if (num3 > 0.9 && Math.Abs(planarFace.Origin.Z - z3) < 0.1)
							{
								j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteTopZ = (planarFace.Origin - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewUp);
							}
							double num4 = planarFace.FaceNormal.DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
							if (!(num4 >= -0.9))
							{
								j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftRef = planarFace.Reference;
								j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftX = (planarFace.Origin - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
							}
							if (num4 > 0.9)
							{
								j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightRef = planarFace.Reference;
								j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightX = (planarFace.Origin - j5fr5KRbcgb90W3Sw0uo_0.ViewOrigin).DotProduct(j5fr5KRbcgb90W3Sw0uo_0.ViewRight);
							}
						}
					}
				}
			}
			Log($"FindLeanConcrete: ViewRelative - TopZ={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteTopZ:F4}, BottomZ={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomZ:F4}, LeftX={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftX:F4}, RightX={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightX:F4}");
			Log($"FindLeanConcrete: Refs - Bottom={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomRef != null}, Left={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftRef != null}, Right={j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteRightRef != null}");
		}
		else
		{
			Log("FindLeanConcrete: NOT FOUND - no matching element");
		}
	}

	private void u6oic5XCWRy(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		foreach (Element item in new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().ToElements()
			.ToList())
		{
			if (item is Grid { Curve: Line curve } grid && Math.Abs(curve.Direction.DotProduct(viewSection_0.ViewDirection)) > 0.9)
			{
				j5fr5KRbcgb90W3Sw0uo_0.IntersectingGrids.Add(grid);
			}
		}
	}

	private void wOgicukUhoW(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		Element element = v0viTHTZ7bh.GetElement(j5fr5KRbcgb90W3Sw0uo_0.FoundationId);
		object obj;
		if (element == null)
		{
			obj = null;
		}
		else
		{
			obj = element.get_BoundingBox((View)null);
			if (obj != null)
			{
				goto IL_0035;
			}
		}
		obj = j5fr5KRbcgb90W3Sw0uo_0.BBox;
		goto IL_0035;
		IL_0035:
		BoundingBoxXYZ FR7RvwliIru = (BoundingBoxXYZ)obj;
		double xtQRvRy6mVg = FR7RvwliIru.Min.X - 0.5;
		double fxlRvJQqfDJ = FR7RvwliIru.Max.X + 0.5;
		double GQHRvDTir7a = FR7RvwliIru.Min.Y - 0.5;
		double A7HRvbS2vfO = FR7RvwliIru.Max.Y + 0.5;
		double xJxRvP87qjM = FR7RvwliIru.Min.Z - 0.5;
		double jeQRvZZhTsI = FR7RvwliIru.Max.Z + 2.5;
		XYZ Q5ORvQXfLpK = (FR7RvwliIru.Min + FR7RvwliIru.Max) * 0.5;
		XYZ ilBRvvikctN = viewSection_0.RightDirection;
		XYZ pFDRvhs93Z7 = viewSection_0.UpDirection;
		XYZ aQvRvBBQqKj = viewSection_0.ViewDirection;
		List<Element> source = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
			.Where((Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null) ?? e.get_BoundingBox((View)viewSection_0);
				return boundingBoxXYZ != null && ((!(boundingBoxXYZ.Min.Z > jeQRvZZhTsI) && boundingBoxXYZ.Max.Z >= xJxRvP87qjM) & (!(boundingBoxXYZ.Max.X <= xtQRvRy6mVg) && boundingBoxXYZ.Min.X < fxlRvJQqfDJ && boundingBoxXYZ.Max.Y > GQHRvDTir7a && boundingBoxXYZ.Min.Y < A7HRvbS2vfO));
			})
			.ToList();
		List<Element> source2 = (j5fr5KRbcgb90W3Sw0uo_0.AllIntersectingBeams = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
			.Where((Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null) ?? e.get_BoundingBox((View)viewSection_0);
				return boundingBoxXYZ != null && ((!(boundingBoxXYZ.Min.Z > jeQRvZZhTsI + 1.5) && boundingBoxXYZ.Max.Z >= xJxRvP87qjM) & (!(boundingBoxXYZ.Max.X <= xtQRvRy6mVg) && boundingBoxXYZ.Min.X < fxlRvJQqfDJ && boundingBoxXYZ.Max.Y > GQHRvDTir7a && boundingBoxXYZ.Min.Y < A7HRvbS2vfO));
			})
			.ToList());
		List<Element> source3 = source2.Where((Element e) =>
		{
			if (!(e.Location is LocationCurve locationCurve))
			{
				return false;
			}
			XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
			double num = Math.Abs(xYZ.DotProduct(ilBRvvikctN));
			double num2 = Math.Abs(xYZ.DotProduct(aQvRvBBQqKj));
			return !(num <= 0.7) && num2 < 0.5;
		}).ToList();
		if (source.Any())
		{
			var list2 = (from x in source.Select((Element c) =>
				{
					BoundingBoxXYZ boundingBoxXYZ = c.get_BoundingBox((View)null) ?? c.get_BoundingBox((View)viewSection_0);
					XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
					CpJict3S2XZ(boundingBoxXYZ, viewSection_0.Origin, ilBRvvikctN, pFDRvhs93Z7, out var double_, out var double_2, out var double_3, out var double_4);
					double uMid = (double_ + double_2) * 0.5;
					double distZ = Math.Abs(boundingBoxXYZ.Min.Z - FR7RvwliIru.Max.Z);
					double distXY = Math.Sqrt(Math.Pow(xYZ.X - Q5ORvQXfLpK.X, 2.0) + Math.Pow(xYZ.Y - Q5ORvQXfLpK.Y, 2.0));
					return new
					{
						Col = c,
						BB = boundingBoxXYZ,
						uMin = double_,
						uMax = double_2,
						vMin = double_3,
						vMax = double_4,
						uMid = uMid,
						distZ = distZ,
						distXY = distXY
					};
				})
				orderby x.distZ, x.distXY
				select x).ToList();
			j5fr5KRbcgb90W3Sw0uo_0.AllColumnsAbove.Clear();
			List<double> list3 = new List<double>();
			foreach (var TIuRvr1YlJH in list2)
			{
				if (!list3.Any((double u) => Math.Abs(u - TIuRvr1YlJH.uMid) < 0.25))
				{
					list3.Add(TIuRvr1YlJH.uMid);
					j5fr5KRbcgb90W3Sw0uo_0.AllColumnsAbove.Add(TIuRvr1YlJH.Col);
				}
			}
			var anon = list2.First();
			j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove = anon.Col;
			j5fr5KRbcgb90W3Sw0uo_0.ColumnLeftX = list2.Min(x => x.uMin);
			j5fr5KRbcgb90W3Sw0uo_0.ColumnRightX = list2.Max(x => x.uMax);
			j5fr5KRbcgb90W3Sw0uo_0.ColumnTopZ = list2.Max(x => x.vMax);
			j5fr5KRbcgb90W3Sw0uo_0.ColumnBottomZ = list2.Min(x => x.vMin);
		}
		if (source3.Any())
		{
			Element beamAbove = source3.OrderBy((Element b) =>
			{
				BoundingBoxXYZ boundingBoxXYZ = b.get_BoundingBox((View)null) ?? b.get_BoundingBox((View)viewSection_0);
				XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
				return Math.Sqrt(Math.Pow(xYZ.X - Q5ORvQXfLpK.X, 2.0) + Math.Pow(xYZ.Y - Q5ORvQXfLpK.Y, 2.0));
			}).First();
			j5fr5KRbcgb90W3Sw0uo_0.BeamAbove = beamAbove;
		}
	}

	private void QCDic1pRBwR(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0, XYZ xyz_0, XYZ xyz_1, List<htbCLpRbAVeARcsd1l1d> list_0)
	{
		if (j5fr5KRbcgb90W3Sw0uo_0?.AllColumnsAbove == null || j5fr5KRbcgb90W3Sw0uo_0.AllColumnsAbove.Count <= 1)
		{
			return;
		}
		Options options = new Options
		{
			View = viewSection_0,
			ComputeReferences = true
		};
		foreach (Element item in j5fr5KRbcgb90W3Sw0uo_0.AllColumnsAbove)
		{
			if (item == null || (j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove != null && item.Id == j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove.Id))
			{
				continue;
			}
			try
			{
				GeometryElement geometryElement = item.get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryElement)
				{
					Solid solid = null;
					Transform transform = null;
					if (!(item2 is Solid { Volume: >0.0 } solid2))
					{
						if (item2 is GeometryInstance geometryInstance)
						{
							GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
							transform = geometryInstance.Transform;
							if (symbolGeometry != null)
							{
								foreach (GeometryObject item3 in symbolGeometry)
								{
									if (item3 is Solid { Volume: not (<=0.0) } solid3)
									{
										solid = solid3;
										transform = geometryInstance.Transform;
										break;
									}
								}
							}
						}
					}
					else
					{
						solid = solid2;
					}
					if (solid == null)
					{
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						if (edge.Reference == null)
						{
							continue;
						}
						Curve curve = edge.AsCurve();
						if ((object)curve == null)
						{
							continue;
						}
						XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
						if (Math.Abs(((transform == null) ? xYZ : transform.OfVector(xYZ)).DotProduct(xyz_1)) > 0.9)
						{
							XYZ endPoint = curve.GetEndPoint(0);
							XYZ xYZ2 = ((transform == null) ? endPoint : transform.OfPoint(endPoint));
							double HjLRv0puydM = (xYZ2 - viewSection_0.Origin).DotProduct(xyz_0);
							if (!list_0.Any((htbCLpRbAVeARcsd1l1d r) => Math.Abs(r.Value - HjLRv0puydM) < 0.01))
							{
								list_0.Add(new htbCLpRbAVeARcsd1l1d
								{
									Value = HjLRv0puydM,
									Ref = edge.Reference
								});
							}
						}
					}
				}
			}
			catch
			{
			}
		}
	}

	private void Efcic754UQQ(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0, FamilySymbol familySymbol_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0)
	{
		if (j5fr5KRbcgb90W3Sw0uo_0 == null || familySymbol_0 == null || j5fr5KRbcgb90W3Sw0uo_0.AllColumnsAbove == null || j5fr5KRbcgb90W3Sw0uo_0.AllColumnsAbove.Count <= 1)
		{
			return;
		}
		foreach (Element item in j5fr5KRbcgb90W3Sw0uo_0.AllColumnsAbove)
		{
			if (item == null || (j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove != null && item.Id == j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove.Id))
			{
				continue;
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					CpJict3S2XZ(boundingBoxXYZ, xyz_0, xyz_1, xyz_2, out var double_1, out var double_2, out var _, out var _);
					if (Math.Abs(double_2 - double_1) >= 0.01)
					{
						XYZ endpoint = xyz_0 + double_2 * xyz_1 + double_0 * xyz_2;
						XYZ endpoint2 = xyz_0 + double_1 * xyz_1 + double_0 * xyz_2;
						v0viTHTZ7bh.Create.NewFamilyInstance(Line.CreateBound(endpoint, endpoint2), familySymbol_0, viewSection_0);
					}
				}
			}
			catch
			{
			}
		}
	}

	private string YOkicO43y03(Rebar rebar_0, Element element_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0020;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0020;
		IL_0020:
		string text = (string)obj;
		if (!string.IsNullOrWhiteSpace(text))
		{
			if ((!string.IsNullOrEmpty(WYLiTUOSp0e.TopLayerComment) && text.IndexOf(WYLiTUOSp0e.TopLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(WYLiTUOSp0e.BottomLayerComment) && text.IndexOf(WYLiTUOSp0e.BottomLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(WYLiTUOSp0e.SideHorizontalLayerComment) && text.IndexOf(WYLiTUOSp0e.SideHorizontalLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(WYLiTUOSp0e.SideVerticalLayerComment) && text.IndexOf(WYLiTUOSp0e.SideVerticalLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(WYLiTUOSp0e.ConstructionLayerComment) && text.IndexOf(WYLiTUOSp0e.ConstructionLayerComment, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return text;
			}
			if (text.IndexOf("dưới", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("duoi", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (!string.IsNullOrEmpty(WYLiTUOSp0e.BottomLayerComment))
				{
					return WYLiTUOSp0e.BottomLayerComment;
				}
				return "Thép lớp dưới";
			}
			if (text.IndexOf("trên", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("tren", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (!string.IsNullOrEmpty(WYLiTUOSp0e.TopLayerComment))
				{
					return WYLiTUOSp0e.TopLayerComment;
				}
				return "Thép lớp trên";
			}
		}
		try
		{
			ElementId hostId = rebar_0.GetHostId();
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar_0).get_BoundingBox((View)null);
			if (hostId == element_0.Id && boundingBoxXYZ != null && boundingBoxXYZ2 != null)
			{
				double num = (boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) * 0.5;
				double num2 = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) * 0.5;
				if (num > num2 + 0.15)
				{
					return (!string.IsNullOrEmpty(WYLiTUOSp0e.TopLayerComment)) ? WYLiTUOSp0e.TopLayerComment : "Thép lớp trên";
				}
				return string.IsNullOrEmpty(WYLiTUOSp0e.BottomLayerComment) ? "Thép lớp dưới" : WYLiTUOSp0e.BottomLayerComment;
			}
			if (j5fr5KRbcgb90W3Sw0uo_0?.ColumnAbove != null && hostId == j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove.Id)
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				double num3 = 0.0;
				double num4 = 0.0;
				foreach (Curve item in centerlineCurves)
				{
					XYZ xYZ = item.GetEndPoint(1) - item.GetEndPoint(0);
					if (Math.Abs(xYZ.Z) <= xYZ.GetLength() * 0.7)
					{
						num4 = Math.Max(num4, item.Length);
					}
					else
					{
						num3 = Math.Max(num3, item.Length);
					}
				}
				if (num3 > num4)
				{
					return (!string.IsNullOrEmpty(WYLiTUOSp0e.SideVerticalLayerComment)) ? WYLiTUOSp0e.SideVerticalLayerComment : "Thép hông đứng";
				}
			}
		}
		catch
		{
		}
		return text;
	}

	private void RB8icq5tDvm(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		double tX0RvWtu5pZ = j5fr5KRbcgb90W3Sw0uo_0.WorldTopZ;
		double PfeRv8koake = j5fr5KRbcgb90W3Sw0uo_0.WorldLeftX;
		double pdYRv5tiyPx = j5fr5KRbcgb90W3Sw0uo_0.WorldRightX;
		double zUgRvOLtfgE = (PfeRv8koake + pdYRv5tiyPx) / 2.0;
		Log($"FindColumnAbove: foundationCenter={zUgRvOLtfgE:F4}, WorldTopZ={tX0RvWtu5pZ:F4} (ViewTopZ={j5fr5KRbcgb90W3Sw0uo_0.TopZ:F4})");
		XYZ TNORv7qiqXX = viewSection_0.RightDirection;
		_ = viewSection_0.UpDirection;
		XYZ MESRvu3v1Cs = viewSection_0.ViewDirection;
		List<Element> list = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
			.Where((Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ2 == null)
				{
					return false;
				}
				bool flag = !(boundingBoxXYZ2.Min.Z > tX0RvWtu5pZ + 1.0) && boundingBoxXYZ2.Max.Z >= tX0RvWtu5pZ;
				bool flag2 = !(boundingBoxXYZ2.Max.X <= PfeRv8koake) && boundingBoxXYZ2.Min.X < pdYRv5tiyPx;
				bool flag3 = true;
				if (e.Location is LocationCurve locationCurve)
				{
					XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
					double num = Math.Abs(xYZ.DotProduct(XYZ.BasisZ));
					double num2 = Math.Abs(xYZ.DotProduct(MESRvu3v1Cs));
					flag3 = !(num <= 0.7) && num2 < 0.5;
				}
				else if (e.Location is LocationPoint)
				{
					flag3 = true;
				}
				Log($"  Column {e.Id}: BB=({boundingBoxXYZ2.Min.X:F2},{boundingBoxXYZ2.Min.Z:F2})-({boundingBoxXYZ2.Max.X:F2},{boundingBoxXYZ2.Max.Z:F2}), zOk={flag}, xOk={flag2}, dirOk={flag3}");
				return flag & flag2 & flag3;
			})
			.ToList();
		Log($"FindColumnAbove: Found {list.Count} columns (after direction filter)");
		List<Element> list2 = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
			.Where((Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ2 != null)
				{
					bool flag = !(boundingBoxXYZ2.Min.Z > tX0RvWtu5pZ + 1.0) && boundingBoxXYZ2.Max.Z >= tX0RvWtu5pZ;
					bool flag2 = !(boundingBoxXYZ2.Max.X <= PfeRv8koake) && boundingBoxXYZ2.Min.X < pdYRv5tiyPx;
					bool flag3 = false;
					if (e.Location is LocationCurve locationCurve)
					{
						XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
						double num = Math.Abs(xYZ.DotProduct(TNORv7qiqXX));
						double num2 = Math.Abs(xYZ.DotProduct(MESRvu3v1Cs));
						flag3 = !(num <= 0.7) && num2 < 0.5;
						Log($"    Beam dir check: dotRight={num:F3}, dotViewDir={num2:F3}, dirOk={flag3}");
					}
					Log($"  Beam {e.Id}: BB=({boundingBoxXYZ2.Min.X:F2},{boundingBoxXYZ2.Min.Z:F2})-({boundingBoxXYZ2.Max.X:F2},{boundingBoxXYZ2.Max.Z:F2}), zOk={flag}, xOk={flag2}, dirOk={flag3}");
					return flag & flag2 & flag3;
				}
				return false;
			})
			.ToList();
		Log($"FindColumnAbove: Found {list2.Count} beams (after direction filter)");
		if (!list.Any())
		{
			Log("FindColumnAbove: No column found above foundation.");
		}
		else
		{
			Element element = (j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove = list.OrderBy((Element c) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = c.get_BoundingBox((View)viewSection_0);
				return Math.Abs((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0 - zUgRvOLtfgE);
			}).First());
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)viewSection_0);
			j5fr5KRbcgb90W3Sw0uo_0.ColumnLeftX = boundingBoxXYZ.Min.X;
			j5fr5KRbcgb90W3Sw0uo_0.ColumnRightX = boundingBoxXYZ.Max.X;
			j5fr5KRbcgb90W3Sw0uo_0.ColumnTopZ = boundingBoxXYZ.Max.Z;
			j5fr5KRbcgb90W3Sw0uo_0.ColumnBottomZ = boundingBoxXYZ.Min.Z;
			Log($"FindColumnAbove: SELECTED COLUMN {element.Category.Name} Id={element.Id}, X=[{j5fr5KRbcgb90W3Sw0uo_0.ColumnLeftX:F4}, {j5fr5KRbcgb90W3Sw0uo_0.ColumnRightX:F4}], Z=[{j5fr5KRbcgb90W3Sw0uo_0.ColumnBottomZ:F4}, {j5fr5KRbcgb90W3Sw0uo_0.ColumnTopZ:F4}]");
		}
		if (list2.Any())
		{
			Element element3 = (j5fr5KRbcgb90W3Sw0uo_0.BeamAbove = list2.OrderBy((Element b) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = b.get_BoundingBox((View)viewSection_0);
				return Math.Abs((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0 - zUgRvOLtfgE);
			}).First());
			Log($"FindColumnAbove: SELECTED BEAM {element3.Category.Name} Id={element3.Id}");
		}
		else
		{
			Log("FindColumnAbove: No beam found above foundation.");
		}
	}

	private void llficgFdoQf(ViewSection viewSection_0, Element element_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0, out List<htbCLpRbAVeARcsd1l1d> list_0, out List<htbCLpRbAVeARcsd1l1d> list_1)
	{
		list_0 = new List<htbCLpRbAVeARcsd1l1d>();
		list_1 = new List<htbCLpRbAVeARcsd1l1d>();
		List<htbCLpRbAVeARcsd1l1d> o9ZRv4nneSJ = list_0;
		List<htbCLpRbAVeARcsd1l1d> z3NRvoCE95F = list_1;
		XYZ PWcRvKh7SA4 = viewSection_0.RightDirection;
		XYZ ulZRvEv8Xd5 = viewSection_0.UpDirection;
		XYZ lMwRvgiTq2o = viewSection_0.ViewDirection;
		Action<Solid, Transform> action = (Solid s, Transform xform) =>
		{
			foreach (Edge edge in s.Edges)
			{
				if (edge.Reference != null)
				{
					Curve curve = edge.AsCurve();
					if ((object)curve != null)
					{
						XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
						if (Math.Abs(((xform != null) ? xform.OfVector(xYZ) : xYZ).DotProduct(lMwRvgiTq2o)) > 0.9)
						{
							XYZ endPoint = curve.GetEndPoint(0);
							XYZ xYZ2 = ((xform != null) ? xform.OfPoint(endPoint) : endPoint);
							double vXiRvFofq4q = (xYZ2 - viewSection_0.Origin).DotProduct(PWcRvKh7SA4);
							double suxRvY2XSJu = (xYZ2 - viewSection_0.Origin).DotProduct(ulZRvEv8Xd5);
							if (!o9ZRv4nneSJ.Any((htbCLpRbAVeARcsd1l1d r) => Math.Abs(r.Value - vXiRvFofq4q) < 0.01))
							{
								o9ZRv4nneSJ.Add(new htbCLpRbAVeARcsd1l1d
								{
									Value = vXiRvFofq4q,
									Ref = edge.Reference
								});
							}
							if (!z3NRvoCE95F.Any((htbCLpRbAVeARcsd1l1d r) => Math.Abs(r.Value - suxRvY2XSJu) < 0.01))
							{
								z3NRvoCE95F.Add(new htbCLpRbAVeARcsd1l1d
								{
									Value = suxRvY2XSJu,
									Ref = edge.Reference
								});
							}
						}
					}
				}
			}
		};
		Options options = new Options
		{
			View = viewSection_0,
			ComputeReferences = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement != null)
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (item is Solid { Volume: not (<=0.0) } solid)
				{
					action(solid, null);
				}
				else
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					Transform transform = geometryInstance.Transform;
					if (!(symbolGeometry != null))
					{
						continue;
					}
					foreach (GeometryObject item2 in symbolGeometry)
					{
						if (item2 is Solid { Volume: >0.0 } solid2)
						{
							action(solid2, transform);
						}
					}
				}
			}
		}
		if (j5fr5KRbcgb90W3Sw0uo_0.LeanConcrete != null)
		{
			GeometryElement geometryElement2 = j5fr5KRbcgb90W3Sw0uo_0.LeanConcrete.get_Geometry(options);
			if (geometryElement2 != null)
			{
				foreach (GeometryObject item3 in geometryElement2)
				{
					if (item3 is Solid { Volume: not (<=0.0) } solid3)
					{
						action(solid3, null);
					}
					else
					{
						if (!(item3 is GeometryInstance geometryInstance2))
						{
							continue;
						}
						GeometryElement symbolGeometry2 = geometryInstance2.GetSymbolGeometry();
						Transform transform2 = geometryInstance2.Transform;
						if (!(symbolGeometry2 != null))
						{
							continue;
						}
						foreach (GeometryObject item4 in symbolGeometry2)
						{
							if (item4 is Solid { Volume: >0.0 } solid4)
							{
								action(solid4, transform2);
							}
						}
					}
				}
			}
		}
		list_0.Sort((htbCLpRbAVeARcsd1l1d a, htbCLpRbAVeARcsd1l1d b) => a.Value.CompareTo(b.Value));
		list_1.Sort((htbCLpRbAVeARcsd1l1d a, htbCLpRbAVeARcsd1l1d b) => a.Value.CompareTo(b.Value));
		Log($"ExtractDimEdgeReferences: Found {list_0.Count} X-Refs and {list_1.Count} Z-Refs");
		foreach (htbCLpRbAVeARcsd1l1d item5 in list_0)
		{
			Log($"  X-Ref: value={item5.Value:F4}");
		}
		foreach (htbCLpRbAVeARcsd1l1d item6 in list_1)
		{
			Log($"  Z-Ref: value={item6.Value:F4}");
		}
	}

	private void IGWicaUhx8b(ViewSection viewSection_0, Element element_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		DimensionType dimensionType = cqqicKZvrGU(WYLiTUOSp0e.SelectedDimTypeName);
		if (dimensionType == null)
		{
			return;
		}
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)viewSection_0);
		double num = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - viewSection_0.Origin).DotProduct(viewDirection);
		double num2 = WYLiTUOSp0e.DimOffsetHeight / 304.8;
		double num3 = j5fr5KRbcgb90W3Sw0uo_0.LeftX - num2;
		llficgFdoQf(viewSection_0, element_0, j5fr5KRbcgb90W3Sw0uo_0, out var _, out var list_2);
		if (list_2.Count >= 2)
		{
			double value = list_2.First().Value;
			double value2 = list_2.Last().Value;
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (htbCLpRbAVeARcsd1l1d item in list_2)
			{
				referenceArray.Append(item.Ref);
			}
			XYZ endpoint = viewSection_0.Origin + rightDirection * num3 + upDirection * (value2 + 0.5) + viewDirection * num;
			XYZ endpoint2 = viewSection_0.Origin + rightDirection * num3 + upDirection * (value - 0.5) + viewDirection * num;
			Log($"HeightDim: {list_2.Count} Z-refs, scalarX={num3:F3}, highestY={value2:F3}, lowestY={value:F3}");
			if (referenceArray.Size >= 2)
			{
				try
				{
					Line line = Line.CreateBound(endpoint, endpoint2);
					v0viTHTZ7bh.Create.NewDimension(viewSection_0, line, referenceArray, dimensionType);
					Log($"CreateHeightDimensions: Detail dim created ({referenceArray.Size} refs).");
				}
				catch (Exception ex)
				{
					Log("CreateHeightDimensions: Detail dim FAILED: " + ex.Message);
				}
			}
			Reference topRef = j5fr5KRbcgb90W3Sw0uo_0.TopRef;
			Reference reference = j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomRef ?? j5fr5KRbcgb90W3Sw0uo_0.BottomRef;
			if (topRef != null && reference != null)
			{
				ReferenceArray referenceArray2 = new ReferenceArray();
				referenceArray2.Append(reference);
				referenceArray2.Append(topRef);
				double num4 = XeZicEYrNab(dimensionType);
				double num5 = (double)viewSection_0.Scale * num4;
				double num6 = num3 - num5;
				try
				{
					XYZ endpoint3 = viewSection_0.Origin + rightDirection * num6 + upDirection * (value2 + 0.5) + viewDirection * num;
					XYZ endpoint4 = viewSection_0.Origin + rightDirection * num6 + upDirection * (value - 0.5) + viewDirection * num;
					Line line2 = Line.CreateBound(endpoint3, endpoint4);
					v0viTHTZ7bh.Create.NewDimension(viewSection_0, line2, referenceArray2, dimensionType);
					Log("CreateHeightDimensions: Total dim created.");
				}
				catch (Exception ex2)
				{
					Log("CreateHeightDimensions: Total dim FAILED: " + ex2.Message);
				}
			}
		}
		else
		{
			Log("CreateHeightDimensions: Not enough Z-Refs from edges, skipping.");
		}
	}

	private DimensionType cqqicKZvrGU(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		return new FilteredElementCollector(v0viTHTZ7bh).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.Name == string_0);
	}

	private double XeZicEYrNab(DimensionType dimensionType_0)
	{
		try
		{
			if (dimensionType_0 != null)
			{
				Parameter parameter = ((Element)dimensionType_0).get_Parameter(BuiltInParameter.DIM_STYLE_DIM_LINE_SNAP_DIST);
				if (parameter != null && parameter.HasValue)
				{
					double num = parameter.AsDouble();
					if (!(num <= 0.0))
					{
						return num;
					}
				}
			}
		}
		catch
		{
		}
		return 0.008202099737532808;
	}

	private void Ut7ic4HVENv(ViewSection viewSection_0, Element element_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		DimensionType dimensionType = cqqicKZvrGU(WYLiTUOSp0e.SelectedDimTypeName);
		if (dimensionType == null)
		{
			return;
		}
		XYZ dUoRvzPtyBL = viewSection_0.RightDirection;
		XYZ fwJRBVSEuHX = viewSection_0.UpDirection;
		XYZ rq2RBnJ7anN = viewSection_0.ViewDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)viewSection_0);
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		double H45RBssOIIT = (xYZ - viewSection_0.Origin).DotProduct(rq2RBnJ7anN);
		double num = ((j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomRef != null) ? j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomZ : j5fr5KRbcgb90W3Sw0uo_0.BottomZ);
		double num2 = WYLiTUOSp0e.DimOffsetBottom / 304.8;
		double num3 = num - num2;
		llficgFdoQf(viewSection_0, element_0, j5fr5KRbcgb90W3Sw0uo_0, out var list_, out var _);
		if (list_.Count >= 2)
		{
			double value = list_.First().Value;
			double value2 = list_.Last().Value;
			double num4 = 0.5;
			Log($"CreateBottomDimensions: {list_.Count} X-refs, dimViewY={num3:F4}");
			List<htbCLpRbAVeARcsd1l1d> list = new List<htbCLpRbAVeARcsd1l1d>(list_);
			foreach (Element intersectingGrid in j5fr5KRbcgb90W3Sw0uo_0.IntersectingGrids)
			{
				try
				{
					if (intersectingGrid is Grid grid)
					{
						XYZ endPoint = grid.Curve.GetEndPoint(0);
						double xMoRBUk3XjF = (endPoint - viewSection_0.Origin).DotProduct(dUoRvzPtyBL);
						if (!list.Any((htbCLpRbAVeARcsd1l1d r) => Math.Abs(r.Value - xMoRBUk3XjF) < 0.01))
						{
							list.Add(new htbCLpRbAVeARcsd1l1d
							{
								Value = xMoRBUk3XjF,
								Ref = new Reference(intersectingGrid)
							});
						}
					}
				}
				catch
				{
				}
			}
			if (j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove != null)
			{
				Options options = new Options
				{
					View = viewSection_0,
					ComputeReferences = true
				};
				GeometryElement geometryElement = j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove.get_Geometry(options);
				if (geometryElement != null)
				{
					foreach (GeometryObject item in geometryElement)
					{
						Solid solid = null;
						Transform transform = null;
						if (!(item is Solid { Volume: not (<=0.0) } solid2))
						{
							if (item is GeometryInstance geometryInstance)
							{
								GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
								transform = geometryInstance.Transform;
								if (symbolGeometry != null)
								{
									foreach (GeometryObject item2 in symbolGeometry)
									{
										if (item2 is Solid { Volume: not (<=0.0) } solid3)
										{
											solid = solid3;
											transform = geometryInstance.Transform;
											break;
										}
									}
								}
							}
						}
						else
						{
							solid = solid2;
						}
						if (solid == null)
						{
							continue;
						}
						foreach (Edge edge in solid.Edges)
						{
							if (edge.Reference == null)
							{
								continue;
							}
							Curve curve = edge.AsCurve();
							if ((object)curve == null)
							{
								continue;
							}
							XYZ xYZ2 = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
							if (Math.Abs(((transform == null) ? xYZ2 : transform.OfVector(xYZ2)).DotProduct(rq2RBnJ7anN)) > 0.9)
							{
								XYZ endPoint2 = curve.GetEndPoint(0);
								XYZ xYZ3 = ((transform == null) ? endPoint2 : transform.OfPoint(endPoint2));
								double MRyRBCRg1SY = (xYZ3 - viewSection_0.Origin).DotProduct(dUoRvzPtyBL);
								if (!list.Any((htbCLpRbAVeARcsd1l1d r) => Math.Abs(r.Value - MRyRBCRg1SY) < 0.01))
								{
									list.Add(new htbCLpRbAVeARcsd1l1d
									{
										Value = MRyRBCRg1SY,
										Ref = edge.Reference
									});
								}
							}
						}
					}
				}
			}
			QCDic1pRBwR(viewSection_0, j5fr5KRbcgb90W3Sw0uo_0, dUoRvzPtyBL, rq2RBnJ7anN, list);
			list.Sort((htbCLpRbAVeARcsd1l1d a, htbCLpRbAVeARcsd1l1d b) => a.Value.CompareTo(b.Value));
			Log($"CreateBottomDimensions: Total detail refs = {list.Count}");
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (htbCLpRbAVeARcsd1l1d item3 in list)
			{
				referenceArray.Append(item3.Ref);
			}
			if (referenceArray.Size >= 2)
			{
				Line line = Line.CreateBound(s2riTVNAehK(value - num4, num3), s2riTVNAehK(value2 + num4, num3));
				try
				{
					v0viTHTZ7bh.Create.NewDimension(viewSection_0, line, referenceArray, dimensionType);
					Log($"CreateBottomDimensions: Detail dim created ({referenceArray.Size} refs)");
				}
				catch (Exception ex)
				{
					Log("CreateBottomDimensions: Detail dim FAILED: " + ex.Message);
				}
			}
			ReferenceArray referenceArray2 = new ReferenceArray();
			if (j5fr5KRbcgb90W3Sw0uo_0.LeftRef == null || j5fr5KRbcgb90W3Sw0uo_0.RightRef == null)
			{
				referenceArray2.Append(list.First().Ref);
				referenceArray2.Append(list.Last().Ref);
			}
			else
			{
				referenceArray2.Append(j5fr5KRbcgb90W3Sw0uo_0.LeftRef);
				referenceArray2.Append(j5fr5KRbcgb90W3Sw0uo_0.RightRef);
			}
			double num5 = (double)viewSection_0.Scale * XeZicEYrNab(dimensionType);
			double double_ = num3 - num5;
			try
			{
				Line line2 = Line.CreateBound(s2riTVNAehK(value - num4, double_), s2riTVNAehK(value2 + num4, double_));
				v0viTHTZ7bh.Create.NewDimension(viewSection_0, line2, referenceArray2, dimensionType);
				Log("CreateBottomDimensions: Total dim created (Foundation width)");
				return;
			}
			catch (Exception ex2)
			{
				Log("CreateBottomDimensions: Total dim FAILED: " + ex2.Message);
				return;
			}
		}
		Log("CreateBottomDimensions: Not enough X-Refs from edges, skipping.");
		XYZ s2riTVNAehK(double num6, double num7)
		{
			return viewSection_0.Origin + dUoRvzPtyBL * num6 + fwJRBVSEuHX * num7 + rq2RBnJ7anN * H45RBssOIIT;
		}
	}

	private SpotDimensionType ayCicousdUn(string string_0)
	{
		IEnumerable<SpotDimensionType> source = new FilteredElementCollector(v0viTHTZ7bh).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>();
		if (!string.IsNullOrEmpty(string_0))
		{
			SpotDimensionType spotDimensionType = source.FirstOrDefault((SpotDimensionType x) => x.Name == string_0);
			if (spotDimensionType != null)
			{
				return spotDimensionType;
			}
		}
		return source.FirstOrDefault();
	}

	private void OTCickbp6V5(ViewSection viewSection_0, Element element_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		SpotDimensionType spotDimensionType = ayCicousdUn(WYLiTUOSp0e.SelectedSpotElevationTypeName);
		if (spotDimensionType == null)
		{
			Log("CreateSpotElevations: NO SpotDimensionType found!");
			return;
		}
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)viewSection_0);
		double num = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - viewSection_0.Origin).DotProduct(viewDirection);
		double num2 = WYLiTUOSp0e.ElevationOffsetX / 304.8;
		double num3 = WYLiTUOSp0e.DimOffsetHeight / 304.8;
		llficgFdoQf(viewSection_0, element_0, j5fr5KRbcgb90W3Sw0uo_0, out var _, out var list_2);
		if (list_2.Count == 0)
		{
			return;
		}
		List<htbCLpRbAVeARcsd1l1d> list = new List<htbCLpRbAVeARcsd1l1d>();
		foreach (htbCLpRbAVeARcsd1l1d IgjRBMMXkXe in list_2)
		{
			if (!list.Any((htbCLpRbAVeARcsd1l1d dz) => Math.Abs(dz.Value - IgjRBMMXkXe.Value) < 0.01))
			{
				list.Add(IgjRBMMXkXe);
			}
		}
		list.Sort((htbCLpRbAVeARcsd1l1d a, htbCLpRbAVeARcsd1l1d b) => b.Value.CompareTo(a.Value));
		if (list.Count > 2)
		{
			list = new List<htbCLpRbAVeARcsd1l1d>
			{
				list.First(),
				list.Last()
			};
		}
		double num4 = ((j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftRef != null) ? j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteLeftX : j5fr5KRbcgb90W3Sw0uo_0.LeftX);
		double num5 = num4 - num3 - num2;
		double num6 = double.MaxValue;
		double num7 = 0.49212598425196846;
		bool flag = false;
		Log($"CreateSpotElevations: Found {list.Count} distinct Z levels to annotate.");
		foreach (htbCLpRbAVeARcsd1l1d item in list)
		{
			double value = item.Value;
			flag = !(Math.Abs(num6 - value) >= 0.49212598425196846) && !flag;
			double num8 = (flag ? (num5 - num7) : num5);
			num6 = value;
			XYZ xYZ = viewSection_0.Origin + rightDirection * num4 + upDirection * value + viewDirection * num;
			XYZ bend = viewSection_0.Origin + rightDirection * (num8 + 0.5) + upDirection * value + viewDirection * num;
			XYZ end = viewSection_0.Origin + rightDirection * num8 + upDirection * value + viewDirection * num;
			try
			{
				SpotDimension spotDimension = v0viTHTZ7bh.Create.NewSpotElevation(viewSection_0, item.Ref, xYZ, bend, end, xYZ, hasLeader: true);
				if (spotDimension != null)
				{
					spotDimension.ChangeTypeId(spotDimensionType.Id);
					Log($"CreateSpotElevations: OK for Z={value:F4}");
				}
			}
			catch (Exception ex)
			{
				Log($"CreateSpotElevations: FAILED for Z={value:F4}: {ex.Message}");
			}
		}
	}

	private void LvnicAo1V1N(ViewSection viewSection_0, Element element_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0, bool bool_0 = true)
	{
		List<Rebar> list = new FilteredElementCollector(v0viTHTZ7bh, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().Cast<Rebar>()
			.ToList();
		if (!list.Any())
		{
			return;
		}
		List<MLE67YRbdWMDpover4OZ> list2 = new List<MLE67YRbdWMDpover4OZ>();
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		element_0.get_BoundingBox((View)viewSection_0);
		double num = 0.0;
		try
		{
			num = ((Element)viewSection_0).get_Parameter(BuiltInParameter.VIEWER_BOUND_OFFSET_FAR)?.AsDouble() ?? 0.0;
		}
		catch
		{
		}
		Log($"View Cut Plane D: {viewSection_0.Origin.DotProduct(viewSection_0.ViewDirection) * 304.8:F1}mm, Far Clip Offset: {num * 304.8:F1}mm");
		foreach (Rebar item in list)
		{
			string name = item.Name;
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			object obj2;
			if (parameter != null)
			{
				obj2 = parameter.AsString();
				if (obj2 != null)
				{
					goto IL_0159;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_0159;
			IL_0159:
			if (((string)obj2).IndexOf("HT_MongDon", StringComparison.OrdinalIgnoreCase) < 0)
			{
				string text = YOkicO43y03(item, element_0, j5fr5KRbcgb90W3Sw0uo_0);
				if (!bool_0 || !item.IsHidden(viewSection_0))
				{
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = "";
						if (string.IsNullOrEmpty(WYLiTUOSp0e.TopLayerComment) || text.IndexOf(WYLiTUOSp0e.TopLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !WYLiTUOSp0e.IsTagTopRebar)
						{
							if (string.IsNullOrEmpty(WYLiTUOSp0e.BottomLayerComment) || text.IndexOf(WYLiTUOSp0e.BottomLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !WYLiTUOSp0e.IsTagBottomRebar)
							{
								if (string.IsNullOrEmpty(WYLiTUOSp0e.SideHorizontalLayerComment) || text.IndexOf(WYLiTUOSp0e.SideHorizontalLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !WYLiTUOSp0e.IsTagSideRebar)
								{
									if (string.IsNullOrEmpty(WYLiTUOSp0e.SideVerticalLayerComment) || text.IndexOf(WYLiTUOSp0e.SideVerticalLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !WYLiTUOSp0e.IsTagVerticalRebar)
									{
										if (!string.IsNullOrEmpty(WYLiTUOSp0e.ConstructionLayerComment) && text.IndexOf(WYLiTUOSp0e.ConstructionLayerComment, StringComparison.OrdinalIgnoreCase) >= 0 && WYLiTUOSp0e.IsTagVerticalRebar)
										{
											text2 = "construction";
										}
									}
									else
									{
										text2 = "vertical";
									}
								}
								else
								{
									text2 = "side";
								}
							}
							else
							{
								text2 = "bottom";
							}
						}
						else
						{
							text2 = "top";
						}
						if (string.IsNullOrEmpty(text2))
						{
							Log($"Rebar {item.Id} '{name}': SKIPPED (comment='{text}' not matching any layer. Top='{WYLiTUOSp0e.TopLayerComment}' Bot='{WYLiTUOSp0e.BottomLayerComment}')");
							continue;
						}
						Log($"Rebar {item.Id} '{name}': comment='{text}' -> layerType='{text2}'");
						FamilySymbol familySymbol = null;
						switch (text2)
						{
						case "top":
						case "bottom":
							familySymbol = IwticdC7nZi(WYLiTUOSp0e.SelectedMainTagTypeName);
							break;
						case "side":
							familySymbol = IwticdC7nZi(WYLiTUOSp0e.SelectedSideTagTypeName);
							break;
						case "vertical":
						case "construction":
							familySymbol = IwticdC7nZi(WYLiTUOSp0e.SelectedVerticalTagTypeName);
							break;
						}
						if (familySymbol == null)
						{
							continue;
						}
						bool bool_1 = false;
						XYZ xYZ = vvbicFEnGLO(item, viewSection_0, text2, out bool_1);
						if (xYZ == null)
						{
							BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)viewSection_0);
							if (boundingBoxXYZ != null)
							{
								xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
							}
						}
						Reference reference = null;
						try
						{
							IList<Subelement> subelements = item.GetSubelements();
							if (subelements != null && subelements.Count > 0)
							{
								reference = subelements[0].GetReference();
							}
						}
						catch
						{
						}
						Log($"  Reference: isDot={bool_1}, barRef={reference != null}");
						if (xYZ != null && (text2 == "top" || text2 == "bottom"))
						{
							if (!bool_1)
							{
								double num2 = j5fr5KRbcgb90W3Sw0uo_0.RightX - 0.49212598425196846;
								double num3 = (xYZ - viewSection_0.Origin).DotProduct(upDirection);
								double num4 = (xYZ - viewSection_0.Origin).DotProduct(viewSection_0.ViewDirection);
								xYZ = viewSection_0.Origin + rightDirection * num2 + upDirection * num3 + viewSection_0.ViewDirection * num4;
								Log($"Parallel bar: overrode LeaderEnd X to {num2:F4} (150mm from RightX={j5fr5KRbcgb90W3Sw0uo_0.RightX:F4})");
							}
							else
							{
								XYZ xYZ2 = uILicYGtZu5(item, viewSection_0, 2, out var reference_);
								if (xYZ2 != null)
								{
									xYZ = xYZ2;
									if (reference_ != null)
									{
										reference = reference_;
									}
									Log($"Dot bar: found 2nd dot from right at X={(xYZ2 - viewSection_0.Origin).DotProduct(rightDirection):F4}");
								}
							}
						}
						if (xYZ != null)
						{
							list2.Add(new MLE67YRbdWMDpover4OZ
							{
								Rebar = item,
								LayerType = text2,
								IsDot = bool_1,
								TagReference = reference,
								LeaderEnd = xYZ,
								TagType = familySymbol,
								Z_Score = (xYZ - viewSection_0.Origin).DotProduct(upDirection)
							});
						}
					}
					else
					{
						Log($"Rebar {item.Id} '{name}': SKIPPED (empty comment)");
					}
				}
				else
				{
					Log($"Rebar {item.Id} '{name}': SKIPPED (IsHidden=true, comment='{text}')");
				}
			}
			else
			{
				Log($"Rebar {item.Id} '{name}': SKIPPED (HT_MongDon starter/stirrup)");
			}
		}
		list2 = list2.OrderByDescending((MLE67YRbdWMDpover4OZ r) => r.Z_Score).ToList();
		Log($"Total Tags to create: {list2.Count}");
		double num5 = WYLiTUOSp0e.TagOffsetX / 304.8;
		double num6 = WYLiTUOSp0e.TagVerticalOffsetX / 304.8;
		double num7 = WYLiTUOSp0e.TagTopParallelOffsetY / 304.8;
		double num8 = WYLiTUOSp0e.TagTopDotOffsetY / 304.8;
		double num9 = WYLiTUOSp0e.TagBotParallelOffsetY / 304.8;
		double num10 = WYLiTUOSp0e.TagBotDotOffsetY / 304.8;
		double num11 = WYLiTUOSp0e.TagSideOffsetY / 304.8;
		double num12 = WYLiTUOSp0e.TagVerticalOffsetY / 304.8;
		Log($"Tag Offsets (mm): TopPar={WYLiTUOSp0e.TagTopParallelOffsetY}, TopDot={WYLiTUOSp0e.TagTopDotOffsetY}, BotPar={WYLiTUOSp0e.TagBotParallelOffsetY}, BotDot={WYLiTUOSp0e.TagBotDotOffsetY}, Side={WYLiTUOSp0e.TagSideOffsetY}, Vert={WYLiTUOSp0e.TagVerticalOffsetY}, VertX={WYLiTUOSp0e.TagVerticalOffsetX}");
		double num13 = j5fr5KRbcgb90W3Sw0uo_0.RightX + num5;
		double num14 = j5fr5KRbcgb90W3Sw0uo_0.RightX + num6;
		List<double> list3 = new List<double>();
		double DKiRB91ZtKN = Math.Max(85.0, WYLiTUOSp0e.TagStepY) / 304.8;
		foreach (MLE67YRbdWMDpover4OZ item2 in list2)
		{
			double z_Score = item2.Z_Score;
			double num15 = 0.0;
			if (item2.LayerType == "top" && !item2.IsDot)
			{
				num15 = num7;
			}
			else if (!(item2.LayerType == "top") || !item2.IsDot)
			{
				if (item2.LayerType == "bottom" && !item2.IsDot)
				{
					num15 = 0.0 - num9;
				}
				else if (!(item2.LayerType == "bottom") || !item2.IsDot)
				{
					if (item2.LayerType == "side")
					{
						num15 = num11;
					}
					else if (item2.LayerType == "vertical" || item2.LayerType == "construction")
					{
						num15 = num12;
					}
				}
				else
				{
					num15 = 0.0 - num10;
				}
			}
			else
			{
				num15 = num8;
			}
			if (item2.LayerType == "bottom" && item2.IsDot)
			{
				num15 = 0.0 - Math.Max(Math.Abs(num10), Math.Abs(num9) + DKiRB91ZtKN);
			}
			double d3NRBm3owQh;
			for (d3NRBm3owQh = z_Score + num15; list3.Any((double py) => Math.Abs(py - d3NRBm3owQh) < DKiRB91ZtKN * 0.85); d3NRBm3owQh -= DKiRB91ZtKN)
			{
			}
			list3.Add(d3NRBm3owQh);
			double num16 = (item2.LeaderEnd - viewSection_0.Origin).DotProduct(viewDirection);
			double num17 = (item2.LeaderEnd - viewSection_0.Origin).DotProduct(rightDirection);
			double num18 = num13;
			if (item2.LayerType == "vertical" || item2.LayerType == "construction")
			{
				num18 = num14;
			}
			XYZ xYZ3 = viewSection_0.Origin + rightDirection * num18 + upDirection * d3NRBm3owQh + viewDirection * num16;
			Log($"Tag {item2.LayerType}: RebarViewY={z_Score:F4}, Offset={num15:F4}, TargetViewY={d3NRBm3owQh:F4}, TagHead={xYZ3}, LeaderEnd={item2.LeaderEnd}");
			try
			{
				IndependentTag independentTag = IndependentTag.Create(v0viTHTZ7bh, viewSection_0.Id, item2.TagReference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ3);
				if (independentTag == null)
				{
					continue;
				}
				Log($"Tag {item2.LayerType}: CREATED Id={independentTag.Id}");
				try
				{
					independentTag.ChangeTypeId(item2.TagType.Id);
				}
				catch
				{
				}
				independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				independentTag.TagHeadPosition = xYZ3;
				independentTag.SetLeaderEnd(item2.TagReference, item2.LeaderEnd);
				if (item2.LayerType == "top" || item2.LayerType == "bottom")
				{
					if (item2.IsDot)
					{
						XYZ elbowPosition = viewSection_0.Origin + rightDirection * num17 + upDirection * d3NRBm3owQh + viewDirection * num16;
						try
						{
							independentTag.SetLeaderElbow(item2.TagReference, elbowPosition);
						}
						catch
						{
						}
					}
					else
					{
						XYZ elbowPosition2 = viewSection_0.Origin + rightDirection * num17 + upDirection * d3NRBm3owQh + viewDirection * num16;
						try
						{
							independentTag.SetLeaderElbow(item2.TagReference, elbowPosition2);
						}
						catch
						{
						}
					}
				}
				else
				{
					num17 = (item2.LeaderEnd - viewSection_0.Origin).DotProduct(rightDirection);
					XYZ xYZ4 = viewSection_0.Origin + rightDirection * num17 + upDirection * d3NRBm3owQh + viewDirection * num16;
					independentTag.SetLeaderEnd(item2.TagReference, xYZ4);
					try
					{
						independentTag.SetLeaderElbow(item2.TagReference, xYZ4);
					}
					catch
					{
					}
				}
				try
				{
					XYZ tagHeadPosition = independentTag.TagHeadPosition;
					double value = (tagHeadPosition - viewSection_0.Origin).DotProduct(rightDirection);
					double value2 = (tagHeadPosition - viewSection_0.Origin).DotProduct(upDirection);
					Log($"Tag {item2.LayerType} (isDot={item2.IsDot}): FINAL head viewX={value:F4}, viewY={value2:F4}, worldPos={tagHeadPosition}");
				}
				catch
				{
				}
			}
			catch (Exception ex)
			{
				Log($"Failed to tag rebar {item2.Rebar.Id}: {ex.Message}");
			}
		}
	}

	private XYZ vvbicFEnGLO(Rebar rebar_0, ViewSection viewSection_0, string string_0, out bool bool_0)
	{
		bool_0 = false;
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			Log($"  GetLeaderEnd: Rebar {rebar_0.Id}, layerType={string_0}, curves={centerlineCurves.Count}");
			Curve curve = null;
			foreach (Curve item in centerlineCurves)
			{
				XYZ xYZ = (item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize();
				double num = Math.Abs(xYZ.DotProduct(upDirection));
				double value = Math.Abs(xYZ.DotProduct(rightDirection));
				double num2 = Math.Abs(xYZ.DotProduct(viewDirection));
				Log($"    Curve L={item.Length * 304.8:F0}mm: dotUp={num:F3}, dotRight={value:F3}, dotNormal={num2:F3}");
				switch (string_0)
				{
				case "top":
				case "bottom":
					if (num2 <= 0.9)
					{
						if (num < 0.1 && num2 < 0.1)
						{
							Log($"    -> PARALLEL match (L={item.Length * 304.8:F0}mm)");
							if (curve == null || item.Length > curve.Length)
							{
								curve = item;
							}
						}
						break;
					}
					bool_0 = true;
					Log("    -> DOT match");
					return (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
				case "side":
					if (num2 > 0.9)
					{
						bool_0 = true;
						return (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
					}
					break;
				case "vertical":
				case "construction":
					if (num > 0.9 && num2 < 0.1 && (curve == null || item.Length > curve.Length))
					{
						curve = item;
					}
					break;
				}
			}
			if (curve != null)
			{
				bool_0 = false;
				Log("    -> bestCurve found, PARALLEL");
				return (curve.GetEndPoint(0) + curve.GetEndPoint(1)) / 2.0;
			}
			Log("    -> NO match found, returning null");
		}
		catch (Exception ex)
		{
			Log("    -> EXCEPTION: " + ex.Message);
		}
		return null;
	}

	private XYZ uILicYGtZu5(Rebar rebar_0, ViewSection viewSection_0, int int_0, out Reference reference_0)
	{
		reference_0 = null;
		try
		{
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			IList<Subelement> subelements = rebar_0.GetSubelements();
			int num = ((subelements == null || subelements.Count <= 0) ? rebar_0.NumberOfBarPositions : subelements.Count);
			if (num >= int_0)
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				XYZ xYZ = null;
				double num2 = 0.0;
				double num3 = 0.0;
				foreach (Curve item in centerlineCurves)
				{
					if (!(Math.Abs((item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize().DotProduct(viewDirection)) <= 0.9))
					{
						xYZ = (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
						num2 = (xYZ - viewSection_0.Origin).DotProduct(upDirection);
						num3 = (xYZ - viewSection_0.Origin).DotProduct(viewDirection);
						break;
					}
				}
				if (xYZ != null)
				{
					double num4 = (xYZ - viewSection_0.Origin).DotProduct(rightDirection);
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
					if (shapeDrivenAccessor == null)
					{
						Log("GetNthDotFromRight: accessor is null (not shape-driven)");
						return null;
					}
					Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(0);
					Transform barPositionTransform2 = shapeDrivenAccessor.GetBarPositionTransform(num - 1);
					double num5 = (barPositionTransform.Origin - viewSection_0.Origin).DotProduct(rightDirection);
					double num6 = (barPositionTransform2.Origin - viewSection_0.Origin).DotProduct(rightDirection);
					double num7 = ((num > 1) ? (Math.Abs(num6 - num5) / (double)(num - 1)) : 0.0);
					double num8 = Math.Max(num5, num6);
					double num9 = num4 - num5;
					double num10 = num8 + num9 - (double)(int_0 - 1) * num7;
					XYZ result = viewSection_0.Origin + rightDirection * num10 + upDirection * num2 + viewDirection * num3;
					bool flag = num6 > num5;
					if (subelements != null && subelements.Count > 0)
					{
						int num11 = ((!flag) ? (int_0 - 1) : (num - int_0));
						if (num11 < 0)
						{
							num11 = 0;
						}
						if (num11 >= subelements.Count)
						{
							num11 = subelements.Count - 1;
						}
						reference_0 = subelements[num11].GetReference();
					}
					Log($"GetNthDotFromRight: barCount={num}, spacing={num7 * 304.8:F0}mm, bar0X={num4:F4}, targetX={num10:F4}, goesRight={flag}");
					return result;
				}
				return null;
			}
			return null;
		}
		catch (Exception ex)
		{
			Log("GetNthDotFromRight error: " + ex.Message);
		}
		return null;
	}

	private FamilySymbol IwticdC7nZi(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return new FilteredElementCollector(v0viTHTZ7bh).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol x) => x.Name == string_0);
		}
		return null;
	}

	private void CNeicpp3605(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		FamilySymbol familySymbol = null;
		string KrMRBZayduR = WYLiTUOSp0e.BreakLineFamilyName;
		string O4lRBPEikh4 = WYLiTUOSp0e.BreakLineFamilyTypeName;
		if (!string.IsNullOrEmpty(KrMRBZayduR))
		{
			IEnumerable<FamilySymbol> source = from FamilySymbol fs in new FilteredElementCollector(v0viTHTZ7bh).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
				where fs.FamilyName == KrMRBZayduR
				select fs;
			if (!string.IsNullOrEmpty(O4lRBPEikh4))
			{
				familySymbol = source.FirstOrDefault((FamilySymbol fs) => fs.Name == O4lRBPEikh4);
			}
			if (familySymbol == null)
			{
				familySymbol = source.FirstOrDefault();
			}
		}
		if (familySymbol == null)
		{
			Log("WARNING: Break line family not found, skipping.");
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		Log("CreateBreakLines: ColumnAbove=" + ((j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove == null) ? "null" : j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove.Id.ToString()) + ", BeamAbove=" + ((j5fr5KRbcgb90W3Sw0uo_0.BeamAbove != null) ? j5fr5KRbcgb90W3Sw0uo_0.BeamAbove.Id.ToString() : "null"));
		XYZ origin = viewSection_0.Origin;
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		double double_6;
		double double_7;
		if (j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				CpJict3S2XZ(boundingBoxXYZ, origin, rightDirection, upDirection, out var double_, out var double_2, out var double_3, out var double_4);
				Log($"  Column ViewSpace: U=[{double_:F4}, {double_2:F4}], V=[{double_3:F4}, {double_4:F4}]");
				if (Math.Abs(double_2 - double_) < 0.01)
				{
					Log("WARNING: Column width ≈ 0 in view, skipping column break line.");
				}
				else
				{
					double num = j5fr5KRbcgb90W3Sw0uo_0.TopZ;
					if (j5fr5KRbcgb90W3Sw0uo_0.AllIntersectingBeams != null)
					{
						foreach (Element allIntersectingBeam in j5fr5KRbcgb90W3Sw0uo_0.AllIntersectingBeams)
						{
							BoundingBoxXYZ boundingBoxXYZ2 = allIntersectingBeam.get_BoundingBox((View)null);
							if (boundingBoxXYZ2 != null)
							{
								CpJict3S2XZ(boundingBoxXYZ2, origin, rightDirection, upDirection, out var _, out double_6, out double_7, out var double_8);
								if (double_8 > num)
								{
									num = double_8;
								}
							}
						}
					}
					double num2 = Math.Max(j5fr5KRbcgb90W3Sw0uo_0.TopZ, num);
					double num3 = Math.Max(340.0, WYLiTUOSp0e.BreakLineColumnOffset + 150.0) / 304.8;
					double num4 = num2 + num3;
					if (!(double_4 <= num2 + 0.15) && num4 > double_4 - 0.05)
					{
						num4 = double_4 - 0.05;
					}
					j5fr5KRbcgb90W3Sw0uo_0.ColumnBreakLineV = num4;
					Efcic754UQQ(viewSection_0, j5fr5KRbcgb90W3Sw0uo_0, familySymbol, origin, rightDirection, upDirection, num4);
					XYZ endpoint = origin + double_2 * rightDirection + num4 * upDirection;
					XYZ endpoint2 = origin + double_ * rightDirection + num4 * upDirection;
					Line line = Line.CreateBound(endpoint, endpoint2);
					Log($"  Break Column (view): U=[{double_:F4},{double_2:F4}], V={num4:F4}");
					try
					{
						FamilyInstance familyInstance = v0viTHTZ7bh.Create.NewFamilyInstance(line, familySymbol, viewSection_0);
						Log($"  Break line COLUMN placed: Id={familyInstance.Id}");
					}
					catch (Exception ex)
					{
						Log("ERROR placing column break line: " + ex.Message);
					}
				}
			}
		}
		if (j5fr5KRbcgb90W3Sw0uo_0.BeamAbove != null)
		{
			BoundingBoxXYZ boundingBoxXYZ3 = j5fr5KRbcgb90W3Sw0uo_0.BeamAbove.get_BoundingBox((View)null);
			if (boundingBoxXYZ3 != null)
			{
				CpJict3S2XZ(boundingBoxXYZ3, origin, rightDirection, upDirection, out var double_9, out var double_10, out var double_11, out var double_12);
				CpJict3S2XZ(j5fr5KRbcgb90W3Sw0uo_0.BBox, origin, rightDirection, upDirection, out var double_13, out var double_14, out double_7, out double_6);
				Log($"  Beam ViewSpace: U=[{double_9:F4}, {double_10:F4}], V=[{double_11:F4}, {double_12:F4}]");
				Log($"  Foundation ViewSpace U: [{double_13:F4}, {double_14:F4}]");
				bool flag = double_9 < double_13 - 0.01;
				bool flag2 = double_10 > double_14 + 0.01;
				Log($"  Beam extends: Left={flag}, Right={flag2}");
				if ((flag | flag2) && Math.Abs(double_12 - double_11) >= 0.01)
				{
					double num5 = Math.Max(240.0, WYLiTUOSp0e.BreakLineBeamOffset + 180.0) / 304.8;
					if (flag)
					{
						double num6 = Math.Max(double_9 + 0.05, double_13 - num5);
						XYZ endpoint3 = origin + num6 * rightDirection + double_12 * upDirection;
						XYZ endpoint4 = origin + num6 * rightDirection + double_11 * upDirection;
						Line line2 = Line.CreateBound(endpoint3, endpoint4);
						Log($"  Break Beam Left (view): U={num6:F4}, V=[{double_12:F4}→{double_11:F4}] (top→bottom)");
						try
						{
							FamilyInstance familyInstance2 = v0viTHTZ7bh.Create.NewFamilyInstance(line2, familySymbol, viewSection_0);
							Log($"  Break line BEAM LEFT placed: Id={familyInstance2.Id}");
						}
						catch (Exception ex2)
						{
							Log("ERROR placing beam left break line: " + ex2.Message);
						}
					}
					if (flag2)
					{
						double num7 = Math.Min(double_10 - 0.05, double_14 + num5);
						XYZ endpoint5 = origin + num7 * rightDirection + double_11 * upDirection;
						XYZ endpoint6 = origin + num7 * rightDirection + double_12 * upDirection;
						Line line3 = Line.CreateBound(endpoint5, endpoint6);
						Log($"  Break Beam Right (view): U={num7:F4}, V=[{double_11:F4}→{double_12:F4}] (bottom→top)");
						try
						{
							FamilyInstance familyInstance3 = v0viTHTZ7bh.Create.NewFamilyInstance(line3, familySymbol, viewSection_0);
							Log($"  Break line BEAM RIGHT placed: Id={familyInstance3.Id}");
						}
						catch (Exception ex3)
						{
							Log("ERROR placing beam right break line: " + ex3.Message);
						}
					}
					if (!flag && !flag2)
					{
						Log("  Beam does not extend beyond foundation on either side, skipping beam break lines.");
					}
				}
				else if (flag || flag2)
				{
					Log("WARNING: Beam height ≈ 0 in view, skipping beam break lines.");
				}
				else
				{
					Log("  Beam does not extend beyond foundation, skipping beam break lines.");
				}
			}
		}
		if (j5fr5KRbcgb90W3Sw0uo_0.ColumnAbove == null && j5fr5KRbcgb90W3Sw0uo_0.BeamAbove == null)
		{
			Log("WARNING: No ColumnAbove or BeamAbove, no break lines created.");
		}
	}

	private void CpJict3S2XZ(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		XYZ min = boundingBoxXYZ_0.Min;
		XYZ max = boundingBoxXYZ_0.Max;
		double[] array = new double[8];
		double[] array2 = new double[8];
		int num = 0;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					XYZ xYZ = new XYZ((i != 0) ? max.X : min.X, (j != 0) ? max.Y : min.Y, (k == 0) ? min.Z : max.Z) - xyz_0;
					array[num] = xYZ.DotProduct(xyz_1);
					array2[num] = xYZ.DotProduct(xyz_2);
					num++;
				}
			}
		}
		double_0 = array.Min();
		double_1 = array.Max();
		double_2 = array2.Min();
		double_3 = array2.Max();
	}

	private void xMdiczkTvvo(ViewSection viewSection_0, j5fr5KRbcgb90W3Sw0uo j5fr5KRbcgb90W3Sw0uo_0)
	{
		if (viewSection_0.CropBoxActive)
		{
			BoundingBoxXYZ cropBox = viewSection_0.CropBox;
			Log($"CropBox before: X=[{cropBox.Min.X:F3},{cropBox.Max.X:F3}], Y=[{cropBox.Min.Y:F3},{cropBox.Max.Y:F3}]");
			DimensionType dimensionType = cqqicKZvrGU(WYLiTUOSp0e.SelectedDimTypeName);
			double num = ((dimensionType == null) ? 0.0 : ((double)viewSection_0.Scale * XeZicEYrNab(dimensionType)));
			double num2 = WYLiTUOSp0e.DimOffsetHeight / 304.8;
			double num3 = WYLiTUOSp0e.DimOffsetBottom / 304.8;
			double val = WYLiTUOSp0e.TagOffsetX / 304.8;
			double val2 = WYLiTUOSp0e.ElevationOffsetX / 304.8;
			double val3 = Math.Max(0.95, (WYLiTUOSp0e.BreakLineBeamOffset + 450.0) / 304.8);
			double val4 = j5fr5KRbcgb90W3Sw0uo_0.LeftX - Math.Max(num2 + num + 0.3, val3);
			double val5 = j5fr5KRbcgb90W3Sw0uo_0.RightX + Math.Max(Math.Max(val, val2) + 0.3, val3);
			double val6 = ((j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomRef != null) ? j5fr5KRbcgb90W3Sw0uo_0.LeanConcreteBottomZ : j5fr5KRbcgb90W3Sw0uo_0.BottomZ) - num3 - num - 0.3;
			double val7 = j5fr5KRbcgb90W3Sw0uo_0.TopZ + 0.3;
			double num4 = Math.Min(cropBox.Min.X, val4);
			double num5 = Math.Max(cropBox.Max.X, val5);
			double num6 = Math.Min(cropBox.Min.Y, val6);
			double num7 = ((j5fr5KRbcgb90W3Sw0uo_0.ColumnBreakLineV <= -9999.0) ? Math.Max(cropBox.Max.Y, Math.Max(val7, j5fr5KRbcgb90W3Sw0uo_0.TopZ + 2.2)) : Math.Max(cropBox.Max.Y, j5fr5KRbcgb90W3Sw0uo_0.ColumnBreakLineV + 0.65));
			if (!(num4 >= cropBox.Min.X - 0.001) || num5 > cropBox.Max.X + 0.001 || num6 < cropBox.Min.Y - 0.001 || Math.Abs(num7 - cropBox.Max.Y) > 0.001)
			{
				BoundingBoxXYZ boundingBoxXYZ = new BoundingBoxXYZ();
				boundingBoxXYZ.Min = new XYZ(num4, num6, cropBox.Min.Z);
				boundingBoxXYZ.Max = new XYZ(num5, num7, cropBox.Max.Z);
				viewSection_0.CropBox = boundingBoxXYZ;
				Log($"CropBox expanded: X=[{num4:F3},{num5:F3}], Y=[{num6:F3},{num7:F3}]");
			}
			else
			{
				Log("Crop box already sufficient, no expansion needed.");
			}
		}
	}

	internal static bool csU2FIQVSR5v5MjBnHuI()
	{
		return yrNP4bQVyQCkWABdwga8 == null;
	}
}
