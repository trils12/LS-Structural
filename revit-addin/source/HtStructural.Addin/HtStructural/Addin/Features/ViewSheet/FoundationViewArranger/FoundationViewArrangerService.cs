using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class FoundationViewArrangerService
{
	public class mDJ8LmPNwhy0xW0T452Q
	{
		[CompilerGenerated]
		private nrvPuuPNtUBECdsLB7q3 bd6PNQZI7V2;

		[CompilerGenerated]
		private double M91PN68MQpv;

		[CompilerGenerated]
		private List<Viewport> zJyPNr61uHE = new List<Viewport>();

		internal static object UoTMBQ0ef9UAXnc7JXFC;

		public nrvPuuPNtUBECdsLB7q3 Block
		{
			[CompilerGenerated]
			get
			{
				return bd6PNQZI7V2;
			}
			[CompilerGenerated]
			set
			{
				bd6PNQZI7V2 = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return M91PN68MQpv;
			}
			[CompilerGenerated]
			set
			{
				M91PN68MQpv = value;
			}
		}

		public List<Viewport> Viewports
		{
			[CompilerGenerated]
			get
			{
				return zJyPNr61uHE;
			}
			[CompilerGenerated]
			set
			{
				zJyPNr61uHE = value;
			}
		}

		internal static bool C5qFo20eIpGUgCiZyDZf()
		{
			return UoTMBQ0ef9UAXnc7JXFC == null;
		}
	}

	public class ARcgFnPNXvDdU3O35JWx
	{
		[CompilerGenerated]
		private double YYaPN0ErbiL;

		[CompilerGenerated]
		private double E4nPN2DgcN7;

		[CompilerGenerated]
		private double tmLPNfsdGse;

		[CompilerGenerated]
		private double FMFPNIIIwml;

		[CompilerGenerated]
		private double afmPNy33e83;

		[CompilerGenerated]
		private bool IfvPNSwsZot;

		[CompilerGenerated]
		private List<Viewport> a57PNW5YrR2 = new List<Viewport>();

		[CompilerGenerated]
		private List<mDJ8LmPNwhy0xW0T452Q> TpPPN85plGT = new List<mDJ8LmPNwhy0xW0T452Q>();

		private static object LDbYav0eSKoW9dxJnuBD;

		public double TopY
		{
			[CompilerGenerated]
			get
			{
				return YYaPN0ErbiL;
			}
			[CompilerGenerated]
			set
			{
				YYaPN0ErbiL = value;
			}
		}

		public double MaxBlockHeight
		{
			[CompilerGenerated]
			get
			{
				return E4nPN2DgcN7;
			}
			[CompilerGenerated]
			set
			{
				E4nPN2DgcN7 = value;
			}
		}

		public double MaxSectionHeight
		{
			[CompilerGenerated]
			get
			{
				return tmLPNfsdGse;
			}
			[CompilerGenerated]
			set
			{
				tmLPNfsdGse = value;
			}
		}

		public double MaxTopRebarHeight
		{
			[CompilerGenerated]
			get
			{
				return FMFPNIIIwml;
			}
			[CompilerGenerated]
			set
			{
				FMFPNIIIwml = value;
			}
		}

		public double MaxBottomRebarHeight
		{
			[CompilerGenerated]
			get
			{
				return afmPNy33e83;
			}
			[CompilerGenerated]
			set
			{
				afmPNy33e83 = value;
			}
		}

		public bool HasVerticalOrHybrid
		{
			[CompilerGenerated]
			get
			{
				return IfvPNSwsZot;
			}
			[CompilerGenerated]
			set
			{
				IfvPNSwsZot = value;
			}
		}

		public List<Viewport> Viewports
		{
			[CompilerGenerated]
			get
			{
				return a57PNW5YrR2;
			}
			[CompilerGenerated]
			set
			{
				a57PNW5YrR2 = value;
			}
		}

		public List<mDJ8LmPNwhy0xW0T452Q> PlacedBlocks
		{
			[CompilerGenerated]
			get
			{
				return TpPPN85plGT;
			}
			[CompilerGenerated]
			set
			{
				TpPPN85plGT = value;
			}
		}

		internal static bool WdHfGS0eWVoh9WjCF54p()
		{
			return LDbYav0eSKoW9dxJnuBD == null;
		}
	}

	public class nF6qxNPN5onoQQVIX2AE
	{
		[CompilerGenerated]
		private ViewSheet sRHPNugyFls;

		[CompilerGenerated]
		private double uMDPN1b3JNb;

		[CompilerGenerated]
		private double m08PN7gqoeC;

		[CompilerGenerated]
		private string r6qPNOvx6Hj;

		[CompilerGenerated]
		private string Jk6PNqFfdNy;

		[CompilerGenerated]
		private int nBSPNgAGMxw;

		[CompilerGenerated]
		private List<ARcgFnPNXvDdU3O35JWx> R2MPNaA1QQW = new List<ARcgFnPNXvDdU3O35JWx>();

		[CompilerGenerated]
		private ARcgFnPNXvDdU3O35JWx GZBPNKmuF8m;

		[CompilerGenerated]
		private List<Viewport> waDPNEa7MDG = new List<Viewport>();

		[CompilerGenerated]
		private List<Viewport> kD0PN45ZQgH = new List<Viewport>();

		internal static object yxxCPv0e57orMMttnLvG;

		public ViewSheet Sheet
		{
			[CompilerGenerated]
			get
			{
				return sRHPNugyFls;
			}
			[CompilerGenerated]
			set
			{
				sRHPNugyFls = value;
			}
		}

		public double CurrentX
		{
			[CompilerGenerated]
			get
			{
				return uMDPN1b3JNb;
			}
			[CompilerGenerated]
			set
			{
				uMDPN1b3JNb = value;
			}
		}

		public double CurrentY
		{
			[CompilerGenerated]
			get
			{
				return m08PN7gqoeC;
			}
			[CompilerGenerated]
			set
			{
				m08PN7gqoeC = value;
			}
		}

		public string BaseNumber
		{
			[CompilerGenerated]
			get
			{
				return r6qPNOvx6Hj;
			}
			[CompilerGenerated]
			set
			{
				r6qPNOvx6Hj = value;
			}
		}

		public string BaseName
		{
			[CompilerGenerated]
			get
			{
				return Jk6PNqFfdNy;
			}
			[CompilerGenerated]
			set
			{
				Jk6PNqFfdNy = value;
			}
		}

		public int SheetSuffix
		{
			[CompilerGenerated]
			get
			{
				return nBSPNgAGMxw;
			}
			[CompilerGenerated]
			set
			{
				nBSPNgAGMxw = value;
			}
		}

		public List<ARcgFnPNXvDdU3O35JWx> RowGroups
		{
			[CompilerGenerated]
			get
			{
				return R2MPNaA1QQW;
			}
			[CompilerGenerated]
			set
			{
				R2MPNaA1QQW = value;
			}
		}

		public ARcgFnPNXvDdU3O35JWx CurrentRowGroup
		{
			[CompilerGenerated]
			get
			{
				return GZBPNKmuF8m;
			}
			[CompilerGenerated]
			set
			{
				GZBPNKmuF8m = value;
			}
		}

		public List<Viewport> McdViewports
		{
			[CompilerGenerated]
			get
			{
				return waDPNEa7MDG;
			}
			[CompilerGenerated]
			set
			{
				waDPNEa7MDG = value;
			}
		}

		public List<Viewport> McnViewports
		{
			[CompilerGenerated]
			get
			{
				return kD0PN45ZQgH;
			}
			[CompilerGenerated]
			set
			{
				kD0PN45ZQgH = value;
			}
		}

		internal static bool PlVTM20euGr50HyNFQUe()
		{
			return yxxCPv0e57orMMttnLvG == null;
		}
	}

	public class yQmJQ6PNo0X4TOKSRhRg
	{
		[CompilerGenerated]
		private ElementId cXXPNkyRmx1;

		[CompilerGenerated]
		private string lKuPNAy1f8A;

		[CompilerGenerated]
		private double mlAPNFvM46x;

		[CompilerGenerated]
		private double mTEPNY0ZkGI;

		[CompilerGenerated]
		private double HLiPNdrtVOA;

		[CompilerGenerated]
		private double nYOPNpHCxb9;

		internal static object MdyolH0e7xsFxQqO9UVv;

		public ElementId ViewId
		{
			[CompilerGenerated]
			get
			{
				return cXXPNkyRmx1;
			}
			[CompilerGenerated]
			set
			{
				cXXPNkyRmx1 = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return lKuPNAy1f8A;
			}
			[CompilerGenerated]
			set
			{
				lKuPNAy1f8A = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return mlAPNFvM46x;
			}
			[CompilerGenerated]
			set
			{
				mlAPNFvM46x = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return mTEPNY0ZkGI;
			}
			[CompilerGenerated]
			set
			{
				mTEPNY0ZkGI = value;
			}
		}

		public double LocalX
		{
			[CompilerGenerated]
			get
			{
				return HLiPNdrtVOA;
			}
			[CompilerGenerated]
			set
			{
				HLiPNdrtVOA = value;
			}
		}

		public double LocalY
		{
			[CompilerGenerated]
			get
			{
				return nYOPNpHCxb9;
			}
			[CompilerGenerated]
			set
			{
				nYOPNpHCxb9 = value;
			}
		}

		internal static bool Xd5M6d0eOy2KYY7P4a8h()
		{
			return MdyolH0e7xsFxQqO9UVv == null;
		}
	}

	public class nrvPuuPNtUBECdsLB7q3
	{
		[CompilerGenerated]
		private double JXvPNza5riU;

		[CompilerGenerated]
		private double zPTPcVHSr16;

		[CompilerGenerated]
		private int rsOPcnm5YBY;

		[CompilerGenerated]
		private List<yQmJQ6PNo0X4TOKSRhRg> AboPcsavBGA = new List<yQmJQ6PNo0X4TOKSRhRg>();

		internal static object fMDWFa0egJcvdrTAvxos;

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return JXvPNza5riU;
			}
			[CompilerGenerated]
			set
			{
				JXvPNza5riU = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return zPTPcVHSr16;
			}
			[CompilerGenerated]
			set
			{
				zPTPcVHSr16 = value;
			}
		}

		public int LayoutModeUsed
		{
			[CompilerGenerated]
			get
			{
				return rsOPcnm5YBY;
			}
			[CompilerGenerated]
			set
			{
				rsOPcnm5YBY = value;
			}
		}

		public List<yQmJQ6PNo0X4TOKSRhRg> Viewports
		{
			[CompilerGenerated]
			get
			{
				return AboPcsavBGA;
			}
			[CompilerGenerated]
			set
			{
				AboPcsavBGA = value;
			}
		}

		internal static bool j9PKl40ea6U9wBnnvhxo()
		{
			return fMDWFa0egJcvdrTAvxos == null;
		}
	}

	public class Vl78wbPcHcw0l9H6RQa7
	{
		[CompilerGenerated]
		private string BaMPcUVmSmZ;

		[CompilerGenerated]
		private List<View> tPDPcLLDmAs = new List<View>();

		[CompilerGenerated]
		private List<View> D9PPcCa4otZ = new List<View>();

		[CompilerGenerated]
		private List<View> fetPciHA6fl = new List<View>();

		[CompilerGenerated]
		private List<View> zUwPceurERV = new List<View>();

		internal static object z7cQwb0eEZvA0lpge7BJ;

		public string CoreName
		{
			[CompilerGenerated]
			get
			{
				return BaMPcUVmSmZ;
			}
			[CompilerGenerated]
			set
			{
				BaMPcUVmSmZ = value;
			}
		}

		public List<View> SectionViews
		{
			[CompilerGenerated]
			get
			{
				return tPDPcLLDmAs;
			}
			[CompilerGenerated]
			set
			{
				tPDPcLLDmAs = value;
			}
		}

		public List<View> TopRebarViews
		{
			[CompilerGenerated]
			get
			{
				return D9PPcCa4otZ;
			}
			[CompilerGenerated]
			set
			{
				D9PPcCa4otZ = value;
			}
		}

		public List<View> BottomRebarViews
		{
			[CompilerGenerated]
			get
			{
				return fetPciHA6fl;
			}
			[CompilerGenerated]
			set
			{
				fetPciHA6fl = value;
			}
		}

		public List<View> OtherViews
		{
			[CompilerGenerated]
			get
			{
				return zUwPceurERV;
			}
			[CompilerGenerated]
			set
			{
				zUwPceurERV = value;
			}
		}

		internal static bool Wy5au40e49Nn1oGcE128()
		{
			return z7cQwb0eEZvA0lpge7BJ == null;
		}
	}

	private readonly Document if9UAPlCxmr;

	private double NwKUAROSSkI;

	private double VQoUAJLOP07;

	private HashSet<ElementId> ec0UADpjT9o = new HashSet<ElementId>();

	private static object gHjbEdwQE5YEcSm82Ia8;

	public FoundationViewArrangerService(Document document_1)
	{
		if9UAPlCxmr = document_1;
	}

	public void LgBUkpM4Gub(ArrangeFoundationViewsViewModel arrangeFoundationViewsViewModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		NwKUAROSSkI = arrangeFoundationViewsViewModel_0.ViewWidthOffset / 304.8;
		VQoUAJLOP07 = arrangeFoundationViewsViewModel_0.ViewHeightOffset / 304.8;
		List<FoundationViewItem> list = arrangeFoundationViewsViewModel_0.E1dUYmZbBHB().ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = Math.Abs(xyz_0.Y - xyz_1.Y);
		double num2 = Math.Abs(xyz_0.X - xyz_1.X);
		if (!(num > 0.1) || num2 <= 0.1)
		{
			throw new Exception("Vung bo tri qua nho. Vui long chon lai.");
		}
		XYZ xYZ = new XYZ(Math.Min(xyz_0.X, xyz_1.X), Math.Max(xyz_0.Y, xyz_1.Y), 0.0);
		List<FoundationSheetItem> list2 = arrangeFoundationViewsViewModel_0.jrAUYjcDayI().ToList();
		if (list2.Count == 0)
		{
			return;
		}
		int num3 = 0;
		ViewSheet viewSheet = if9UAPlCxmr.GetElement(list2[0].Id) as ViewSheet;
		num3 = 1;
		if (viewSheet == null)
		{
			return;
		}
		string sheetNumber = viewSheet.SheetNumber;
		string name = viewSheet.Name;
		ElementId elementId = yvWUAMdGTgJ(viewSheet);
		List<nF6qxNPN5onoQQVIX2AE> list3 = new List<nF6qxNPN5onoQQVIX2AE>();
		nF6qxNPN5onoQQVIX2AE nF6qxNPN5onoQQVIX2AE2 = new nF6qxNPN5onoQQVIX2AE
		{
			Sheet = viewSheet,
			CurrentX = xYZ.X,
			CurrentY = xYZ.Y,
			BaseNumber = sheetNumber,
			BaseName = name,
			SheetSuffix = 1
		};
		nF6qxNPN5onoQQVIX2AE2.CurrentRowGroup = new ARcgFnPNXvDdU3O35JWx
		{
			TopY = xYZ.Y
		};
		nF6qxNPN5onoQQVIX2AE2.RowGroups.Add(nF6qxNPN5onoQQVIX2AE2.CurrentRowGroup);
		list3.Add(nF6qxNPN5onoQQVIX2AE2);
		List<Vl78wbPcHcw0l9H6RQa7> list4 = new List<Vl78wbPcHcw0l9H6RQa7>();
		foreach (FoundationViewGroupData item8 in arrangeFoundationViewsViewModel_0.vo4UYZI79I3())
		{
			Vl78wbPcHcw0l9H6RQa7 vl78wbPcHcw0l9H6RQa = new Vl78wbPcHcw0l9H6RQa7
			{
				CoreName = item8.CoreName
			};
			foreach (ElementId sectionViewId in item8.SectionViewIds)
			{
				if (if9UAPlCxmr.GetElement(sectionViewId) is View item)
				{
					vl78wbPcHcw0l9H6RQa.SectionViews.Add(item);
				}
			}
			foreach (ElementId topRebarViewId in item8.TopRebarViewIds)
			{
				if (if9UAPlCxmr.GetElement(topRebarViewId) is View item2)
				{
					vl78wbPcHcw0l9H6RQa.TopRebarViews.Add(item2);
				}
			}
			foreach (ElementId bottomRebarViewId in item8.BottomRebarViewIds)
			{
				if (if9UAPlCxmr.GetElement(bottomRebarViewId) is View item3)
				{
					vl78wbPcHcw0l9H6RQa.BottomRebarViews.Add(item3);
				}
			}
			foreach (ElementId otherViewId in item8.OtherViewIds)
			{
				if (if9UAPlCxmr.GetElement(otherViewId) is View item4)
				{
					vl78wbPcHcw0l9H6RQa.OtherViews.Add(item4);
				}
			}
			if (vl78wbPcHcw0l9H6RQa.SectionViews.Count + vl78wbPcHcw0l9H6RQa.TopRebarViews.Count + vl78wbPcHcw0l9H6RQa.BottomRebarViews.Count + vl78wbPcHcw0l9H6RQa.OtherViews.Count > 0)
			{
				list4.Add(vl78wbPcHcw0l9H6RQa);
			}
		}
		HashSet<ElementId> hashSet = new HashSet<ElementId>(from v in list4.SelectMany((Vl78wbPcHcw0l9H6RQa7 g) => g.SectionViews)
			select v.Id);
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>(from v in list4.SelectMany((Vl78wbPcHcw0l9H6RQa7 g) => g.TopRebarViews.Concat(g.BottomRebarViews))
			select v.Id);
		ec0UADpjT9o = hashSet;
		double num4 = arrangeFoundationViewsViewModel_0.FoundationVerticalSpacing / 304.8;
		double num5 = arrangeFoundationViewsViewModel_0.FoundationHorizontalSpacing / 304.8;
		Dictionary<ARcgFnPNXvDdU3O35JWx, List<(nrvPuuPNtUBECdsLB7q3, double)>> dictionary = new Dictionary<ARcgFnPNXvDdU3O35JWx, List<(nrvPuuPNtUBECdsLB7q3, double)>>();
		foreach (Vl78wbPcHcw0l9H6RQa7 item9 in list4)
		{
			nrvPuuPNtUBECdsLB7q3 nrvPuuPNtUBECdsLB7q4 = null;
			if (arrangeFoundationViewsViewModel_0.LayoutMode != 0)
			{
				nrvPuuPNtUBECdsLB7q4 = XjoUkzxXygt(item9, arrangeFoundationViewsViewModel_0.LayoutMode, num4, num5);
			}
			else
			{
				nrvPuuPNtUBECdsLB7q3 nrvPuuPNtUBECdsLB7q5 = XjoUkzxXygt(item9, 1, num4, num5);
				double currentX = list3.Last().CurrentX;
				if (!(currentX > xYZ.X) || !(currentX + nrvPuuPNtUBECdsLB7q5.Width > xYZ.X + num2))
				{
					nrvPuuPNtUBECdsLB7q4 = nrvPuuPNtUBECdsLB7q5;
				}
				else
				{
					nrvPuuPNtUBECdsLB7q3 nrvPuuPNtUBECdsLB7q6 = XjoUkzxXygt(item9, 3, num4, num5);
					if (!(currentX + nrvPuuPNtUBECdsLB7q6.Width <= xYZ.X + num2))
					{
						nrvPuuPNtUBECdsLB7q3 nrvPuuPNtUBECdsLB7q7 = XjoUkzxXygt(item9, 2, num4, num5);
						if (currentX + nrvPuuPNtUBECdsLB7q7.Width <= xYZ.X + num2)
						{
							nrvPuuPNtUBECdsLB7q4 = nrvPuuPNtUBECdsLB7q7;
						}
					}
					else
					{
						nrvPuuPNtUBECdsLB7q4 = nrvPuuPNtUBECdsLB7q6;
					}
				}
				if (nrvPuuPNtUBECdsLB7q4 == null)
				{
					nrvPuuPNtUBECdsLB7q4 = nrvPuuPNtUBECdsLB7q5;
				}
			}
			nF6qxNPN5onoQQVIX2AE nF6qxNPN5onoQQVIX2AE3 = null;
			foreach (nF6qxNPN5onoQQVIX2AE item10 in list3)
			{
				double currentX2 = item10.CurrentX;
				double num6 = item10.CurrentY;
				bool flag = false;
				if (!(currentX2 <= xYZ.X))
				{
					if (!(currentX2 + nrvPuuPNtUBECdsLB7q4.Width <= xYZ.X + num2))
					{
						currentX2 = xYZ.X;
						double maxBlockHeight = item10.CurrentRowGroup.MaxBlockHeight;
						num6 = num6 - maxBlockHeight - num4;
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					nF6qxNPN5onoQQVIX2AE3 = item10;
					break;
				}
				bool flag2 = item10.CurrentX == xYZ.X && item10.CurrentY == xYZ.Y;
				if ((num6 - nrvPuuPNtUBECdsLB7q4.Height >= xYZ.Y - num) | flag2)
				{
					nF6qxNPN5onoQQVIX2AE3 = item10;
					break;
				}
			}
			if (nF6qxNPN5onoQQVIX2AE3 == null)
			{
				nF6qxNPN5onoQQVIX2AE nF6qxNPN5onoQQVIX2AE4 = list3.Last();
				ViewSheet viewSheet2 = null;
				if (arrangeFoundationViewsViewModel_0.IsOptionA)
				{
					using Transaction transaction = new Transaction(if9UAPlCxmr, "Create Sheet");
					transaction.Start();
					viewSheet2 = ViewSheet.Create(if9UAPlCxmr, elementId);
					viewSheet2.Name = nF6qxNPN5onoQQVIX2AE4.BaseName;
					try
					{
						viewSheet2.SheetNumber = nF6qxNPN5onoQQVIX2AE4.BaseNumber + "." + nF6qxNPN5onoQQVIX2AE4.SheetSuffix;
					}
					catch
					{
					}
					BV7UA9hH4XD(nF6qxNPN5onoQQVIX2AE4.Sheet, viewSheet2);
					transaction.Commit();
				}
				else if (num3 >= list2.Count)
				{
					using Transaction transaction2 = new Transaction(if9UAPlCxmr, "Create Sheet (Fallback)");
					transaction2.Start();
					ElementId elementId2 = yvWUAMdGTgJ(nF6qxNPN5onoQQVIX2AE4.Sheet);
					if (elementId2 == null || elementId2 == ElementId.InvalidElementId)
					{
						elementId2 = elementId;
					}
					viewSheet2 = ViewSheet.Create(if9UAPlCxmr, elementId2);
					viewSheet2.Name = nF6qxNPN5onoQQVIX2AE4.BaseName;
					try
					{
						viewSheet2.SheetNumber = nF6qxNPN5onoQQVIX2AE4.BaseNumber + "." + nF6qxNPN5onoQQVIX2AE4.SheetSuffix;
					}
					catch
					{
					}
					BV7UA9hH4XD(nF6qxNPN5onoQQVIX2AE4.Sheet, viewSheet2);
					transaction2.Commit();
				}
				else
				{
					viewSheet2 = if9UAPlCxmr.GetElement(list2[num3].Id) as ViewSheet;
					num3++;
				}
				string baseNumber = viewSheet2.SheetNumber;
				string baseName = viewSheet2.Name;
				int sheetSuffix = 1;
				if (arrangeFoundationViewsViewModel_0.IsOptionA || num3 > list2.Count)
				{
					baseNumber = nF6qxNPN5onoQQVIX2AE4.BaseNumber;
					baseName = nF6qxNPN5onoQQVIX2AE4.BaseName;
					sheetSuffix = ++nF6qxNPN5onoQQVIX2AE4.SheetSuffix;
				}
				nF6qxNPN5onoQQVIX2AE3 = new nF6qxNPN5onoQQVIX2AE
				{
					Sheet = viewSheet2,
					CurrentX = xYZ.X,
					CurrentY = xYZ.Y,
					BaseNumber = baseNumber,
					BaseName = baseName,
					SheetSuffix = sheetSuffix
				};
				nF6qxNPN5onoQQVIX2AE3.CurrentRowGroup = new ARcgFnPNXvDdU3O35JWx
				{
					TopY = xYZ.Y
				};
				nF6qxNPN5onoQQVIX2AE3.RowGroups.Add(nF6qxNPN5onoQQVIX2AE3.CurrentRowGroup);
				list3.Add(nF6qxNPN5onoQQVIX2AE3);
			}
			if (!(nF6qxNPN5onoQQVIX2AE3.CurrentX <= xYZ.X) && nF6qxNPN5onoQQVIX2AE3.CurrentX + nrvPuuPNtUBECdsLB7q4.Width > xYZ.X + num2)
			{
				double maxBlockHeight2 = nF6qxNPN5onoQQVIX2AE3.CurrentRowGroup.MaxBlockHeight;
				nF6qxNPN5onoQQVIX2AE3.CurrentY = nF6qxNPN5onoQQVIX2AE3.CurrentY - maxBlockHeight2 - num4;
				nF6qxNPN5onoQQVIX2AE3.CurrentX = xYZ.X;
				nF6qxNPN5onoQQVIX2AE3.CurrentRowGroup = new ARcgFnPNXvDdU3O35JWx
				{
					TopY = nF6qxNPN5onoQQVIX2AE3.CurrentY
				};
				nF6qxNPN5onoQQVIX2AE3.RowGroups.Add(nF6qxNPN5onoQQVIX2AE3.CurrentRowGroup);
			}
			ARcgFnPNXvDdU3O35JWx currentRowGroup = nF6qxNPN5onoQQVIX2AE3.CurrentRowGroup;
			if (!(nrvPuuPNtUBECdsLB7q4.Height <= currentRowGroup.MaxBlockHeight))
			{
				currentRowGroup.MaxBlockHeight = nrvPuuPNtUBECdsLB7q4.Height;
			}
			if (nrvPuuPNtUBECdsLB7q4.LayoutModeUsed != 1)
			{
				currentRowGroup.HasVerticalOrHybrid = true;
			}
			double num7 = item9.SectionViews.Select((View view_0) => lA2UAeh6ndY(view_0)).DefaultIfEmpty(0.0).Sum() + (double)Math.Max(0, item9.SectionViews.Count - 1) * num4;
			double num8 = item9.TopRebarViews.Select((View view_0) => lA2UAeh6ndY(view_0)).DefaultIfEmpty(0.0).Sum() + (double)Math.Max(0, item9.TopRebarViews.Count - 1) * num4;
			double num9 = item9.BottomRebarViews.Select((View view_0) => lA2UAeh6ndY(view_0)).DefaultIfEmpty(0.0).Sum() + (double)Math.Max(0, item9.BottomRebarViews.Count - 1) * num4;
			if (!(num7 <= currentRowGroup.MaxSectionHeight))
			{
				currentRowGroup.MaxSectionHeight = num7;
			}
			if (!(num8 <= currentRowGroup.MaxTopRebarHeight))
			{
				currentRowGroup.MaxTopRebarHeight = num8;
			}
			if (!(num9 <= currentRowGroup.MaxBottomRebarHeight))
			{
				currentRowGroup.MaxBottomRebarHeight = num9;
			}
			if (!dictionary.ContainsKey(currentRowGroup))
			{
				dictionary[currentRowGroup] = new List<(nrvPuuPNtUBECdsLB7q3, double)>();
			}
			dictionary[currentRowGroup].Add((nrvPuuPNtUBECdsLB7q4, nF6qxNPN5onoQQVIX2AE3.CurrentX));
			nF6qxNPN5onoQQVIX2AE3.CurrentX = nF6qxNPN5onoQQVIX2AE3.CurrentX + nrvPuuPNtUBECdsLB7q4.Width + num5;
		}
		HashSet<ElementId> hashSet3 = new HashSet<ElementId>();
		Dictionary<ElementId, double> dictionary2 = new Dictionary<ElementId, double>();
		Dictionary<ElementId, double> dictionary3 = new Dictionary<ElementId, double>();
		using (TransactionGroup transactionGroup = new TransactionGroup(if9UAPlCxmr, "Arrange Foundation Views"))
		{
			transactionGroup.Start();
			double num10 = arrangeFoundationViewsViewModel_0.LabelOffsetX / 304.8;
			double y = (0.0 - arrangeFoundationViewsViewModel_0.LabelOffsetY) / 304.8;
			foreach (nF6qxNPN5onoQQVIX2AE item11 in list3)
			{
				foreach (ARcgFnPNXvDdU3O35JWx rowGroup in item11.RowGroups)
				{
					if (!dictionary.TryGetValue(rowGroup, out var value))
					{
						continue;
					}
					double maxBlockHeight3 = rowGroup.MaxBlockHeight;
					using Transaction transaction3 = new Transaction(if9UAPlCxmr, "Place Viewports");
					transaction3.Start();
					foreach (var item12 in value)
					{
						mDJ8LmPNwhy0xW0T452Q mDJ8LmPNwhy0xW0T452Q2 = new mDJ8LmPNwhy0xW0T452Q
						{
							Block = item12.Item1,
							X = item12.Item2
						};
						rowGroup.PlacedBlocks.Add(mDJ8LmPNwhy0xW0T452Q2);
						double num11 = 0.0 - (maxBlockHeight3 - item12.Item1.Height);
						foreach (yQmJQ6PNo0X4TOKSRhRg viewport5 in item12.Item1.Viewports)
						{
							if (!(if9UAPlCxmr.GetElement(viewport5.ViewId) is View view))
							{
								continue;
							}
							n08UAU3WVML(view);
							double num12 = item12.Item2 + viewport5.LocalX;
							double y2 = rowGroup.TopY + viewport5.LocalY + num11;
							Viewport viewport = yWPUAlAL63e(if9UAPlCxmr, item11.Sheet, view.Id, new XYZ(num12, y2, 0.0));
							if (viewport == null)
							{
								continue;
							}
							hashSet3.Add(view.Id);
							rowGroup.Viewports.Add(viewport);
							mDJ8LmPNwhy0xW0T452Q2.Viewports.Add(viewport);
							try
							{
								view.CropBoxVisible = false;
							}
							catch
							{
							}
							double width = viewport5.Width;
							double x = 0.0;
							if (arrangeFoundationViewsViewModel_0.LabelAlign != 0)
							{
								if (arrangeFoundationViewsViewModel_0.LabelAlign != 1)
								{
									if (arrangeFoundationViewsViewModel_0.LabelAlign == 2)
									{
										double num13 = Math.Max(20.0, (double)view.Name.Length * 1.8) / 304.8;
										x = width - num13 + num10;
									}
								}
								else
								{
									double num14 = Math.Max(20.0, (double)view.Name.Length * 1.8) / 304.8;
									x = width / 2.0 - num14 / 2.0 + num10;
								}
							}
							else
							{
								x = 0.0 - num10;
							}
							try
							{
								viewport.LabelOffset = new XYZ(x, y, 0.0);
							}
							catch
							{
							}
							if (!hashSet.Contains(view.Id))
							{
								item11.McdViewports.Add(viewport);
								if (arrangeFoundationViewsViewModel_0.SelectedMcdViewportType != null && arrangeFoundationViewsViewModel_0.SelectedMcdViewportType.ElementType != null)
								{
									try
									{
										viewport.ChangeTypeId(arrangeFoundationViewsViewModel_0.SelectedMcdViewportType.ElementType.Id);
									}
									catch
									{
									}
								}
							}
							else
							{
								item11.McnViewports.Add(viewport);
								if (arrangeFoundationViewsViewModel_0.SelectedMcnViewportType != null && arrangeFoundationViewsViewModel_0.SelectedMcnViewportType.ElementType != null)
								{
									try
									{
										viewport.ChangeTypeId(arrangeFoundationViewsViewModel_0.SelectedMcnViewportType.ElementType.Id);
									}
									catch
									{
									}
								}
							}
							dictionary2[view.Id] = num12;
							dictionary3[view.Id] = rowGroup.TopY + viewport5.LocalY + num11 - viewport5.Height;
						}
					}
					transaction3.Commit();
				}
			}
			if (hashSet3.Count > 0)
			{
				using (Transaction transaction4 = new Transaction(if9UAPlCxmr, "Align Viewports"))
				{
					transaction4.Start();
					foreach (nF6qxNPN5onoQQVIX2AE item13 in list3)
					{
						foreach (ARcgFnPNXvDdU3O35JWx rowGroup2 in item13.RowGroups)
						{
							if (rowGroup2.Viewports.Count == 0)
							{
								continue;
							}
							double num15 = xYZ.X;
							double maxBlockHeight4 = rowGroup2.MaxBlockHeight;
							foreach (mDJ8LmPNwhy0xW0T452Q placedBlock in rowGroup2.PlacedBlocks)
							{
								if (placedBlock.Viewports.Count == 0)
								{
									continue;
								}
								Dictionary<ElementId, Viewport> dictionary4 = placedBlock.Viewports.ToDictionary((Viewport v) => v.ViewId, (Viewport v) => v);
								List<(Viewport, yQmJQ6PNo0X4TOKSRhRg)> list5 = new List<(Viewport, yQmJQ6PNo0X4TOKSRhRg)>();
								foreach (yQmJQ6PNo0X4TOKSRhRg viewport6 in placedBlock.Block.Viewports)
								{
									if (dictionary4.TryGetValue(viewport6.ViewId, out var value2))
									{
										list5.Add((value2, viewport6));
									}
								}
								double num16 = 0.0;
								if (placedBlock.Block.LayoutModeUsed != 1)
								{
									if (placedBlock.Block.LayoutModeUsed != 2)
									{
										List<Viewport> list6 = new List<Viewport>();
										List<Viewport> list7 = new List<Viewport>();
										List<Viewport> list8 = new List<Viewport>();
										foreach (var item14 in list5)
										{
											Viewport item5 = item14.Item1;
											if (!(if9UAPlCxmr.GetElement(item5.ViewId) is View view2))
											{
												continue;
											}
											if (!hashSet.Contains(view2.Id))
											{
												if (hashSet2.Contains(view2.Id))
												{
													list6.Add(item5);
												}
												else
												{
													list8.Add(item5);
												}
											}
											else
											{
												list7.Add(item5);
											}
										}
										double num17 = 0.0;
										foreach (Viewport item15 in list6)
										{
											try
											{
												Outline boxOutline = item15.GetBoxOutline();
												double num18 = boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X;
												if (num18 > num17)
												{
													num17 = num18;
												}
											}
											catch
											{
											}
										}
										double num19 = 0.0;
										foreach (Viewport item16 in list7)
										{
											try
											{
												Outline boxOutline2 = item16.GetBoxOutline();
												double num20 = boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X;
												if (num20 > num19)
												{
													num19 = num20;
												}
											}
											catch
											{
											}
										}
										double num21 = num17 + ((list6.Any() && list7.Any()) ? num5 : 0.0) + num19;
										double num22 = 0.0;
										foreach (Viewport item17 in list8)
										{
											try
											{
												Outline boxOutline3 = item17.GetBoxOutline();
												double num23 = boxOutline3.MaximumPoint.X - boxOutline3.MinimumPoint.X;
												if (num23 > num22)
												{
													num22 = num23;
												}
											}
											catch
											{
											}
										}
										num16 = Math.Max(num21, num22);
										double num24 = 0.0;
										if (!(num16 <= num21))
										{
											num24 = (num16 - num21) / 2.0;
										}
										double num25 = rowGroup2.TopY - maxBlockHeight4;
										for (int num26 = list8.Count - 1; num26 >= 0; num26--)
										{
											Viewport viewport2 = list8[num26];
											Outline boxOutline4 = viewport2.GetBoxOutline();
											double num27 = boxOutline4.MaximumPoint.X - boxOutline4.MinimumPoint.X;
											double num28 = boxOutline4.MaximumPoint.Y - boxOutline4.MinimumPoint.Y;
											dictionary2[viewport2.ViewId] = num15 + (num16 - num27) / 2.0;
											dictionary3[viewport2.ViewId] = num25;
											num25 += num28 + num4;
										}
										double num29 = ((!list8.Any()) ? (rowGroup2.TopY - maxBlockHeight4) : num25);
										num25 = num29;
										for (int num30 = list6.Count - 1; num30 >= 0; num30--)
										{
											Viewport viewport3 = list6[num30];
											Outline boxOutline5 = viewport3.GetBoxOutline();
											double num31 = boxOutline5.MaximumPoint.X - boxOutline5.MinimumPoint.X;
											double num32 = boxOutline5.MaximumPoint.Y - boxOutline5.MinimumPoint.Y;
											dictionary2[viewport3.ViewId] = num15 + num24 + (num17 - num31) / 2.0;
											dictionary3[viewport3.ViewId] = num25;
											num25 += num32 + num4;
										}
										num25 = num29;
										for (int num33 = list7.Count - 1; num33 >= 0; num33--)
										{
											Viewport viewport4 = list7[num33];
											Outline boxOutline6 = viewport4.GetBoxOutline();
											double num34 = boxOutline6.MaximumPoint.X - boxOutline6.MinimumPoint.X;
											double num35 = boxOutline6.MaximumPoint.Y - boxOutline6.MinimumPoint.Y;
											dictionary2[viewport4.ViewId] = num15 + num24 + num17 + ((list6.Any() && list7.Any()) ? num5 : 0.0) + (num19 - num34) / 2.0;
											dictionary3[viewport4.ViewId] = num25;
											num25 += num35 + num4;
										}
									}
									else
									{
										double num36 = 0.0;
										foreach (var item18 in list5)
										{
											try
											{
												Outline boxOutline7 = item18.Item1.GetBoxOutline();
												double num37 = boxOutline7.MaximumPoint.X - boxOutline7.MinimumPoint.X;
												if (num37 > num36)
												{
													num36 = num37;
												}
											}
											catch
											{
											}
										}
										num16 = num36;
										double num38 = rowGroup2.TopY - maxBlockHeight4;
										for (int num39 = list5.Count - 1; num39 >= 0; num39--)
										{
											Viewport item6 = list5[num39].Item1;
											Outline boxOutline8 = item6.GetBoxOutline();
											double num40 = boxOutline8.MaximumPoint.X - boxOutline8.MinimumPoint.X;
											double num41 = boxOutline8.MaximumPoint.Y - boxOutline8.MinimumPoint.Y;
											dictionary2[item6.ViewId] = num15 + (num36 - num40) / 2.0;
											dictionary3[item6.ViewId] = num38;
											num38 += num41 + num4;
										}
									}
								}
								else
								{
									double num42 = num15;
									foreach (var item19 in list5)
									{
										Viewport item7 = item19.Item1;
										Outline boxOutline9 = item7.GetBoxOutline();
										double num43 = boxOutline9.MaximumPoint.X - boxOutline9.MinimumPoint.X;
										double num44 = boxOutline9.MaximumPoint.Y - boxOutline9.MinimumPoint.Y;
										dictionary2[item7.ViewId] = num42;
										dictionary3[item7.ViewId] = rowGroup2.TopY - maxBlockHeight4 + (maxBlockHeight4 - num44) / 2.0;
										num42 += num43 + num5;
									}
									num16 = num42 - num5 - num15;
								}
								num15 += num16 + num5;
							}
							foreach (Viewport viewport7 in rowGroup2.Viewports)
							{
								if (!dictionary2.TryGetValue(viewport7.ViewId, out var value3) || !dictionary3.TryGetValue(viewport7.ViewId, out var value4))
								{
									continue;
								}
								Outline boxOutline10 = viewport7.GetBoxOutline();
								double num45 = value3 - boxOutline10.MinimumPoint.X;
								double num46 = value4 - boxOutline10.MinimumPoint.Y;
								if (!(Math.Abs(num45) <= 0.001) || Math.Abs(num46) > 0.001)
								{
									XYZ boxCenter = viewport7.GetBoxCenter();
									viewport7.SetBoxCenter(new XYZ(boxCenter.X + num45, boxCenter.Y + num46, 0.0));
								}
								if (!(if9UAPlCxmr.GetElement(viewport7.ViewId) is View view3))
								{
									continue;
								}
								double num47 = boxOutline10.MaximumPoint.X - boxOutline10.MinimumPoint.X;
								double x2 = 0.0;
								if (arrangeFoundationViewsViewModel_0.LabelAlign == 0)
								{
									x2 = 0.0 - num10;
								}
								else if (arrangeFoundationViewsViewModel_0.LabelAlign != 1)
								{
									if (arrangeFoundationViewsViewModel_0.LabelAlign == 2)
									{
										double num48 = Math.Max(20.0, (double)view3.Name.Length * 1.8) / 304.8;
										x2 = num47 - num48 + num10;
									}
								}
								else
								{
									double num49 = Math.Max(20.0, (double)view3.Name.Length * 1.8) / 304.8;
									x2 = num47 / 2.0 - num49 / 2.0 + num10;
								}
								try
								{
									viewport7.LabelOffset = new XYZ(x2, y, 0.0);
								}
								catch
								{
								}
							}
						}
					}
					transaction4.Commit();
				}
				using Transaction transaction5 = new Transaction(if9UAPlCxmr, "Renumber Detail Numbers");
				transaction5.Start();
				foreach (nF6qxNPN5onoQQVIX2AE item20 in list3)
				{
					BbxUktAA1uM(if9UAPlCxmr, item20.Sheet, item20.McdViewports, item20.McnViewports);
				}
				transaction5.Commit();
			}
			transactionGroup.Assimilate();
		}
		arrangeFoundationViewsViewModel_0.PickStatus = $"Hoàn tất bố trí {list.Count} view cho {list4.Count} móng!";
	}

	private static void BbxUktAA1uM(object object_1, Element element_0, List<Viewport> list_0, List<Viewport> list_1)
	{
		if (element_0 == null || !element_0.IsValidObject)
		{
			return;
		}
		List<Viewport> list = list_0.Where((Viewport v) => v?.IsValidObject ?? false).ToList();
		List<Viewport> list2 = list_1.Where((Viewport v) => v?.IsValidObject ?? false).ToList();
		if (list.Count == 0 && list2.Count == 0)
		{
			return;
		}
		int num = 90000;
		foreach (Viewport item in list.Concat(list2))
		{
			try
			{
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set($"TMP_{num++}");
				}
			}
			catch
			{
			}
		}
		char c = 'A';
		int num2 = 1;
		foreach (Viewport item2 in list)
		{
			try
			{
				Parameter parameter2 = ((Element)item2).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					string value = ((c > 'Z') ? $"A{num2++}" : c.ToString());
					parameter2.Set(value);
					c = (char)(c + 1);
				}
			}
			catch
			{
			}
		}
		int num3 = 1;
		foreach (Viewport item3 in list2)
		{
			try
			{
				Parameter parameter3 = ((Element)item3).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(num3.ToString());
					num3++;
				}
			}
			catch
			{
			}
		}
	}

	private nrvPuuPNtUBECdsLB7q3 XjoUkzxXygt(Vl78wbPcHcw0l9H6RQa7 vl78wbPcHcw0l9H6RQa7_0, int int_0, double double_2, double double_3)
	{
		nrvPuuPNtUBECdsLB7q3 nrvPuuPNtUBECdsLB7q4 = new nrvPuuPNtUBECdsLB7q3();
		List<View> sectionViews = vl78wbPcHcw0l9H6RQa7_0.SectionViews;
		List<View> topRebarViews = vl78wbPcHcw0l9H6RQa7_0.TopRebarViews;
		List<View> bottomRebarViews = vl78wbPcHcw0l9H6RQa7_0.BottomRebarViews;
		List<View> otherViews = vl78wbPcHcw0l9H6RQa7_0.OtherViews;
		int num = int_0;
		if (int_0 == 0)
		{
			num = 1;
		}
		nrvPuuPNtUBECdsLB7q4.LayoutModeUsed = num;
		if (num != 1)
		{
			if (num != 2)
			{
				double num2 = 0.0;
				double num3 = 0.0;
				List<yQmJQ6PNo0X4TOKSRhRg> list = new List<yQmJQ6PNo0X4TOKSRhRg>();
				double num4 = 0.0;
				List<View> list2 = new List<View>();
				list2.AddRange(topRebarViews);
				list2.AddRange(bottomRebarViews);
				if (list2.Any())
				{
					num2 = list2.Max((View view_0) => SuOUAiurYHQ(view_0));
					foreach (View item in list2)
					{
						double width = SuOUAiurYHQ(item);
						double num5 = lA2UAeh6ndY(item);
						list.Add(new yQmJQ6PNo0X4TOKSRhRg
						{
							ViewId = item.Id,
							Name = item.Name,
							Width = width,
							Height = num5,
							LocalX = 0.0,
							LocalY = num4 - num5
						});
						num4 -= num5 + double_2;
					}
					num3 = 0.0 - num4 - double_2;
					foreach (yQmJQ6PNo0X4TOKSRhRg item2 in list)
					{
						item2.LocalX = (num2 - item2.Width) / 2.0;
					}
				}
				double num6 = 0.0;
				double num7 = 0.0;
				List<yQmJQ6PNo0X4TOKSRhRg> list3 = new List<yQmJQ6PNo0X4TOKSRhRg>();
				double num8 = 0.0;
				if (sectionViews.Any())
				{
					num6 = sectionViews.Max((View view_0) => SuOUAiurYHQ(view_0));
					foreach (View item3 in sectionViews)
					{
						double width2 = SuOUAiurYHQ(item3);
						double num9 = lA2UAeh6ndY(item3);
						list3.Add(new yQmJQ6PNo0X4TOKSRhRg
						{
							ViewId = item3.Id,
							Name = item3.Name,
							Width = width2,
							Height = num9,
							LocalX = 0.0,
							LocalY = num8 - num9
						});
						num8 -= num9 + double_2;
					}
					num7 = 0.0 - num8 - double_2;
					foreach (yQmJQ6PNo0X4TOKSRhRg item4 in list3)
					{
						item4.LocalX = (num6 - item4.Width) / 2.0;
					}
				}
				double num10 = 0.0;
				double num11 = Math.Max(num3, num7);
				if (!list.Any() || !list3.Any())
				{
					if (!list.Any())
					{
						if (list3.Any())
						{
							nrvPuuPNtUBECdsLB7q4.Viewports.AddRange(list3);
							num10 = num6;
						}
					}
					else
					{
						nrvPuuPNtUBECdsLB7q4.Viewports.AddRange(list);
						num10 = num2;
					}
				}
				else
				{
					double num12 = 0.0 - num11;
					double num13 = num12 - (0.0 - num3);
					foreach (yQmJQ6PNo0X4TOKSRhRg item5 in list)
					{
						item5.LocalY += num13;
						nrvPuuPNtUBECdsLB7q4.Viewports.Add(item5);
					}
					double num14 = num12 - (0.0 - num7);
					foreach (yQmJQ6PNo0X4TOKSRhRg item6 in list3)
					{
						item6.LocalX += num2 + double_3;
						item6.LocalY += num14;
						nrvPuuPNtUBECdsLB7q4.Viewports.Add(item6);
					}
					num10 = num2 + double_3 + num6;
				}
				double num15 = 0.0;
				double num16 = 0.0;
				List<yQmJQ6PNo0X4TOKSRhRg> list4 = new List<yQmJQ6PNo0X4TOKSRhRg>();
				double num17 = 0.0 - num11 - ((num11 <= 0.0) ? 0.0 : double_2);
				if (otherViews.Any())
				{
					num15 = otherViews.Max((View view_0) => SuOUAiurYHQ(view_0));
					foreach (View item7 in otherViews)
					{
						double width3 = SuOUAiurYHQ(item7);
						double num18 = lA2UAeh6ndY(item7);
						list4.Add(new yQmJQ6PNo0X4TOKSRhRg
						{
							ViewId = item7.Id,
							Name = item7.Name,
							Width = width3,
							Height = num18,
							LocalX = 0.0,
							LocalY = num17 - num18
						});
						num17 -= num18 + double_2;
					}
					num16 = 0.0 - num17 - double_2 - num11 - ((num11 <= 0.0) ? 0.0 : double_2);
					double num19 = Math.Max(num10, num15);
					if (!(num19 <= num10))
					{
						double num20 = (num19 - num10) / 2.0;
						foreach (yQmJQ6PNo0X4TOKSRhRg viewport in nrvPuuPNtUBECdsLB7q4.Viewports)
						{
							viewport.LocalX += num20;
						}
						num10 = num19;
					}
					foreach (yQmJQ6PNo0X4TOKSRhRg item8 in list4)
					{
						item8.LocalX = (num19 - item8.Width) / 2.0;
						nrvPuuPNtUBECdsLB7q4.Viewports.Add(item8);
					}
					num11 += num16 + ((num11 <= 0.0) ? 0.0 : double_2);
				}
				nrvPuuPNtUBECdsLB7q4.Width = num10;
				nrvPuuPNtUBECdsLB7q4.Height = num11;
			}
			else
			{
				List<View> list5 = new List<View>();
				list5.AddRange(sectionViews);
				list5.AddRange(topRebarViews);
				list5.AddRange(bottomRebarViews);
				list5.AddRange(otherViews);
				if (list5.Count == 0)
				{
					return nrvPuuPNtUBECdsLB7q4;
				}
				double num21 = 0.0;
				double num22 = list5.Max((View view_0) => SuOUAiurYHQ(view_0));
				foreach (View item9 in list5)
				{
					double width4 = SuOUAiurYHQ(item9);
					double num23 = lA2UAeh6ndY(item9);
					nrvPuuPNtUBECdsLB7q4.Viewports.Add(new yQmJQ6PNo0X4TOKSRhRg
					{
						ViewId = item9.Id,
						Name = item9.Name,
						Width = width4,
						Height = num23,
						LocalX = 0.0,
						LocalY = num21 - num23
					});
					num21 -= num23 + double_2;
				}
				nrvPuuPNtUBECdsLB7q4.Width = num22;
				nrvPuuPNtUBECdsLB7q4.Height = 0.0 - num21 - double_2;
				foreach (yQmJQ6PNo0X4TOKSRhRg viewport2 in nrvPuuPNtUBECdsLB7q4.Viewports)
				{
					viewport2.LocalX = (num22 - viewport2.Width) / 2.0;
				}
			}
		}
		else
		{
			List<View> list6 = new List<View>();
			list6.AddRange(bottomRebarViews);
			list6.AddRange(topRebarViews);
			list6.AddRange(sectionViews);
			list6.AddRange(otherViews);
			if (list6.Count == 0)
			{
				return nrvPuuPNtUBECdsLB7q4;
			}
			double num24 = 0.0;
			double num25 = list6.Max((View view_0) => lA2UAeh6ndY(view_0));
			foreach (View item10 in list6)
			{
				double num26 = SuOUAiurYHQ(item10);
				double num27 = lA2UAeh6ndY(item10);
				nrvPuuPNtUBECdsLB7q4.Viewports.Add(new yQmJQ6PNo0X4TOKSRhRg
				{
					ViewId = item10.Id,
					Name = item10.Name,
					Width = num26,
					Height = num27,
					LocalX = num24,
					LocalY = (0.0 - (num25 - num27)) / 2.0
				});
				num24 += num26 + double_3;
			}
			nrvPuuPNtUBECdsLB7q4.Width = num24 - double_3;
			nrvPuuPNtUBECdsLB7q4.Height = num25;
		}
		return nrvPuuPNtUBECdsLB7q4;
	}

	private bool d99UAV6fbEN(string string_0, string[] string_1)
	{
		string text = NRjUAHchxy3(string_0);
		foreach (string string_2 in string_1)
		{
			string value = NRjUAHchxy3(string_2);
			if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private HashSet<string> o6YUAnbCGQf(Document document_1, ElementId elementId_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (document_1 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return hashSet;
		}
		if (!(document_1.GetElement(elementId_0) is View { IsTemplate: false, ViewType: not ViewType.DraftingView } view))
		{
			return hashSet;
		}
		try
		{
			foreach (Element item in new FilteredElementCollector(document_1, view.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
			{
				string text = item.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private string frsUAsLCYkr(string string_0, string[] string_1, string[] string_2, string[] string_3)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "";
		}
		string input = NRjUAHchxy3(string_0);
		foreach (string item in string_1.Concat(string_2).Concat(string_3).Concat(new string[23]
		{
			"CHI TIET MONG", "CHI TIẾT MÓNG", "MAT BANG MONG", "MẶT BẰNG MÓNG", "MAT CAT MONG", "MẶT CẮT MÓNG", "MONG", "MÓNG", "THEP", "THÉP",
			"BẢN VẼ", "BAN VE", "CHI TIET", "CHI TIẾT", "MAT BANG", "MẶT BẰNG", "MAT CAT", "MẶT CẮT", "MCC", "MCD",
			"MCN", "MC", "MB"
		}))
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				string str = NRjUAHchxy3(item);
				input = Regex.Replace(input, "\\b" + Regex.Escape(str) + "\\b", "", RegexOptions.IgnoreCase);
				input = Regex.Replace(input, Regex.Escape(str), "", RegexOptions.IgnoreCase);
			}
		}
		input = Regex.Replace(input, "\\s*\\(\\s*(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?\\s*\\)", "", RegexOptions.IgnoreCase);
		input = Regex.Replace(input, "\\b(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?", "", RegexOptions.IgnoreCase);
		input = input.Trim('_', ' ', '-', '(', ')');
		if (string.IsNullOrWhiteSpace(input))
		{
			input = NRjUAHchxy3(string_0).Trim();
		}
		return input;
	}

	private string NRjUAHchxy3(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string[] array = new string[134]
			{
				"á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ",
				"ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ", "đ", "é", "è",
				"ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ", "í",
				"ì", "ỉ", "ĩ", "ị", "ó", "ò", "ỏ", "õ", "ọ", "ô",
				"ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ",
				"ợ", "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử",
				"ữ", "ự", "ý", "ỳ", "ỷ", "ỹ", "ỵ", "Á", "À", "Ả",
				"Ã", "Ạ", "Â", "Ấ", "Ầ", "Ẩ", "Ẫ", "Ậ", "Ă", "Ắ",
				"Ằ", "Ẳ", "Ẵ", "Ặ", "Đ", "É", "È", "E", "Ẽ", "Ẹ",
				"Ê", "Ế", "Ề", "Ể", "Ễ", "Ệ", "Í", "Ì", "Ỉ", "Ĩ",
				"Ị", "Ó", "Ò", "Ỏ", "Õ", "Q", "Ô", "Ố", "Ồ", "Ổ",
				"Ỗ", "Ộ", "Ơ", "Ớ", "Ờ", "Ở", "Ỡ", "Ợ", "Ú", "Ù",
				"Ủ", "Ũ", "Ụ", "Ư", "Ứ", "Ừ", "Ử", "Ữ", "Ự", "Ý",
				"À", "Ỷ", "Ỹ", "Ỵ"
			};
			string[] array2 = new string[134]
			{
				"a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
				"a", "a", "a", "a", "a", "a", "a", "d", "e", "e",
				"e", "e", "e", "e", "e", "e", "e", "e", "e", "i",
				"i", "i", "i", "i", "o", "o", "o", "o", "o", "o",
				"o", "o", "o", "o", "o", "o", "o", "o", "o", "o",
				"o", "u", "u", "u", "u", "u", "u", "u", "u", "u",
				"u", "u", "y", "y", "y", "y", "y", "A", "A", "A",
				"A", "A", "A", "A", "A", "A", "A", "A", "A", "A",
				"A", "A", "A", "A", "D", "E", "E", "E", "E", "E",
				"E", "E", "E", "E", "E", "E", "I", "I", "I", "I",
				"I", "O", "O", "O", "O", "O", "O", "O", "O", "O",
				"O", "O", "O", "O", "O", "O", "O", "O", "U", "U",
				"U", "U", "U", "U", "U", "U", "U", "U", "U", "Y",
				"A", "Y", "Y", "Y"
			};
			for (int i = 0; i < array.Length; i++)
			{
				string_0 = string_0.Replace(array[i], array2[i]);
			}
			return string_0;
		}
		return "";
	}

	private void n08UAU3WVML(View view_0)
	{
		if (view_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
			if (parameter != null && !parameter.IsReadOnly && parameter.AsInteger() == 0)
			{
				parameter.Set(1);
			}
		}
		catch
		{
		}
	}

	private static bool juBUALteihI(View view_0, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double_2 = 0.0;
		double_3 = 0.0;
		double_4 = 0.0;
		double_5 = 0.0;
		if (view_0 == null)
		{
			return false;
		}
		if (view_0.CropBoxActive)
		{
			try
			{
				ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
				if (cropRegionShapeManager != null)
				{
					IList<CurveLoop> cropShape = cropRegionShapeManager.GetCropShape();
					if (cropShape != null && cropShape.Count > 0)
					{
						Transform inverse = view_0.CropBox.Transform.Inverse;
						double num = double.MaxValue;
						double num2 = double.MinValue;
						double num3 = double.MaxValue;
						double num4 = double.MinValue;
						bool flag = false;
						foreach (CurveLoop item in cropShape)
						{
							foreach (Curve item2 in item)
							{
								for (int i = 0; i < 2; i++)
								{
									XYZ endPoint = item2.GetEndPoint(i);
									XYZ xYZ = inverse.OfPoint(endPoint);
									if (!(xYZ.X >= num))
									{
										num = xYZ.X;
									}
									if (!(xYZ.X <= num2))
									{
										num2 = xYZ.X;
									}
									if (!(xYZ.Y >= num3))
									{
										num3 = xYZ.Y;
									}
									if (!(xYZ.Y <= num4))
									{
										num4 = xYZ.Y;
									}
									flag = true;
								}
							}
						}
						if (flag)
						{
							double_2 = num;
							double_3 = num2;
							double_4 = num3;
							double_5 = num4;
							return true;
						}
					}
				}
			}
			catch
			{
			}
			BoundingBoxXYZ cropBox = view_0.CropBox;
			if (cropBox != null)
			{
				double_2 = cropBox.Min.X;
				double_3 = cropBox.Max.X;
				double_4 = cropBox.Min.Y;
				double_5 = cropBox.Max.Y;
				return true;
			}
			return false;
		}
		return false;
	}

	private bool LNhUAC3XNFU(View view_0)
	{
		if (view_0 == null)
		{
			return false;
		}
		return ec0UADpjT9o.Contains(view_0.Id);
	}

	private double SuOUAiurYHQ(View view_0)
	{
		double num = 1.0;
		if (view_0.CropBoxActive)
		{
			if (juBUALteihI(view_0, out var double_, out var double_2, out var _, out var _))
			{
				num = (double_2 - double_) / (double)view_0.Scale;
				try
				{
					Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
					if (parameter == null || parameter.AsInteger() != 1)
					{
						num += (LNhUAC3XNFU(view_0) ? (25.0 / 762.0) : 0.049212598425196846);
					}
					else
					{
						ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
						if (cropRegionShapeManager != null)
						{
							num += cropRegionShapeManager.LeftAnnotationCropOffset + cropRegionShapeManager.RightAnnotationCropOffset;
						}
					}
				}
				catch
				{
					num += (LNhUAC3XNFU(view_0) ? (25.0 / 762.0) : 0.049212598425196846);
				}
			}
		}
		else
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					num = outline.Max.U - outline.Min.U + 0.016404199475065617;
				}
			}
			catch
			{
			}
		}
		return num + NwKUAROSSkI;
	}

	private double lA2UAeh6ndY(View view_0)
	{
		double num = 1.0;
		double num2 = ((!LNhUAC3XNFU(view_0)) ? 0.11482939632545931 : 0.08202099737532809);
		double double_;
		double double_2;
		double double_3;
		double double_4;
		if (!view_0.CropBoxActive)
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					num = outline.Max.V - outline.Min.V + 0.09842519685039369;
				}
			}
			catch
			{
			}
		}
		else if (juBUALteihI(view_0, out double_, out double_2, out double_3, out double_4))
		{
			num = (double_4 - double_3) / (double)view_0.Scale;
			try
			{
				Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
				if (parameter != null && parameter.AsInteger() == 1)
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						num += cropRegionShapeManager.TopAnnotationCropOffset + cropRegionShapeManager.BottomAnnotationCropOffset;
					}
				}
			}
			catch
			{
			}
			num += num2;
		}
		return num + VQoUAJLOP07;
	}

	private Viewport yWPUAlAL63e(Document document_1, ViewSheet viewSheet_0, ElementId elementId_0, XYZ xyz_0)
	{
		List<Viewport> list = (from Viewport v in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
			where v.ViewId == elementId_0
			select v).ToList();
		Viewport viewport = null;
		foreach (Viewport item in list)
		{
			if (item.SheetId == viewSheet_0.Id)
			{
				viewport = item;
				continue;
			}
			try
			{
				document_1.Delete(item.Id);
			}
			catch
			{
			}
		}
		if (viewport == null)
		{
			if (!Viewport.CanAddViewToSheet(document_1, viewSheet_0.Id, elementId_0))
			{
				return null;
			}
			viewport = Viewport.Create(document_1, viewSheet_0.Id, elementId_0, xyz_0);
		}
		Outline boxOutline = viewport.GetBoxOutline();
		double x = boxOutline.MinimumPoint.X;
		double y = boxOutline.MaximumPoint.Y;
		double num = xyz_0.X - x;
		double num2 = xyz_0.Y - y;
		XYZ boxCenter = viewport.GetBoxCenter();
		viewport.SetBoxCenter(new XYZ(boxCenter.X + num, boxCenter.Y + num2, 0.0));
		return viewport;
	}

	private ElementId yvWUAMdGTgJ(ViewSheet viewSheet_0)
	{
		Element? element = new FilteredElementCollector(if9UAPlCxmr, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault();
		object obj;
		if (element == null)
		{
			obj = null;
		}
		else
		{
			obj = element.GetTypeId();
			if (obj != null)
			{
				goto IL_0048;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_0048;
		IL_0048:
		return (ElementId)obj;
	}

	private void BV7UA9hH4XD(ViewSheet viewSheet_0, ViewSheet viewSheet_1)
	{
		foreach (Parameter parameter3 in viewSheet_0.Parameters)
		{
			if (parameter3.IsReadOnly || !(parameter3.Definition.Name != "Sheet Number") || !(parameter3.Definition.Name != "Sheet Name"))
			{
				continue;
			}
			Parameter parameter2 = ((Element)viewSheet_1).get_Parameter(parameter3.Definition);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				switch (parameter3.StorageType)
				{
				case StorageType.ElementId:
					parameter2.Set(parameter3.AsElementId());
					break;
				case StorageType.Integer:
					parameter2.Set(parameter3.AsInteger());
					break;
				case StorageType.String:
					parameter2.Set(parameter3.AsString());
					break;
				case StorageType.Double:
					parameter2.Set(parameter3.AsDouble());
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private double LjwUAxnnL4v(View view_0)
	{
		return lA2UAeh6ndY(view_0);
	}

	[CompilerGenerated]
	private double Gk8UAmysbnA(View view_0)
	{
		return lA2UAeh6ndY(view_0);
	}

	[CompilerGenerated]
	private double vo3UAjyfTo6(View view_0)
	{
		return lA2UAeh6ndY(view_0);
	}

	[CompilerGenerated]
	private double Uu4UAN0lYyA(View view_0)
	{
		return lA2UAeh6ndY(view_0);
	}

	[CompilerGenerated]
	private double SKTUAclGPea(View view_0)
	{
		return SuOUAiurYHQ(view_0);
	}

	[CompilerGenerated]
	private double LP5UATkvcru(View view_0)
	{
		return SuOUAiurYHQ(view_0);
	}

	[CompilerGenerated]
	private double r6uUA3SQK83(View view_0)
	{
		return SuOUAiurYHQ(view_0);
	}

	[CompilerGenerated]
	private double BsYUAZRVj8E(View view_0)
	{
		return SuOUAiurYHQ(view_0);
	}

	internal static bool EhjE2ewQ4reaq4atouiY()
	{
		return gHjbEdwQE5YEcSm82Ia8 == null;
	}
}
