using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Views;
using Microsoft.Win32;
using HtStructural.Addin.Features.Annotation.Dimension.Beam;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.BeamPresentation2D;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class BeamPresentation2DWindow : BaseWindow, IComponentConnector
{
	private class gshY0T3waK3eJZdRmgPJ
	{
		[CompilerGenerated]
		private FamilyInstance pY23wKpZiEf;

		[CompilerGenerated]
		private double ked3wEwe0k1;

		[CompilerGenerated]
		private double MdZ3w4AQIJc;

		[CompilerGenerated]
		private double BpX3wohxgPN;

		[CompilerGenerated]
		private double mum3wk7gUmQ;

		[CompilerGenerated]
		private double CbB3wAv28Ca;

		private static object JpWxZmr4i00esayxSeXn;

		public FamilyInstance Beam
		{
			[CompilerGenerated]
			get
			{
				return pY23wKpZiEf;
			}
			[CompilerGenerated]
			set
			{
				pY23wKpZiEf = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return ked3wEwe0k1;
			}
			[CompilerGenerated]
			set
			{
				ked3wEwe0k1 = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return MdZ3w4AQIJc;
			}
			[CompilerGenerated]
			set
			{
				MdZ3w4AQIJc = value;
			}
		}

		public double CenterV
		{
			[CompilerGenerated]
			get
			{
				return BpX3wohxgPN;
			}
			[CompilerGenerated]
			set
			{
				BpX3wohxgPN = value;
			}
		}

		public double W
		{
			[CompilerGenerated]
			get
			{
				return mum3wk7gUmQ;
			}
			[CompilerGenerated]
			set
			{
				mum3wk7gUmQ = value;
			}
		}

		public double Score
		{
			[CompilerGenerated]
			get
			{
				return CbB3wAv28Ca;
			}
			[CompilerGenerated]
			set
			{
				CbB3wAv28Ca = value;
			}
		}

		internal static bool WLZrfBr4en9O4JtKMwSC()
		{
			return JpWxZmr4i00esayxSeXn == null;
		}
	}

	public class OMk7L63wFsS71DHykJ1F
	{
		[CompilerGenerated]
		private ElementId K7e3wYxRSDL;

		[CompilerGenerated]
		private string oeX3wdv3Kwt;

		private static object Omi8m4r4MISFhD5MrOyp;

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return K7e3wYxRSDL;
			}
			[CompilerGenerated]
			set
			{
				K7e3wYxRSDL = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return oeX3wdv3Kwt;
			}
			[CompilerGenerated]
			set
			{
				oeX3wdv3Kwt = value;
			}
		}

		public override string ToString()
		{
			return Name;
		}

		internal static bool W2Zlkhr49oBIDZbSeCmk()
		{
			return Omi8m4r4MISFhD5MrOyp == null;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<string, bool> _003C_003E9__27_0;

		public static Func<string, bool> _003C_003E9__27_1;

		public static Func<string, bool> _003C_003E9__27_2;

		public static Func<FamilySymbol, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_3;

		public static Func<OMk7L63wFsS71DHykJ1F, string> _003C_003E9__27_4;

		public static Func<DimensionType, bool> _003C_003E9__27_5;

		public static Func<DimensionType, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_6;

		public static Func<OMk7L63wFsS71DHykJ1F, string> _003C_003E9__27_7;

		public static Func<SpotDimensionType, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_8;

		public static Func<OMk7L63wFsS71DHykJ1F, string> _003C_003E9__27_9;

		public static Func<MultiReferenceAnnotationType, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_10;

		public static Func<OMk7L63wFsS71DHykJ1F, string> _003C_003E9__27_11;

		public static Func<FamilySymbol, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_12;

		public static Func<OMk7L63wFsS71DHykJ1F, string> _003C_003E9__27_13;

		public static Func<Element, bool> _003C_003E9__27_14;

		public static Func<ElementType, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_15;

		public static Func<OMk7L63wFsS71DHykJ1F, string> _003C_003E9__27_16;

		public static Func<ViewFamilyType, bool> _003C_003E9__27_17;

		public static Func<ViewFamilyType, bool> _003C_003E9__27_18;

		public static Func<ViewFamilyType, string> _003C_003E9__27_19;

		public static Func<ViewFamilyType, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_20;

		public static Func<ViewFamilyType, bool> _003C_003E9__27_21;

		public static Func<ViewFamilyType, string> _003C_003E9__27_22;

		public static Func<ViewFamilyType, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_23;

		public static Func<Autodesk.Revit.DB.View, bool> _003C_003E9__27_24;

		public static Func<Autodesk.Revit.DB.View, string> _003C_003E9__27_25;

		public static Func<Autodesk.Revit.DB.View, OMk7L63wFsS71DHykJ1F> _003C_003E9__27_26;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_27;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_28;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_29;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_30;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_31;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_32;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_33;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_34;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_35;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_36;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_37;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_38;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_39;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_40;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_41;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_42;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__27_43;

		public static Func<BeamPresentationViewItem, bool> _003C_003E9__29_0;

		public static DispatcherOperationCallback _003C_003E9__34_0;

		public static Func<gshY0T3waK3eJZdRmgPJ, double> _003C_003E9__41_0;

		public static Func<gshY0T3waK3eJZdRmgPJ, double> _003C_003E9__41_1;

		public static Func<gshY0T3waK3eJZdRmgPJ, FamilyInstance> _003C_003E9__41_2;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__45_6;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__45_8;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__45_10;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__45_12;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__45_14;

		public static Func<OMk7L63wFsS71DHykJ1F, bool> _003C_003E9__46_3;

		public static Func<string, string> _003C_003E9__52_0;

		private static _003C_003Ec nnXlDRr4cZeINTBxbLLQ;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal bool _003CLoadRevitData_003Eb__27_0(string s)
		{
			return s.Equals("Thép dọc", StringComparison.OrdinalIgnoreCase);
		}

		internal bool _003CLoadRevitData_003Eb__27_1(string s)
		{
			return s.Contains("Thep doc");
		}

		internal bool _003CLoadRevitData_003Eb__27_2(string s)
		{
			return s.Contains("Heavy");
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_3(FamilySymbol t)
		{
			string text = "";
			try
			{
				text = ((Element)t).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(text))
			{
				text = t.FamilyName;
			}
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = t.Id,
				Name = text + ": " + t.Name
			};
		}

		internal string _003CLoadRevitData_003Eb__27_4(OMk7L63wFsS71DHykJ1F i)
		{
			return i.Name;
		}

		internal bool _003CLoadRevitData_003Eb__27_5(DimensionType dt)
		{
			return dt.StyleType == DimensionStyleType.Linear;
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_6(DimensionType d)
		{
			string text = "";
			try
			{
				text = ((Element)d).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(text))
			{
				text = d.FamilyName;
			}
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = d.Id,
				Name = text + ": " + d.Name
			};
		}

		internal string _003CLoadRevitData_003Eb__27_7(OMk7L63wFsS71DHykJ1F i)
		{
			return i.Name;
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_8(SpotDimensionType t)
		{
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = t.Id,
				Name = t.Name
			};
		}

		internal string _003CLoadRevitData_003Eb__27_9(OMk7L63wFsS71DHykJ1F i)
		{
			return i.Name;
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_10(MultiReferenceAnnotationType t)
		{
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = t.Id,
				Name = t.Name
			};
		}

		internal string _003CLoadRevitData_003Eb__27_11(OMk7L63wFsS71DHykJ1F i)
		{
			return i.Name;
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_12(FamilySymbol t)
		{
			string text = "";
			try
			{
				text = ((Element)t).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(text))
			{
				text = t.FamilyName;
			}
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = t.Id,
				Name = text + ": " + t.Name
			};
		}

		internal string _003CLoadRevitData_003Eb__27_13(OMk7L63wFsS71DHykJ1F i)
		{
			return i.Name;
		}

		internal bool _003CLoadRevitData_003Eb__27_14(Element x)
		{
			return x.get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport";
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_15(ElementType t)
		{
			string text = "";
			try
			{
				text = ((Element)t).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(text))
			{
				text = t.FamilyName;
			}
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = t.Id,
				Name = text + ": " + t.Name
			};
		}

		internal string _003CLoadRevitData_003Eb__27_16(OMk7L63wFsS71DHykJ1F i)
		{
			return i.Name;
		}

		internal bool _003CLoadRevitData_003Eb__27_17(ViewFamilyType t)
		{
			if (t.ViewFamily == ViewFamily.Section)
			{
				return true;
			}
			return t.ViewFamily == ViewFamily.Detail;
		}

		internal bool _003CLoadRevitData_003Eb__27_18(ViewFamilyType t)
		{
			return t.ViewFamily == ViewFamily.Section;
		}

		internal string _003CLoadRevitData_003Eb__27_19(ViewFamilyType t)
		{
			return t.Name;
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_20(ViewFamilyType t)
		{
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = t.Id,
				Name = t.Name
			};
		}

		internal bool _003CLoadRevitData_003Eb__27_21(ViewFamilyType t)
		{
			return t.ViewFamily == ViewFamily.Detail;
		}

		internal string _003CLoadRevitData_003Eb__27_22(ViewFamilyType t)
		{
			return t.Name;
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_23(ViewFamilyType t)
		{
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = t.Id,
				Name = t.Name
			};
		}

		internal bool _003CLoadRevitData_003Eb__27_24(Autodesk.Revit.DB.View v)
		{
			if (v == null || !v.IsTemplate)
			{
				return false;
			}
			if (v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail)
			{
				return true;
			}
			return v.ViewType == ViewType.Elevation;
		}

		internal string _003CLoadRevitData_003Eb__27_25(Autodesk.Revit.DB.View v)
		{
			return v.Name;
		}

		internal OMk7L63wFsS71DHykJ1F _003CLoadRevitData_003Eb__27_26(Autodesk.Revit.DB.View v)
		{
			return new OMk7L63wFsS71DHykJ1F
			{
				Id = v.Id,
				Name = v.Name
			};
		}

		internal bool _003CLoadRevitData_003Eb__27_27(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("A3_P_RT_DK&KC_MID"))
			{
				return true;
			}
			if (!i.Name.Contains("DK&KC_MID"))
			{
				return false;
			}
			return i.Name.Contains("P_");
		}

		internal bool _003CLoadRevitData_003Eb__27_28(OMk7L63wFsS71DHykJ1F i)
		{
			if (!i.Name.Contains("DK&KC_MID"))
			{
				return i.Name.Contains("KC");
			}
			return true;
		}

		internal bool _003CLoadRevitData_003Eb__27_29(OMk7L63wFsS71DHykJ1F i)
		{
			if (!i.Name.Contains("A3_T_RT_SL&DK_BOT"))
			{
				if (i.Name.Contains("SL&DK_BOT"))
				{
					return i.Name.Contains("T_");
				}
				return false;
			}
			return true;
		}

		internal bool _003CLoadRevitData_003Eb__27_30(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("SL&DK_BOT"))
			{
				return true;
			}
			return i.Name.Contains("SL");
		}

		internal bool _003CLoadRevitData_003Eb__27_31(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("A3_P_RT_SL&DK_BOT"))
			{
				return true;
			}
			if (!i.Name.Contains("SL&DK_BOT"))
			{
				return false;
			}
			return i.Name.Contains("P_");
		}

		internal bool _003CLoadRevitData_003Eb__27_32(OMk7L63wFsS71DHykJ1F i)
		{
			if (!i.Name.Contains("SL&DK_BOT"))
			{
				return i.Name.Contains("SL");
			}
			return true;
		}

		internal bool _003CLoadRevitData_003Eb__27_33(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("390634") || i.Name.Contains("Linear"))
			{
				return true;
			}
			return i.Name.Contains("Dim");
		}

		internal bool _003CLoadRevitData_003Eb__27_34(OMk7L63wFsS71DHykJ1F x)
		{
			if (x.Name.Contains("Cao độ mặt đứng") || x.Name.Contains("Spot"))
			{
				return true;
			}
			return x.Name.Contains("Cao do");
		}

		internal bool _003CLoadRevitData_003Eb__27_35(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("A3_P_RT_SL&DK_BOT");
		}

		internal bool _003CLoadRevitData_003Eb__27_36(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("@BSA3-RT_BOT");
		}

		internal bool _003CLoadRevitData_003Eb__27_37(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("A3_P_RT_SL&DK_BOT");
		}

		internal bool _003CLoadRevitData_003Eb__27_38(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("A3_P_RT_DK&KC_BOT");
		}

		internal bool _003CLoadRevitData_003Eb__27_39(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("A3_T_RT_DK&KC_BOT");
		}

		internal bool _003CLoadRevitData_003Eb__27_40(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("BS-A3_SL");
		}

		internal bool _003CLoadRevitData_003Eb__27_41(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("BS - Linear 2.0mm");
		}

		internal bool _003CLoadRevitData_003Eb__27_42(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("BS-2");
		}

		internal bool _003CLoadRevitData_003Eb__27_43(OMk7L63wFsS71DHykJ1F x)
		{
			return x.Name.Contains("Break Line");
		}

		internal bool _003CBtnRun_Click_003Eb__29_0(BeamPresentationViewItem i)
		{
			return i.IsSelected;
		}

		internal object _003CDoEvents_003Eb__34_0(object f)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((DispatcherFrame)f).Continue = false;
			return null;
		}

		internal double _003CAutoDetectBeamsInView_003Eb__41_0(gshY0T3waK3eJZdRmgPJ c)
		{
			return c.Score;
		}

		internal double _003CAutoDetectBeamsInView_003Eb__41_1(gshY0T3waK3eJZdRmgPJ c)
		{
			return c.MinU;
		}

		internal FamilyInstance _003CAutoDetectBeamsInView_003Eb__41_2(gshY0T3waK3eJZdRmgPJ c)
		{
			return c.Beam;
		}

		internal bool _003CLoadSettingsIntoUI_003Eb__45_6(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("DK&KC_MID"))
			{
				return true;
			}
			return i.Name.Contains("KC");
		}

		internal bool _003CLoadSettingsIntoUI_003Eb__45_8(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("A3_T_RT_SL&DK_BOT"))
			{
				return true;
			}
			if (!i.Name.Contains("SL&DK_BOT"))
			{
				return false;
			}
			return i.Name.Contains("T_");
		}

		internal bool _003CLoadSettingsIntoUI_003Eb__45_10(OMk7L63wFsS71DHykJ1F i)
		{
			if (!i.Name.Contains("A3_P_RT_SL&DK_BOT"))
			{
				if (i.Name.Contains("SL&DK_BOT"))
				{
					return i.Name.Contains("P_");
				}
				return false;
			}
			return true;
		}

		internal bool _003CLoadSettingsIntoUI_003Eb__45_12(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("390634") || i.Name.Contains("Linear"))
			{
				return true;
			}
			return i.Name.Contains("Dim");
		}

		internal bool _003CLoadSettingsIntoUI_003Eb__45_14(OMk7L63wFsS71DHykJ1F i)
		{
			if (i.Name.Contains("Cao độ mặt đứng") || i.Name.Contains("Spot"))
			{
				return true;
			}
			return i.Name.Contains("Cao do");
		}

		internal bool _003CGetDefaultMcdViewType_003Eb__46_3(OMk7L63wFsS71DHykJ1F i)
		{
			return i.Name.IndexOf("MCD", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		internal string _003CRefreshPresetCombo_003Eb__52_0(string n)
		{
			return n;
		}

		internal static bool bkGPJBr4TZiiV1oe51rw()
		{
			return nnXlDRr4cZeINTBxbLLQ == null;
		}
	}

	private readonly UIApplication KCmsh5IPywq;

	private readonly Document zMTshuLleNG;

	private readonly List<FamilyInstance> CLEsh1Tafqi;

	[CompilerGenerated]
	private ObservableCollection<BeamPresentationViewItem> yovsh7DuG63 = new ObservableCollection<BeamPresentationViewItem>();

	private bool HcLshOw2Nn0;

	private List<string> yagshqBMBaN;

	private List<OMk7L63wFsS71DHykJ1F> V8jshgq1VsH;

	private List<OMk7L63wFsS71DHykJ1F> YDQsha3cftV;

	private List<OMk7L63wFsS71DHykJ1F> xLAshKiJSXx;

	private List<OMk7L63wFsS71DHykJ1F> vHCshEHXcfe;

	private List<OMk7L63wFsS71DHykJ1F> VfWsh4BA3KR;

	private List<OMk7L63wFsS71DHykJ1F> o94shoLNyen;

	private List<OMk7L63wFsS71DHykJ1F> cSUshkAhWGv;

	private List<OMk7L63wFsS71DHykJ1F> uNEshA5ipsd;

	private List<OMk7L63wFsS71DHykJ1F> qJRshFssoxk;

	private List<string> FZfshYKx27Z;

	private object YTBshdWDSrj;

	private string zQDshpbbRZu;

	private bool Ubbsht1PtCm;

	[CompilerGenerated]
	private bool JNXshzg9gfI;

	private bool RpbswVR2PGm;

	private static object NWrGnOwl7ZhVlV1MR67Z;

	public ObservableCollection<BeamPresentationViewItem> ViewItems
	{
		[CompilerGenerated]
		get
		{
			return yovsh7DuG63;
		}
		[CompilerGenerated]
		set
		{
			yovsh7DuG63 = value;
		}
	}

	public bool IsConfigOnlyMode
	{
		[CompilerGenerated]
		get
		{
			return JNXshzg9gfI;
		}
		[CompilerGenerated]
		set
		{
			JNXshzg9gfI = value;
		}
	}

	public BeamPresentation2DWindow(UIApplication uiapplication_1, List<FamilyInstance> list_12, bool bool_5 = false)
	{
		InitializeComponent();
		KCmsh5IPywq = uiapplication_1;
		zMTshuLleNG = uiapplication_1.ActiveUIDocument.Document;
		CLEsh1Tafqi = list_12;
		IsConfigOnlyMode = bool_5;
		if (IsConfigOnlyMode && BtnRun != null)
		{
			((ContentControl)BtnRun).Content = "Lưu & Đóng";
		}
		mMOsh9Pm5Ku();
		((ItemsControl)DgViews).ItemsSource = ViewItems;
		HcLshOw2Nn0 = true;
		FxSshbh64Hi();
	}

	private void mMOsh9Pm5Ku()
	{
		try
		{
			yagshqBMBaN = new List<string>();
			Category category = zMTshuLleNG.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
			if (category != null)
			{
				foreach (Category subCategory in category.SubCategories)
				{
					yagshqBMBaN.Add(subCategory.Name);
				}
			}
			yagshqBMBaN.Sort();
			((ItemsControl)CbLineStyles).ItemsSource = yagshqBMBaN;
			YTBshdWDSrj = yagshqBMBaN.FirstOrDefault((string s) => s.Equals("Thép dọc", StringComparison.OrdinalIgnoreCase)) ?? yagshqBMBaN.FirstOrDefault((string s) => s.Contains("Thep doc")) ?? yagshqBMBaN.FirstOrDefault((string s) => s.Contains("Heavy")) ?? yagshqBMBaN.FirstOrDefault();
			List<FamilySymbol> source = new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
				.ToList();
			V8jshgq1VsH = (from i in source.Select((FamilySymbol t) =>
				{
					string text = "";
					try
					{
						text = ((Element)t).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(text))
					{
						text = t.FamilyName;
					}
					return new OMk7L63wFsS71DHykJ1F
					{
						Id = t.Id,
						Name = text + ": " + t.Name
					};
				})
				orderby i.Name
				select i).ToList();
			((ItemsControl)CbStirrupTagTypes).ItemsSource = V8jshgq1VsH;
			((ItemsControl)CbLongTagLeftTypes).ItemsSource = V8jshgq1VsH;
			((ItemsControl)CbLongTagRightTypes).ItemsSource = V8jshgq1VsH;
			List<DimensionType> source2 = (from DimensionType dt in new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(DimensionType))
				where dt.StyleType == DimensionStyleType.Linear
				select dt).ToList();
			YDQsha3cftV = (from i in source2.Select((DimensionType d) =>
				{
					string text = "";
					try
					{
						text = ((Element)d).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(text))
					{
						text = d.FamilyName;
					}
					return new OMk7L63wFsS71DHykJ1F
					{
						Id = d.Id,
						Name = text + ": " + d.Name
					};
				})
				orderby i.Name
				select i).ToList();
			((ItemsControl)CbDimTypes).ItemsSource = YDQsha3cftV;
			List<SpotDimensionType> source3 = new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().ToList();
			xLAshKiJSXx = (from t in source3
				select new OMk7L63wFsS71DHykJ1F
				{
					Id = t.Id,
					Name = t.Name
				} into i
				orderby i.Name
				select i).ToList();
			((ItemsControl)CbMcnSpotType).ItemsSource = xLAshKiJSXx;
			((ItemsControl)CbSpotElevationTypes).ItemsSource = xLAshKiJSXx;
			List<MultiReferenceAnnotationType> source4 = new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(MultiReferenceAnnotationType)).Cast<MultiReferenceAnnotationType>().ToList();
			vHCshEHXcfe = (from t in source4
				select new OMk7L63wFsS71DHykJ1F
				{
					Id = t.Id,
					Name = t.Name
				} into i
				orderby i.Name
				select i).ToList();
			((ItemsControl)CbMcnMultiRebarTagType).ItemsSource = vHCshEHXcfe;
			List<FamilySymbol> source5 = new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
				.ToList();
			VfWsh4BA3KR = (from i in source5.Select((FamilySymbol t) =>
				{
					string text = "";
					try
					{
						text = ((Element)t).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(text))
					{
						text = t.FamilyName;
					}
					return new OMk7L63wFsS71DHykJ1F
					{
						Id = t.Id,
						Name = text + ": " + t.Name
					};
				})
				orderby i.Name
				select i).ToList();
			((ItemsControl)CbMcnBreakLineType).ItemsSource = VfWsh4BA3KR;
			((ItemsControl)CbMcnMainTagType).ItemsSource = V8jshgq1VsH;
			((ItemsControl)CbMcnSingleRebarTagType).ItemsSource = V8jshgq1VsH;
			((ItemsControl)CbMcnStirrupRightTagType).ItemsSource = V8jshgq1VsH;
			((ItemsControl)CbMcnStirrupLeftTagType).ItemsSource = V8jshgq1VsH;
			((ItemsControl)CbMcnDimType).ItemsSource = YDQsha3cftV;
			List<ElementType> source6 = (from x in new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(ElementType))
				where x.get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
				select x).Cast<ElementType>().ToList();
			o94shoLNyen = (from i in source6.Select((ElementType t) =>
				{
					string text = "";
					try
					{
						text = ((Element)t).get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString();
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(text))
					{
						text = t.FamilyName;
					}
					return new OMk7L63wFsS71DHykJ1F
					{
						Id = t.Id,
						Name = text + ": " + t.Name
					};
				})
				orderby i.Name
				select i).ToList();
			((ItemsControl)CbMcdViewportType).ItemsSource = o94shoLNyen;
			((ItemsControl)CbMcnViewportType).ItemsSource = o94shoLNyen;
			List<ViewFamilyType> source7 = (from ViewFamilyType t in new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(ViewFamilyType))
				where t.ViewFamily == ViewFamily.Section || t.ViewFamily == ViewFamily.Detail
				select t).ToList();
			cSUshkAhWGv = (from t in source7
				orderby t.ViewFamily == ViewFamily.Section descending, t.Name
				select new OMk7L63wFsS71DHykJ1F
				{
					Id = t.Id,
					Name = t.Name
				}).ToList();
			((ItemsControl)CbMcdViewTypePx).ItemsSource = cSUshkAhWGv;
			((ItemsControl)CbMcdViewTypePy).ItemsSource = cSUshkAhWGv;
			uNEshA5ipsd = (from t in source7
				orderby t.ViewFamily == ViewFamily.Detail descending, t.Name
				select new OMk7L63wFsS71DHykJ1F
				{
					Id = t.Id,
					Name = t.Name
				}).ToList();
			((ItemsControl)CbMcnDetailViewTypePx).ItemsSource = uNEshA5ipsd;
			((ItemsControl)CbMcnDetailViewTypePy).ItemsSource = uNEshA5ipsd;
			List<Autodesk.Revit.DB.View> source8 = (from v in new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(Autodesk.Revit.DB.View)).Cast<Autodesk.Revit.DB.View>().Where((Autodesk.Revit.DB.View v) =>
				{
					if (v == null || !v.IsTemplate)
					{
						return false;
					}
					return v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.Elevation;
				})
				orderby v.Name
				select v).ToList();
			qJRshFssoxk = new List<OMk7L63wFsS71DHykJ1F>
			{
				new OMk7L63wFsS71DHykJ1F
				{
					Id = ElementId.InvalidElementId,
					Name = "<Không gán (None)>"
				}
			};
			qJRshFssoxk.AddRange(source8.Select((Autodesk.Revit.DB.View v) => new OMk7L63wFsS71DHykJ1F
			{
				Id = v.Id,
				Name = v.Name
			}));
			((ItemsControl)CbMcdViewTemplatePx).ItemsSource = qJRshFssoxk;
			((ItemsControl)CbMcdViewTemplatePy).ItemsSource = qJRshFssoxk;
			((ItemsControl)CbMcnViewTemplatePx).ItemsSource = qJRshFssoxk;
			((ItemsControl)CbMcnViewTemplatePy).ItemsSource = qJRshFssoxk;
			FZfshYKx27Z = new List<string>();
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoMcnDam");
			if (Directory.Exists(path))
			{
				try
				{
					string[] files = Directory.GetFiles(path, "*.json");
					for (int num = 0; num < files.Length; num++)
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[num]);
						if (!fileNameWithoutExtension.Equals("global", StringComparison.OrdinalIgnoreCase) && !fileNameWithoutExtension.Equals("settings", StringComparison.OrdinalIgnoreCase))
						{
							FZfshYKx27Z.Add(fileNameWithoutExtension);
						}
					}
				}
				catch
				{
				}
			}
			if (!FZfshYKx27Z.Contains("Default", StringComparer.OrdinalIgnoreCase))
			{
				FZfshYKx27Z.Insert(0, "Default");
			}
			((ItemsControl)CbAutoMcnTemplates).ItemsSource = FZfshYKx27Z;
			string path2 = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamPresentation2D"), "settings.json");
			BeamPresentation2DSettings beamPresentation2DSettings = null;
			if (File.Exists(path2))
			{
				try
				{
					beamPresentation2DSettings = JsonSerializerHelper.cGBnYC0I6N9<BeamPresentation2DSettings>(File.ReadAllText(path2, Encoding.UTF8));
				}
				catch
				{
				}
			}
			zQDshpbbRZu = ((!string.IsNullOrWhiteSpace(beamPresentation2DSettings?.CustomPresetFolderPath) && Directory.Exists(beamPresentation2DSettings.CustomPresetFolderPath)) ? beamPresentation2DSettings.CustomPresetFolderPath : E8xshXCRNnf());
			Uxqsh03RHOf(beamPresentation2DSettings?.LastSelectedPresetName);
			int num2 = 25;
			try
			{
				if (KCmsh5IPywq.ActiveUIDocument?.ActiveView != null && !(KCmsh5IPywq.ActiveUIDocument.ActiveView is ViewSheet))
				{
					num2 = KCmsh5IPywq.ActiveUIDocument.ActiveView.Scale;
				}
			}
			catch
			{
				num2 = 25;
			}
			bool flag = false;
			foreach (ComboBoxItem item in (IEnumerable)((ItemsControl)CbScale).Items)
			{
				if (item.Content.ToString() == num2.ToString())
				{
					((Selector)CbScale).SelectedItem = item;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ComboBoxItem comboBoxItem2 = new ComboBoxItem
				{
					Content = num2.ToString()
				};
				((ItemsControl)CbScale).Items.Add(comboBoxItem2);
				((Selector)CbScale).SelectedItem = comboBoxItem2;
			}
			if (beamPresentation2DSettings == null)
			{
				((Selector)CbMcdViewTypePx).SelectedItem = nUmshhiiMKT(bool_5: true);
				((Selector)CbMcdViewTypePy).SelectedItem = nUmshhiiMKT(bool_5: false);
				((Selector)CbMcdViewTemplatePx).SelectedItem = lHtshwPUG73(bool_5: true, bool_6: true);
				((Selector)CbMcdViewTemplatePy).SelectedItem = lHtshwPUG73(bool_5: true, bool_6: false);
				TxtMcdNamingRule.Text = "CHI TIẾT DẦM {Mark}";
				((Selector)CbLineStyles).SelectedItem = YTBshdWDSrj;
				OMk7L63wFsS71DHykJ1F selectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) =>
				{
					if (i.Name.Contains("A3_P_RT_DK&KC_MID"))
					{
						return true;
					}
					return i.Name.Contains("DK&KC_MID") && i.Name.Contains("P_");
				}) ?? V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("DK&KC_MID") || i.Name.Contains("KC")) ?? V8jshgq1VsH.FirstOrDefault();
				((Selector)CbStirrupTagTypes).SelectedItem = selectedItem;
				OMk7L63wFsS71DHykJ1F selectedItem2 = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) =>
				{
					if (i.Name.Contains("A3_T_RT_SL&DK_BOT"))
					{
						return true;
					}
					return i.Name.Contains("SL&DK_BOT") && i.Name.Contains("T_");
				}) ?? V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("SL&DK_BOT") || i.Name.Contains("SL")) ?? V8jshgq1VsH.FirstOrDefault();
				((Selector)CbLongTagLeftTypes).SelectedItem = selectedItem2;
				OMk7L63wFsS71DHykJ1F selectedItem3 = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) =>
				{
					if (i.Name.Contains("A3_P_RT_SL&DK_BOT"))
					{
						return true;
					}
					return i.Name.Contains("SL&DK_BOT") && i.Name.Contains("P_");
				}) ?? V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("SL&DK_BOT") || i.Name.Contains("SL")) ?? V8jshgq1VsH.FirstOrDefault();
				((Selector)CbLongTagRightTypes).SelectedItem = selectedItem3;
				OMk7L63wFsS71DHykJ1F selectedItem4 = YDQsha3cftV.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("390634") || i.Name.Contains("Linear") || i.Name.Contains("Dim")) ?? YDQsha3cftV.FirstOrDefault();
				((Selector)CbDimTypes).SelectedItem = selectedItem4;
				((System.Windows.Controls.Primitives.ToggleButton)ChkTagElevation).IsChecked = true;
				((Selector)CbSpotElevationTypes).SelectedItem = xLAshKiJSXx.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("Cao độ mặt đứng") || x.Name.Contains("Spot") || x.Name.Contains("Cao do")) ?? xLAshKiJSXx.FirstOrDefault();
				((Selector)CbAutoMcnTemplates).SelectedItem = "Default";
				TxtMcnTagOffset.Text = "300";
				TxtMcnTagHeight.Text = "7.0";
				TxtMcnTagPadding.Text = "0.5";
				TxtMcnMaxDeviation.Text = "12.0";
				TxtMcnRebarOffsetFactor.Text = "2.0";
				TxtMcnOuterTagGap.Text = "100";
				TxtMcnDimTagOffset.Text = "6.0";
				TxtMcnOuterTagSpacing.Text = "4.0";
				((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateDim).IsChecked = true;
				((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateMainTag).IsChecked = true;
				((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateStirrupTag).IsChecked = true;
				((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSideTag).IsChecked = true;
				((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSpot).IsChecked = true;
				((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateBreakLine).IsChecked = true;
				((Selector)CbMcnMainTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("A3_P_RT_SL&DK_BOT")) ?? V8jshgq1VsH.FirstOrDefault();
				((Selector)CbMcnSingleRebarTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("@BSA3-RT_BOT")) ?? V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("A3_P_RT_SL&DK_BOT")) ?? V8jshgq1VsH.FirstOrDefault();
				((Selector)CbMcnStirrupRightTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("A3_P_RT_DK&KC_BOT")) ?? V8jshgq1VsH.FirstOrDefault();
				((Selector)CbMcnStirrupLeftTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("A3_T_RT_DK&KC_BOT")) ?? V8jshgq1VsH.FirstOrDefault();
				((Selector)CbMcnMultiRebarTagType).SelectedItem = vHCshEHXcfe.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("BS-A3_SL")) ?? vHCshEHXcfe.FirstOrDefault();
				((Selector)CbMcnDimType).SelectedItem = YDQsha3cftV.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("BS - Linear 2.0mm")) ?? YDQsha3cftV.FirstOrDefault();
				((Selector)CbMcnSpotType).SelectedItem = xLAshKiJSXx.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("BS-2")) ?? xLAshKiJSXx.FirstOrDefault();
				((Selector)CbMcnBreakLineType).SelectedItem = VfWsh4BA3KR.FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name.Contains("Break Line")) ?? VfWsh4BA3KR.FirstOrDefault();
				((Selector)CbMcnDetailViewTypePx).SelectedItem = xgnshQ50Q4P(bool_5: true);
				((Selector)CbMcnDetailViewTypePy).SelectedItem = xgnshQ50Q4P(bool_5: false);
				((Selector)CbMcnViewTemplatePx).SelectedItem = lHtshwPUG73(bool_5: false, bool_6: true);
				((Selector)CbMcnViewTemplatePy).SelectedItem = lHtshwPUG73(bool_5: false, bool_6: false);
				if (o94shoLNyen != null)
				{
					((Selector)CbMcdViewportType).SelectedItem = o94shoLNyen.FirstOrDefault();
					((Selector)CbMcnViewportType).SelectedItem = o94shoLNyen.FirstOrDefault();
				}
			}
			else
			{
				CrfshGK82tf(beamPresentation2DSettings);
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural - Error", "Loi khi tai du lieu Revit: " + ex.Message);
		}
	}

	private void NJYshxj0ap1(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void UE3shm93Cyj(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!double.TryParse(TxtCutLength.Text, out var result) || !(result > 0.0))
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Chieu dai net xiên phai la so thuc lon hon 0!");
				return;
			}
			double result3;
			double result4;
			double result5;
			double result6;
			double result7;
			double result8;
			double result9;
			double result10;
			double result11;
			double result12;
			double result13;
			double result14;
			double result15;
			double result16;
			int result17;
			string lineStyleName;
			object obj2;
			if (double.TryParse(TxtModelGap.Text, out var result2) && result2 >= 0.0)
			{
				if (!double.TryParse(TxtModelTextHeight.Text, out result3) || !(result3 > 0.0))
				{
					Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach giua cac lop Tag thep phai la so thuc lon hon 0!");
					return;
				}
				if (double.TryParse(TxtModelDimGap.Text, out result4) && !(result4 <= 0.0))
				{
					if (double.TryParse(TxtModelDimOffset.Text, out result5) && result5 >= 0.0)
					{
						if (double.TryParse(TxtSectionOffset.Text, out result6) && result6 >= 0.0)
						{
							if (!double.TryParse(TxtTagOffset.Text, out result7) || !(result7 >= 0.0))
							{
								Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach Tag thep chu toi mep Cot phai la so thuc khong am!");
								return;
							}
							if (!double.TryParse(TxtTagElbowLength.Text, out result8) || !(result8 > 0.0))
							{
								Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Do dai khuyu tag phai la so thuc lon hon 0!");
								return;
							}
							if (double.TryParse(TxtMcnTagOffset.Text, out result9) && result9 >= 0.0)
							{
								if (!double.TryParse(TxtMcnTagHeight.Text, out result10) || !(result10 > 0.0))
								{
									Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Chieu cao chu Tag phai la so thuc lon hon 0!");
									return;
								}
								if (!double.TryParse(TxtMcnTagPadding.Text, out result11) || !(result11 >= 0.0))
								{
									Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang ho tag toi thieu phai la so thuc khong am!");
									return;
								}
								if (!double.TryParse(TxtMcnMaxDeviation.Text, out result12) || !(result12 >= 0.0))
								{
									Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Do lech tag toi da phai la so thuc khong am!");
									return;
								}
								if (!double.TryParse(TxtMcnRebarOffsetFactor.Text, out result13) || result13 < 0.0)
								{
									Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "He so dich thep hang 2 phai la so thuc khong am!");
									return;
								}
								if (double.TryParse(TxtMcnOuterTagGap.Text, out result14) && result14 >= 0.0)
								{
									if (double.TryParse(TxtMcnDimTagOffset.Text, out result15) && !(result15 < 0.0))
									{
										if (!double.TryParse(TxtMcnOuterTagSpacing.Text, out result16) || !(result16 >= 0.0))
										{
											Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach giua cac hang Tag phai la so thuc khong am!");
											return;
										}
										if (!(((Selector)CbScale).SelectedItem is ComboBoxItem comboBoxItem) || !int.TryParse(comboBoxItem.Content.ToString(), out result17))
										{
											result17 = 25;
										}
										lineStyleName = (((Selector)CbLineStyles).SelectedItem as string) ?? "Thép dọc";
										OMk7L63wFsS71DHykJ1F obj = ((Selector)CbStirrupTagTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
										if (obj == null)
										{
											obj2 = null;
										}
										else
										{
											obj2 = obj.Id;
											if (obj2 != null)
											{
												goto IL_0317;
											}
										}
										obj2 = ElementId.InvalidElementId;
										goto IL_0317;
									}
									Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Dim cach Tag thep bien phai la so thuc khong am!");
									return;
								}
								Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Tag bien cach dam phai la so thuc khong am!");
								return;
							}
							Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach dat Tag thep chu (X) phai la so thuc khong am!");
							return;
						}
						Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach MCN toi mep Cot phai la so thuc khong am!");
						return;
					}
					Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach dim toi tag phai la so thuc khong am!");
					return;
				}
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach giua cac hang Dim phai la so thuc lon hon 0!");
				return;
			}
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang ho mep dam phai la so thuc khong am!");
			return;
			IL_0406:
			object obj3;
			ElementId mcnStirrupRightTagTypeId = (ElementId)obj3;
			OMk7L63wFsS71DHykJ1F obj4 = ((Selector)CbMcnStirrupLeftTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj5;
			if (obj4 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = obj4.Id;
				if (obj5 != null)
				{
					goto IL_0426;
				}
			}
			obj5 = ElementId.InvalidElementId;
			goto IL_0426;
			IL_035d:
			object obj6;
			ElementId longitudinalTagRightTypeId = (ElementId)obj6;
			OMk7L63wFsS71DHykJ1F obj7 = ((Selector)CbDimTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj8;
			if (obj7 != null)
			{
				obj8 = obj7.Id;
				if (obj8 != null)
				{
					goto IL_0383;
				}
			}
			else
			{
				obj8 = null;
			}
			obj8 = ElementId.InvalidElementId;
			goto IL_0383;
			IL_0317:
			ElementId stirrupTagTypeId = (ElementId)obj2;
			OMk7L63wFsS71DHykJ1F obj9 = ((Selector)CbLongTagLeftTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj10;
			if (obj9 != null)
			{
				obj10 = obj9.Id;
				if (obj10 != null)
				{
					goto IL_033d;
				}
			}
			else
			{
				obj10 = null;
			}
			obj10 = ElementId.InvalidElementId;
			goto IL_033d;
			IL_0486:
			object obj11;
			ElementId mcnSpotTypeId = (ElementId)obj11;
			OMk7L63wFsS71DHykJ1F obj12 = ((Selector)CbMcnBreakLineType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj13;
			if (obj12 == null)
			{
				obj13 = null;
			}
			else
			{
				obj13 = obj12.Id;
				if (obj13 != null)
				{
					goto IL_04a6;
				}
			}
			obj13 = ElementId.InvalidElementId;
			goto IL_04a6;
			IL_04a6:
			ElementId mcnBreakLineTypeId = (ElementId)obj13;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F = ((Selector)CbMcdViewportType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F2 = ((Selector)CbMcnViewportType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			_ = ((Selector)CbMcdViewTypePx).SelectedItem;
			_ = ((Selector)CbMcdViewTypePy).SelectedItem;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F3 = ((Selector)CbMcdViewTemplatePx).SelectedItem as OMk7L63wFsS71DHykJ1F;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F4 = ((Selector)CbMcdViewTemplatePy).SelectedItem as OMk7L63wFsS71DHykJ1F;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F5 = ((Selector)CbMcnDetailViewTypePx).SelectedItem as OMk7L63wFsS71DHykJ1F;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F6 = ((Selector)CbMcnDetailViewTypePy).SelectedItem as OMk7L63wFsS71DHykJ1F;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F7 = ((Selector)CbMcnViewTemplatePx).SelectedItem as OMk7L63wFsS71DHykJ1F;
			OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F8 = ((Selector)CbMcnViewTemplatePy).SelectedItem as OMk7L63wFsS71DHykJ1F;
			bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)ChkDrawCuts).IsChecked == true;
			bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)ChkTagLongitudinal).IsChecked == true;
			bool valueOrDefault3 = ((System.Windows.Controls.Primitives.ToggleButton)ChkTagStirrup).IsChecked == true;
			bool valueOrDefault4 = ((System.Windows.Controls.Primitives.ToggleButton)ChkDrawDims).IsChecked == true;
			bool valueOrDefault5 = ((System.Windows.Controls.Primitives.ToggleButton)ChkAutoSection).IsChecked == true;
			bool valueOrDefault6 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnAddToSheet).IsChecked == true;
			bool valueOrDefault7 = ((System.Windows.Controls.Primitives.ToggleButton)ChkClear2D).IsChecked == true;
			bool valueOrDefault8 = ((System.Windows.Controls.Primitives.ToggleButton)ChkTagElevation).IsChecked == true;
			bool valueOrDefault9 = ((System.Windows.Controls.Primitives.ToggleButton)ChkDetectPerpBeamAsSupport).IsChecked == true;
			bool valueOrDefault10 = ((System.Windows.Controls.Primitives.ToggleButton)ChkSkipRebarSetStirrup).IsChecked == true;
			bool optionUseFoundationForTagAndMcn = ChkUseFoundationForTagMcn != null && ((System.Windows.Controls.Primitives.ToggleButton)ChkUseFoundationForTagMcn).IsChecked == true;
			string mcnTemplateName = (((Selector)CbAutoMcnTemplates).SelectedItem as string) ?? "Default";
			bool valueOrDefault11 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateDim).IsChecked == true;
			bool valueOrDefault12 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateMainTag).IsChecked == true;
			bool valueOrDefault13 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateStirrupTag).IsChecked == true;
			bool valueOrDefault14 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSideTag).IsChecked == true;
			bool valueOrDefault15 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSpot).IsChecked == true;
			bool valueOrDefault16 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateBreakLine).IsChecked == true;
			ElementId longitudinalTagLeftTypeId;
			ElementId dimensionTypeId;
			ElementId spotElevationTypeId;
			ElementId mcnMainTagTypeId;
			ElementId mcnSingleRebarTagTypeId;
			ElementId mcnStirrupLeftTagTypeId;
			ElementId mcnMultiRebarTagTypeId;
			ElementId mcnDimTypeId;
			if (!valueOrDefault5 || (oMk7L63wFsS71DHykJ1F5 != null && oMk7L63wFsS71DHykJ1F6 != null))
			{
				try
				{
					string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamPresentation2D");
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					string path = Path.Combine(text, "settings.json");
					BeamPresentation2DSettings beamPresentation2DSettings = yYSshBheSUv();
					if (beamPresentation2DSettings != null)
					{
						string contents = JsonSerializerHelper.McUnYeWLV6q(beamPresentation2DSettings);
						File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					}
				}
				catch
				{
				}
				if (IsConfigOnlyMode)
				{
					DialogResult = true;
					Close();
					return;
				}
				List<BeamPresentationViewItem> list = ViewItems.Where((BeamPresentationViewItem i) => i.IsSelected).ToList();
				if (list.Count == 0)
				{
					Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Vui long chon it nhat 1 View trong danh sach de thuc hien!");
					return;
				}
				int num = 0;
				foreach (BeamPresentationViewItem item in list)
				{
					item.Status = "Đang xử lý...";
					shPsh3jQX6y();
					List<FamilyInstance> list2 = null;
					list2 = ((item.View.Id == KCmsh5IPywq.ActiveUIDocument.ActiveView.Id && CLEsh1Tafqi != null && CLEsh1Tafqi.Count > 0) ? CLEsh1Tafqi : qsXshvTE3bc(item.View));
					if (list2 == null || list2.Count == 0)
					{
						item.Status = "Bỏ qua (Không có dầm)";
						continue;
					}
					try
					{
						BeamPresentation2DGenerator beamPresentation2DGenerator = new BeamPresentation2DGenerator(KCmsh5IPywq, list2, item.View)
						{
							Scale = ((((System.Windows.Controls.Primitives.ToggleButton)RbActiveView).IsChecked != true) ? item.View.Scale : result17),
							CutLengthPaper = result,
							ModelGapPaper = result2,
							ModelTextHeightPaper = result3,
							ModelDimGapPaper = result4,
							ModelDimOffsetPaper = result5,
							SectionOffsetMm = result6,
							TagOffsetMm = result7,
							TagElbowLengthPaper = result8,
							LineStyleName = lineStyleName,
							StirrupTagTypeId = stirrupTagTypeId,
							LongitudinalTagLeftTypeId = longitudinalTagLeftTypeId,
							LongitudinalTagRightTypeId = longitudinalTagRightTypeId,
							DimensionTypeId = dimensionTypeId,
							SpotElevationTypeId = spotElevationTypeId,
							OptionDrawCuts = valueOrDefault,
							OptionTagLongitudinal = valueOrDefault2,
							OptionTagStirrup = valueOrDefault3,
							OptionDrawDims = valueOrDefault4,
							OptionAutoSection = valueOrDefault5,
							OptionMcnAddToSheet = valueOrDefault6,
							OptionClear2D = valueOrDefault7,
							OptionTagElevation = valueOrDefault8,
							OptionDetectPerpBeamAsSupport = valueOrDefault9,
							OptionUseFoundationForTagAndMcn = optionUseFoundationForTagAndMcn,
							OptionSkipRebarSetStirrup = valueOrDefault10,
							McnTemplateName = mcnTemplateName,
							McnTagOffset = result9,
							McnTagHeight = result10,
							McnTagPadding = result11,
							McnMaxDeviation = result12,
							McnRebarOffsetFactor = result13,
							McnOuterTagGap = result14,
							McnDimTagOffset = result15,
							McnOuterTagSpacing = result16,
							McnCreateDim = valueOrDefault11,
							McnCreateMainTag = valueOrDefault12,
							McnCreateStirrupTag = valueOrDefault13,
							McnCreateSideTag = valueOrDefault14,
							McnCreateSpot = valueOrDefault15,
							McnCreateBreakLine = valueOrDefault16,
							McnMainTagTypeId = mcnMainTagTypeId,
							McnSingleRebarTagTypeId = mcnSingleRebarTagTypeId,
							McnStirrupRightTagTypeId = mcnStirrupRightTagTypeId,
							McnStirrupLeftTagTypeId = mcnStirrupLeftTagTypeId,
							McnMultiRebarTagTypeId = mcnMultiRebarTagTypeId,
							McnDimTypeId = mcnDimTypeId,
							McnSpotTypeId = mcnSpotTypeId,
							McnBreakLineTypeId = mcnBreakLineTypeId
						};
						object obj15;
						if (oMk7L63wFsS71DHykJ1F3 != null)
						{
							obj15 = oMk7L63wFsS71DHykJ1F3.Id;
							if (obj15 != null)
							{
								goto IL_0b82;
							}
						}
						else
						{
							obj15 = null;
						}
						obj15 = ElementId.InvalidElementId;
						goto IL_0b82;
						IL_0bde:
						object obj16;
						beamPresentation2DGenerator.McnViewTemplatePxId = (ElementId)obj16;
						object obj17;
						if (oMk7L63wFsS71DHykJ1F8 == null)
						{
							obj17 = null;
						}
						else
						{
							obj17 = oMk7L63wFsS71DHykJ1F8.Id;
							if (obj17 != null)
							{
								goto IL_0bf2;
							}
						}
						obj17 = ElementId.InvalidElementId;
						goto IL_0bf2;
						IL_0bb0:
						object obj18;
						beamPresentation2DGenerator.McnDetailViewTypePxId = (ElementId)obj18;
						object obj19;
						if (oMk7L63wFsS71DHykJ1F6 != null)
						{
							obj19 = oMk7L63wFsS71DHykJ1F6.Id;
							if (obj19 != null)
							{
								goto IL_0bca;
							}
						}
						else
						{
							obj19 = null;
						}
						obj19 = ElementId.InvalidElementId;
						goto IL_0bca;
						IL_0b82:
						beamPresentation2DGenerator.McdViewTemplatePxId = (ElementId)obj15;
						object obj20;
						if (oMk7L63wFsS71DHykJ1F4 == null)
						{
							obj20 = null;
						}
						else
						{
							obj20 = oMk7L63wFsS71DHykJ1F4.Id;
							if (obj20 != null)
							{
								goto IL_0b96;
							}
						}
						obj20 = ElementId.InvalidElementId;
						goto IL_0b96;
						IL_0bca:
						beamPresentation2DGenerator.McnDetailViewTypePyId = (ElementId)obj19;
						if (oMk7L63wFsS71DHykJ1F7 == null)
						{
							obj16 = null;
						}
						else
						{
							obj16 = oMk7L63wFsS71DHykJ1F7.Id;
							if (obj16 != null)
							{
								goto IL_0bde;
							}
						}
						obj16 = ElementId.InvalidElementId;
						goto IL_0bde;
						IL_0b96:
						beamPresentation2DGenerator.McdViewTemplatePyId = (ElementId)obj20;
						if (oMk7L63wFsS71DHykJ1F5 != null)
						{
							obj18 = oMk7L63wFsS71DHykJ1F5.Id;
							if (obj18 != null)
							{
								goto IL_0bb0;
							}
						}
						else
						{
							obj18 = null;
						}
						obj18 = ElementId.InvalidElementId;
						goto IL_0bb0;
						IL_0bf2:
						beamPresentation2DGenerator.McnViewTemplatePyId = (ElementId)obj17;
						beamPresentation2DGenerator.McdViewportTypeId = ((oMk7L63wFsS71DHykJ1F == null) ? ElementId.InvalidElementId : oMk7L63wFsS71DHykJ1F.Id);
						beamPresentation2DGenerator.McnViewportTypeId = ((oMk7L63wFsS71DHykJ1F2 == null) ? ElementId.InvalidElementId : oMk7L63wFsS71DHykJ1F2.Id);
						if (!beamPresentation2DGenerator.lOxU2kq3l2e())
						{
							item.Status = "Lỗi";
							continue;
						}
						item.Status = "Hoàn thành";
						num++;
					}
					catch (Exception ex)
					{
						item.Status = "Lỗi: " + ex.Message;
					}
				}
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", $"Hoan tat trinh bay 2D. Thanh cong: {num}/{list.Count} view.");
				if (num > 0)
				{
					DialogResult = true;
					Close();
				}
			}
			else
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Vui lòng chọn đủ Detail View Type MCN cho cả PX và PY!");
			}
			return;
			IL_0383:
			dimensionTypeId = (ElementId)obj8;
			OMk7L63wFsS71DHykJ1F obj21 = ((Selector)CbSpotElevationTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj22;
			if (obj21 == null)
			{
				obj22 = null;
			}
			else
			{
				obj22 = obj21.Id;
				if (obj22 != null)
				{
					goto IL_03a3;
				}
			}
			obj22 = ElementId.InvalidElementId;
			goto IL_03a3;
			IL_03a3:
			spotElevationTypeId = (ElementId)obj22;
			OMk7L63wFsS71DHykJ1F obj23 = ((Selector)CbMcnMainTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj24;
			if (obj23 == null)
			{
				obj24 = null;
			}
			else
			{
				obj24 = obj23.Id;
				if (obj24 != null)
				{
					goto IL_03c3;
				}
			}
			obj24 = ElementId.InvalidElementId;
			goto IL_03c3;
			IL_0446:
			object obj25;
			mcnMultiRebarTagTypeId = (ElementId)obj25;
			OMk7L63wFsS71DHykJ1F obj26 = ((Selector)CbMcnDimType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj27;
			if (obj26 == null)
			{
				obj27 = null;
			}
			else
			{
				obj27 = obj26.Id;
				if (obj27 != null)
				{
					goto IL_0466;
				}
			}
			obj27 = ElementId.InvalidElementId;
			goto IL_0466;
			IL_0466:
			mcnDimTypeId = (ElementId)obj27;
			OMk7L63wFsS71DHykJ1F obj28 = ((Selector)CbMcnSpotType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			if (obj28 == null)
			{
				obj11 = null;
			}
			else
			{
				obj11 = obj28.Id;
				if (obj11 != null)
				{
					goto IL_0486;
				}
			}
			obj11 = ElementId.InvalidElementId;
			goto IL_0486;
			IL_03c3:
			mcnMainTagTypeId = (ElementId)obj24;
			OMk7L63wFsS71DHykJ1F obj29 = ((Selector)CbMcnSingleRebarTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			object obj30;
			if (obj29 == null)
			{
				obj30 = null;
			}
			else
			{
				obj30 = obj29.Id;
				if (obj30 != null)
				{
					goto IL_03e3;
				}
			}
			obj30 = ElementId.InvalidElementId;
			goto IL_03e3;
			IL_0426:
			mcnStirrupLeftTagTypeId = (ElementId)obj5;
			OMk7L63wFsS71DHykJ1F obj31 = ((Selector)CbMcnMultiRebarTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			if (obj31 == null)
			{
				obj25 = null;
			}
			else
			{
				obj25 = obj31.Id;
				if (obj25 != null)
				{
					goto IL_0446;
				}
			}
			obj25 = ElementId.InvalidElementId;
			goto IL_0446;
			IL_03e3:
			mcnSingleRebarTagTypeId = (ElementId)obj30;
			OMk7L63wFsS71DHykJ1F obj32 = ((Selector)CbMcnStirrupRightTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
			if (obj32 != null)
			{
				obj3 = obj32.Id;
				if (obj3 != null)
				{
					goto IL_0406;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = ElementId.InvalidElementId;
			goto IL_0406;
			IL_033d:
			longitudinalTagLeftTypeId = (ElementId)obj10;
			OMk7L63wFsS71DHykJ1F obj33 = ((Selector)CbLongTagRightTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
			if (obj33 == null)
			{
				obj6 = null;
			}
			else
			{
				obj6 = obj33.Id;
				if (obj6 != null)
				{
					goto IL_035d;
				}
			}
			obj6 = ElementId.InvalidElementId;
			goto IL_035d;
		}
		catch (Exception ex2)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural - Error", "Co loi xay ra khi thuc thi: " + ex2.Message + "\n" + ex2.StackTrace);
		}
	}

	private void s9vshjIdiig(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			string text = ((Selector)CbAutoMcnTemplates).SelectedItem as string;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoMcnDam");
			string path2 = Path.Combine(path, text + ".json");
			if (!File.Exists(path2) && text.Equals("Default", StringComparison.OrdinalIgnoreCase))
			{
				path2 = Path.Combine(path, "settings.json");
			}
			if (!File.Exists(path2))
			{
				return;
			}
			string string_ = File.ReadAllText(path2);
			AutoMcnDamViewModel.ConfigData PMO3QCDOJ9N = JsonSerializerHelper.cGBnYC0I6N9<AutoMcnDamViewModel.ConfigData>(string_);
			if (PMO3QCDOJ9N == null)
			{
				return;
			}
			TxtMcnTagOffset.Text = (PMO3QCDOJ9N.TagOffsetMM ?? 300.0).ToString();
			TxtMcnTagHeight.Text = (PMO3QCDOJ9N.TagHeightMM ?? 7.0).ToString();
			TxtMcnTagPadding.Text = (PMO3QCDOJ9N.TagPaddingMM ?? 0.5).ToString();
			TxtMcnMaxDeviation.Text = (PMO3QCDOJ9N.MaxDeviationMM ?? 12.0).ToString();
			TxtMcnRebarOffsetFactor.Text = (PMO3QCDOJ9N.RebarOffsetFactor ?? 2.0).ToString();
			TxtMcnOuterTagGap.Text = (PMO3QCDOJ9N.OuterTagGapMM ?? 100.0).ToString();
			TxtMcnDimTagOffset.Text = (PMO3QCDOJ9N.DimTagOffsetMM ?? 6.0).ToString();
			TxtMcnOuterTagSpacing.Text = (PMO3QCDOJ9N.OuterTagSpacingMM ?? 4.0).ToString();
			((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateDim).IsChecked = PMO3QCDOJ9N.IsCreateDim;
			((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateMainTag).IsChecked = PMO3QCDOJ9N.IsCreateMainTag;
			((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateStirrupTag).IsChecked = PMO3QCDOJ9N.IsCreateStirrupTag;
			((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSideTag).IsChecked = PMO3QCDOJ9N.IsCreateSideTag;
			((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSpot).IsChecked = PMO3QCDOJ9N.IsCreateSpotElevation;
			((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateBreakLine).IsChecked = PMO3QCDOJ9N.IsCreateBreakLine;
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedTagTypeName) && ((ItemsControl)CbMcnMainTagType).ItemsSource != null)
			{
				((Selector)CbMcnMainTagType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnMainTagType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedTagTypeName);
			}
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedSingleRebarTagTypeName) && ((ItemsControl)CbMcnSingleRebarTagType).ItemsSource != null)
			{
				((Selector)CbMcnSingleRebarTagType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnSingleRebarTagType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedSingleRebarTagTypeName);
			}
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedStirrupTagTypeName) && ((ItemsControl)CbMcnStirrupRightTagType).ItemsSource != null)
			{
				((Selector)CbMcnStirrupRightTagType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnStirrupRightTagType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedStirrupTagTypeName);
			}
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedLeftStirrupTagTypeName) && ((ItemsControl)CbMcnStirrupLeftTagType).ItemsSource != null)
			{
				((Selector)CbMcnStirrupLeftTagType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnStirrupLeftTagType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedLeftStirrupTagTypeName);
			}
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedMultiRebarTagTypeName) && ((ItemsControl)CbMcnMultiRebarTagType).ItemsSource != null)
			{
				((Selector)CbMcnMultiRebarTagType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnMultiRebarTagType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedMultiRebarTagTypeName);
			}
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedDimensionTypeName) && ((ItemsControl)CbMcnDimType).ItemsSource != null)
			{
				((Selector)CbMcnDimType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnDimType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedDimensionTypeName);
			}
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedSpotElevationTypeName) && ((ItemsControl)CbMcnSpotType).ItemsSource != null)
			{
				((Selector)CbMcnSpotType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnSpotType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedSpotElevationTypeName);
			}
			if (!string.IsNullOrEmpty(PMO3QCDOJ9N.SelectedBreakLineTypeName) && ((ItemsControl)CbMcnBreakLineType).ItemsSource != null)
			{
				((Selector)CbMcnBreakLineType).SelectedItem = ((List<OMk7L63wFsS71DHykJ1F>)((ItemsControl)CbMcnBreakLineType).ItemsSource).FirstOrDefault((OMk7L63wFsS71DHykJ1F x) => x.Name == PMO3QCDOJ9N.SelectedBreakLineTypeName);
			}
		}
		catch
		{
		}
	}

	private void h6jshNnPTZu(object sender, RoutedEventArgs e)
	{
		if (HcLshOw2Nn0)
		{
			FxSshbh64Hi();
		}
	}

	private void rQTshcYey4N(object sender, RoutedEventArgs e)
	{
		foreach (BeamPresentationViewItem viewItem in ViewItems)
		{
			viewItem.IsSelected = true;
		}
	}

	private void hxmshTUYdsG(object sender, RoutedEventArgs e)
	{
		foreach (BeamPresentationViewItem viewItem in ViewItems)
		{
			viewItem.IsSelected = false;
		}
	}

	private void shPsh3jQX6y()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		DispatcherFrame val = new DispatcherFrame();
		Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
		DispatcherOperationCallback val2 = _003C_003Ec._003C_003E9__34_0;
		if (val2 == null)
		{
			DispatcherOperationCallback val3 = (object f) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				((DispatcherFrame)f).Continue = false;
				return (object)null;
			};
			_003C_003Ec._003C_003E9__34_0 = val3;
			val2 = val3;
		}
		currentDispatcher.BeginInvoke((DispatcherPriority)4, (Delegate)(object)val2, (object)val);
		Dispatcher.PushFrame(val);
	}

	private bool SSUshZcqRNn(Autodesk.Revit.DB.View view_0)
	{
		if (view_0 != null && !view_0.IsTemplate)
		{
			if (view_0.ViewType == ViewType.Section || view_0.ViewType == ViewType.Elevation)
			{
				return true;
			}
			return view_0.ViewType == ViewType.DraftingView;
		}
		return false;
	}

	private string VlHshPGI9h4(Autodesk.Revit.DB.View view_0)
	{
		if (view_0 == null)
		{
			return "N/A";
		}
		try
		{
			List<Viewport> list = (from Viewport vp in new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(Viewport))
				where vp.ViewId == view_0.Id
				select vp).ToList();
			if (list.Count > 0 && zMTshuLleNG.GetElement(list[0].OwnerViewId) is ViewSheet viewSheet)
			{
				return viewSheet.SheetNumber + " - " + viewSheet.Name;
			}
		}
		catch
		{
		}
		return "Project Browser";
	}

	private List<Autodesk.Revit.DB.View> lhWshRDK7ix()
	{
		List<Autodesk.Revit.DB.View> list = new List<Autodesk.Revit.DB.View>();
		foreach (ElementId elementId in KCmsh5IPywq.ActiveUIDocument.Selection.GetElementIds())
		{
			Element element = zMTshuLleNG.GetElement(elementId);
			if (!(element is Autodesk.Revit.DB.View view))
			{
				if (element is Viewport viewport && zMTshuLleNG.GetElement(viewport.ViewId) is Autodesk.Revit.DB.View view2 && SSUshZcqRNn(view2))
				{
					list.Add(view2);
				}
			}
			else if (SSUshZcqRNn(view))
			{
				list.Add(view);
			}
		}
		return list;
	}

	private List<Autodesk.Revit.DB.View> C53shJN8vAt(ViewSheet viewSheet_0)
	{
		List<Autodesk.Revit.DB.View> list = new List<Autodesk.Revit.DB.View>();
		if (viewSheet_0 != null)
		{
			foreach (ElementId allViewport in viewSheet_0.GetAllViewports())
			{
				if (zMTshuLleNG.GetElement(allViewport) is Viewport viewport && zMTshuLleNG.GetElement(viewport.ViewId) is Autodesk.Revit.DB.View view && SSUshZcqRNn(view))
				{
					list.Add(view);
				}
			}
			return list;
		}
		return list;
	}

	private List<ViewSheet> R2fshDJXMXA()
	{
		List<ViewSheet> list = new List<ViewSheet>();
		foreach (UIView openUIView in KCmsh5IPywq.ActiveUIDocument.GetOpenUIViews())
		{
			if (zMTshuLleNG.GetElement(openUIView.ViewId) as Autodesk.Revit.DB.View is ViewSheet item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void FxSshbh64Hi()
	{
		try
		{
			ViewItems.Clear();
			Autodesk.Revit.DB.View activeView = KCmsh5IPywq.ActiveUIDocument.ActiveView;
			if (((System.Windows.Controls.Primitives.ToggleButton)RbActiveView).IsChecked == true)
			{
				if (SSUshZcqRNn(activeView))
				{
					ViewItems.Add(new BeamPresentationViewItem
					{
						View = activeView,
						ViewName = activeView.Name,
						SheetName = VlHshPGI9h4(activeView),
						Status = "Sẵn sàng"
					});
				}
				return;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)RbSelectedViews).IsChecked == true)
			{
				foreach (Autodesk.Revit.DB.View item in lhWshRDK7ix())
				{
					ViewItems.Add(new BeamPresentationViewItem
					{
						View = item,
						ViewName = item.Name,
						SheetName = VlHshPGI9h4(item),
						Status = "Sẵn sàng"
					});
				}
				return;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)RbActiveSheetViews).IsChecked != true)
			{
				return;
			}
			if (activeView is ViewSheet viewSheet)
			{
				{
					foreach (Autodesk.Revit.DB.View item2 in C53shJN8vAt(viewSheet))
					{
						ViewItems.Add(new BeamPresentationViewItem
						{
							View = item2,
							ViewName = item2.Name,
							SheetName = viewSheet.SheetNumber + " - " + viewSheet.Name,
							Status = "Sẵn sàng"
						});
					}
					return;
				}
			}
			string text = VlHshPGI9h4(activeView);
			if (!(text != "Project Browser") || !(text != "N/A"))
			{
				return;
			}
			string byi3QMOvfxU = text.Split('-')[0].Trim();
			ViewSheet viewSheet2 = new FilteredElementCollector(zMTshuLleNG).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) => s.SheetNumber == byi3QMOvfxU);
			if (viewSheet2 == null)
			{
				return;
			}
			foreach (Autodesk.Revit.DB.View item3 in C53shJN8vAt(viewSheet2))
			{
				ViewItems.Add(new BeamPresentationViewItem
				{
					View = item3,
					ViewName = item3.Name,
					SheetName = viewSheet2.SheetNumber + " - " + viewSheet2.Name,
					Status = "Sẵn sàng"
				});
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural - Error", "Loi khi tai danh sach view: " + ex.Message);
		}
	}

	private List<FamilyInstance> qsXshvTE3bc(Autodesk.Revit.DB.View view_0)
	{
		List<FamilyInstance> result = new List<FamilyInstance>();
		try
		{
			BoundingBoxXYZ cropBox = view_0.CropBox;
			if (cropBox == null || !view_0.CropBoxActive)
			{
				return new FilteredElementCollector(zMTshuLleNG, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
					.ToList();
			}
			Transform inverse = cropBox.Transform.Inverse;
			double y = cropBox.Min.Y;
			double y2 = cropBox.Max.Y;
			double num = (y + y2) / 2.0;
			double LkJ3Q9rTbk7 = 0.0032808398950131233;
			List<FamilyInstance> list = new FilteredElementCollector(zMTshuLleNG, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
				.ToList();
			List<gshY0T3waK3eJZdRmgPJ> list2 = new List<gshY0T3waK3eJZdRmgPJ>();
			foreach (FamilyInstance item in list)
			{
				if (!(item.Location is LocationCurve locationCurve))
				{
					continue;
				}
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
				XYZ xYZ = inverse.OfPoint(endPoint);
				XYZ xYZ2 = inverse.OfPoint(endPoint2);
				double x = xYZ.X;
				double x2 = xYZ2.X;
				double num2 = Math.Min(x, x2);
				double num3 = Math.Max(x, x2);
				double num4 = num3 - num2;
				if (num4 < 500.0 * LkJ3Q9rTbk7)
				{
					continue;
				}
				double num5 = (xYZ.Z + xYZ2.Z) / 2.0;
				double num6 = GetBeamWidth(item) / 2.0 + 300.0 * LkJ3Q9rTbk7;
				if (Math.Abs(num5) > num6)
				{
					continue;
				}
				double num7 = (xYZ.Y + xYZ2.Y) / 2.0;
				if (num7 < y - 800.0 * LkJ3Q9rTbk7 || num7 > y2 + 800.0 * LkJ3Q9rTbk7)
				{
					continue;
				}
				int num8 = 0;
				RebarHostData rebarHostData = RebarHostData.GetRebarHostData(item);
				if (rebarHostData != null)
				{
					IList<Rebar> rebarsInHost = rebarHostData.GetRebarsInHost();
					if (rebarsInHost != null)
					{
						num8 = rebarsInHost.Count;
					}
				}
				double score = (double)num8 * 100.0 + num4 - Math.Abs(num5) * 10.0 - Math.Abs(num7 - num) * 2.0;
				list2.Add(new gshY0T3waK3eJZdRmgPJ
				{
					Beam = item,
					MinU = num2,
					MaxU = num3,
					CenterV = num7,
					W = num5,
					Score = score
				});
			}
			if (list2.Count > 0)
			{
				list2 = list2.OrderByDescending((gshY0T3waK3eJZdRmgPJ gshY0T3waK3eJZdRmgPJ3) => gshY0T3waK3eJZdRmgPJ3.Score).ToList();
				gshY0T3waK3eJZdRmgPJ gshY0T3waK3eJZdRmgPJ2 = list2[0];
				List<gshY0T3waK3eJZdRmgPJ> list3 = new List<gshY0T3waK3eJZdRmgPJ> { gshY0T3waK3eJZdRmgPJ2 };
				for (int num9 = 1; num9 < list2.Count; num9++)
				{
					gshY0T3waK3eJZdRmgPJ c = list2[num9];
					double num10 = Math.Abs(c.W - gshY0T3waK3eJZdRmgPJ2.W);
					double num11 = Math.Abs(c.CenterV - gshY0T3waK3eJZdRmgPJ2.CenterV);
					bool flag = list3.Any((gshY0T3waK3eJZdRmgPJ existing) => Math.Min(c.MaxU, existing.MaxU) - Math.Max(c.MinU, existing.MinU) > 300.0 * LkJ3Q9rTbk7);
					if (!(num10 >= 100.0 * LkJ3Q9rTbk7) && num11 < 300.0 * LkJ3Q9rTbk7 && !flag)
					{
						list3.Add(c);
					}
				}
				result = (from gshY0T3waK3eJZdRmgPJ3 in list3
					orderby gshY0T3waK3eJZdRmgPJ3.MinU
					select gshY0T3waK3eJZdRmgPJ3.Beam).ToList();
			}
		}
		catch
		{
		}
		return result;
	}

	private static double GetBeamWidth(object beam)
	{
		FamilySymbol symbol = ((FamilyInstance)beam).Symbol;
		Parameter parameter = ((Element)symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
		if (parameter == null || !parameter.HasValue)
		{
			string[] array = new string[5] { "b", "Width", "B", "Chieu rong", "Chiều rộng" };
			int num = 0;
			Parameter parameter2;
			while (true)
			{
				if (num < array.Length)
				{
					string name = array[num];
					parameter2 = symbol.LookupParameter(name);
					if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
					{
						break;
					}
					Parameter parameter3 = ((Element)beam).LookupParameter(name);
					if (parameter3 == null || !parameter3.HasValue || parameter3.StorageType != StorageType.Double)
					{
						num++;
						continue;
					}
					return parameter3.AsDouble();
				}
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)beam).get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
						double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
						return Math.Min(val, val2);
					}
				}
				catch
				{
				}
				return 0.9842519685039369;
			}
			return parameter2.AsDouble();
		}
		return parameter.AsDouble();
	}

	private BeamPresentation2DSettings yYSshBheSUv()
	{
		if (!double.TryParse(TxtCutLength.Text, out var result) || !(result > 0.0))
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Chieu dai net xien ngat thep phai la so duong!");
			return null;
		}
		if (!double.TryParse(TxtModelGap.Text, out var result2) || result2 <= 0.0)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang ho mep dam phai la so duong!");
			return null;
		}
		if (!double.TryParse(TxtModelTextHeight.Text, out var result3) || !(result3 > 0.0))
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach giua cac lop Tag thep phai la so duong!");
			return null;
		}
		double result9;
		double result10;
		double result11;
		double result12;
		double result13;
		double result14;
		double result15;
		double result16;
		string lineStyleName;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F2;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F3;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F4;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F5;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F6;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F7;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F8;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F9;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F10;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F11;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F12;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F13;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F14;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F15;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F17;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F18;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F19;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F20;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F21;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F22;
		OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F23;
		string mcdNamingRule;
		bool valueOrDefault;
		bool valueOrDefault2;
		bool valueOrDefault3;
		bool valueOrDefault4;
		bool valueOrDefault5;
		bool valueOrDefault6;
		bool valueOrDefault7;
		bool valueOrDefault8;
		bool valueOrDefault9;
		bool valueOrDefault10;
		bool useFoundationForTagAndMcn;
		string mcnTemplateName;
		bool valueOrDefault11;
		bool valueOrDefault12;
		bool valueOrDefault13;
		bool valueOrDefault14;
		bool valueOrDefault15;
		bool valueOrDefault16;
		BeamPresentation2DSettings beamPresentation2DSettings;
		object obj;
		if (double.TryParse(TxtModelDimGap.Text, out var result4) && !(result4 <= 0.0))
		{
			if (!double.TryParse(TxtModelDimOffset.Text, out var result5) || !(result5 > 0.0))
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach dim toi tag phai la so duong!");
				return null;
			}
			if (double.TryParse(TxtSectionOffset.Text, out var result6) && result6 >= 0.0)
			{
				if (double.TryParse(TxtTagOffset.Text, out var result7) && !(result7 < 0.0))
				{
					if (!double.TryParse(TxtTagElbowLength.Text, out var result8) || !(result8 >= 0.0))
					{
						Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Do dai khuyu tag phai la so thuc khong am!");
						return null;
					}
					if (double.TryParse(TxtMcnTagOffset.Text, out result9) && result9 >= 0.0)
					{
						if (!double.TryParse(TxtMcnTagHeight.Text, out result10) || result10 < 0.0)
						{
							Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Cao do Tag cach dam phai la so thuc khong am!");
							return null;
						}
						if (double.TryParse(TxtMcnTagPadding.Text, out result11) && !(result11 < 0.0))
						{
							if (double.TryParse(TxtMcnMaxDeviation.Text, out result12) && result12 >= 0.0)
							{
								if (!double.TryParse(TxtMcnRebarOffsetFactor.Text, out result13) || !(result13 >= 0.0))
								{
									Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "He so offset thep phai la so thuc khong am!");
									return null;
								}
								if (!double.TryParse(TxtMcnOuterTagGap.Text, out result14) || !(result14 >= 0.0))
								{
									Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Tag bien cach dam phai la so thuc khong am!");
									return null;
								}
								if (double.TryParse(TxtMcnDimTagOffset.Text, out result15) && result15 >= 0.0)
								{
									if (!double.TryParse(TxtMcnOuterTagSpacing.Text, out result16) || result16 < 0.0)
									{
										Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach giua cac hang Tag phai la so thuc khong am!");
										return null;
									}
									if (!(((Selector)CbScale).SelectedItem is ComboBoxItem comboBoxItem) || !int.TryParse(comboBoxItem.Content.ToString(), out var result17))
									{
										result17 = 25;
									}
									lineStyleName = (((Selector)CbLineStyles).SelectedItem as string) ?? "Thép dọc";
									oMk7L63wFsS71DHykJ1F = ((Selector)CbStirrupTagTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F2 = ((Selector)CbLongTagLeftTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F3 = ((Selector)CbLongTagRightTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F4 = ((Selector)CbDimTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F5 = ((Selector)CbSpotElevationTypes).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F6 = ((Selector)CbMcnMainTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F7 = ((Selector)CbMcnSingleRebarTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F8 = ((Selector)CbMcnStirrupRightTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F9 = ((Selector)CbMcnStirrupLeftTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F10 = ((Selector)CbMcnMultiRebarTagType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F11 = ((Selector)CbMcnDimType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F12 = ((Selector)CbMcnSpotType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F13 = ((Selector)CbMcnBreakLineType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F14 = ((Selector)CbMcdViewportType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F15 = ((Selector)CbMcnViewportType).SelectedItem as OMk7L63wFsS71DHykJ1F;
									OMk7L63wFsS71DHykJ1F oMk7L63wFsS71DHykJ1F16 = ((Selector)CbMcdViewTypePx).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F17 = ((Selector)CbMcdViewTypePy).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F18 = ((Selector)CbMcdViewTemplatePx).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F19 = ((Selector)CbMcdViewTemplatePy).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F20 = ((Selector)CbMcnDetailViewTypePx).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F21 = ((Selector)CbMcnDetailViewTypePy).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F22 = ((Selector)CbMcnViewTemplatePx).SelectedItem as OMk7L63wFsS71DHykJ1F;
									oMk7L63wFsS71DHykJ1F23 = ((Selector)CbMcnViewTemplatePy).SelectedItem as OMk7L63wFsS71DHykJ1F;
									mcdNamingRule = ((!string.IsNullOrWhiteSpace(TxtMcdNamingRule?.Text)) ? TxtMcdNamingRule.Text.Trim() : "CHI TIẾT DẦM {Mark}");
									valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)ChkDrawCuts).IsChecked == true;
									valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)ChkTagLongitudinal).IsChecked == true;
									valueOrDefault3 = ((System.Windows.Controls.Primitives.ToggleButton)ChkTagStirrup).IsChecked == true;
									valueOrDefault4 = ((System.Windows.Controls.Primitives.ToggleButton)ChkDrawDims).IsChecked == true;
									valueOrDefault5 = ((System.Windows.Controls.Primitives.ToggleButton)ChkAutoSection).IsChecked == true;
									valueOrDefault6 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnAddToSheet).IsChecked == true;
									valueOrDefault7 = ((System.Windows.Controls.Primitives.ToggleButton)ChkClear2D).IsChecked == true;
									valueOrDefault8 = ((System.Windows.Controls.Primitives.ToggleButton)ChkTagElevation).IsChecked == true;
									valueOrDefault9 = ((System.Windows.Controls.Primitives.ToggleButton)ChkDetectPerpBeamAsSupport).IsChecked == true;
									valueOrDefault10 = ((System.Windows.Controls.Primitives.ToggleButton)ChkSkipRebarSetStirrup).IsChecked == true;
									useFoundationForTagAndMcn = ChkUseFoundationForTagMcn != null && ((System.Windows.Controls.Primitives.ToggleButton)ChkUseFoundationForTagMcn).IsChecked == true;
									mcnTemplateName = (((Selector)CbAutoMcnTemplates).SelectedItem as string) ?? "Default";
									valueOrDefault11 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateDim).IsChecked == true;
									valueOrDefault12 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateMainTag).IsChecked == true;
									valueOrDefault13 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateStirrupTag).IsChecked == true;
									valueOrDefault14 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSideTag).IsChecked == true;
									valueOrDefault15 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSpot).IsChecked == true;
									valueOrDefault16 = ((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateBreakLine).IsChecked == true;
									beamPresentation2DSettings = new BeamPresentation2DSettings
									{
										Scale = result17,
										CutLength = result,
										ModelGap = result2,
										ModelTextHeight = result3,
										ModelDimGap = result4,
										ModelDimOffset = result5,
										SectionOffset = result6,
										TagOffset = result7,
										TagElbowLength = result8
									};
									if (oMk7L63wFsS71DHykJ1F16 == null)
									{
										obj = null;
									}
									else
									{
										obj = oMk7L63wFsS71DHykJ1F16.Name;
										if (obj != null)
										{
											goto IL_0336;
										}
									}
									obj = "";
									goto IL_0336;
								}
								Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Dim cach Tag thep bien phai la so thuc khong am!");
								return null;
							}
							Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Sai lech toi da phai la so thuc khong am!");
							return null;
						}
						Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Tag dem phai la so thuc khong am!");
						return null;
					}
					Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Tag cach dam phai la so thuc khong am!");
					return null;
				}
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach Tag thep chu toi mep Cot phai la so thuc khong am!");
				return null;
			}
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach MCN toi mep Cot phai la so thuc khong am!");
			return null;
		}
		Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khoang cach giua cac hang Dim phai la so duong!");
		return null;
		IL_05a4:
		object obj2;
		beamPresentation2DSettings.McnDimTypeName = (string)obj2;
		object obj3;
		if (oMk7L63wFsS71DHykJ1F12 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = oMk7L63wFsS71DHykJ1F12.Name;
			if (obj3 != null)
			{
				goto IL_05b8;
			}
		}
		obj3 = "";
		goto IL_05b8;
		IL_034a:
		object obj4;
		beamPresentation2DSettings.McdViewTypePyName = (string)obj4;
		object obj5;
		if (oMk7L63wFsS71DHykJ1F18 != null)
		{
			obj5 = oMk7L63wFsS71DHykJ1F18.Name;
			if (obj5 != null)
			{
				goto IL_0364;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "";
		goto IL_0364;
		IL_05d2:
		object obj6;
		beamPresentation2DSettings.McnBreakLineTypeName = (string)obj6;
		object obj7;
		if (oMk7L63wFsS71DHykJ1F20 != null)
		{
			obj7 = oMk7L63wFsS71DHykJ1F20.Name;
			if (obj7 != null)
			{
				goto IL_05ef;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = "";
		goto IL_05ef;
		IL_0623:
		object obj8;
		beamPresentation2DSettings.McnViewTemplatePxName = (string)obj8;
		object obj9;
		if (oMk7L63wFsS71DHykJ1F23 == null)
		{
			obj9 = null;
		}
		else
		{
			obj9 = oMk7L63wFsS71DHykJ1F23.Name;
			if (obj9 != null)
			{
				goto IL_0637;
			}
		}
		obj9 = "";
		goto IL_0637;
		IL_05b8:
		beamPresentation2DSettings.McnSpotTypeName = (string)obj3;
		if (oMk7L63wFsS71DHykJ1F13 != null)
		{
			obj6 = oMk7L63wFsS71DHykJ1F13.Name;
			if (obj6 != null)
			{
				goto IL_05d2;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "";
		goto IL_05d2;
		IL_0364:
		beamPresentation2DSettings.McdViewTemplatePxName = (string)obj5;
		object obj10;
		if (oMk7L63wFsS71DHykJ1F19 != null)
		{
			obj10 = oMk7L63wFsS71DHykJ1F19.Name;
			if (obj10 != null)
			{
				goto IL_0381;
			}
		}
		else
		{
			obj10 = null;
		}
		obj10 = "";
		goto IL_0381;
		IL_0381:
		beamPresentation2DSettings.McdViewTemplatePyName = (string)obj10;
		beamPresentation2DSettings.McdNamingRule = mcdNamingRule;
		beamPresentation2DSettings.LineStyleName = lineStyleName;
		object obj11;
		if (oMk7L63wFsS71DHykJ1F == null)
		{
			obj11 = null;
		}
		else
		{
			obj11 = oMk7L63wFsS71DHykJ1F.Name;
			if (obj11 != null)
			{
				goto IL_03a5;
			}
		}
		obj11 = "";
		goto IL_03a5;
		IL_0637:
		beamPresentation2DSettings.McnViewTemplatePyName = (string)obj9;
		object obj12;
		if (oMk7L63wFsS71DHykJ1F15 != null)
		{
			obj12 = oMk7L63wFsS71DHykJ1F15.Name;
			if (obj12 != null)
			{
				goto IL_0651;
			}
		}
		else
		{
			obj12 = null;
		}
		obj12 = "";
		goto IL_0651;
		IL_03a5:
		beamPresentation2DSettings.StirrupTagTypeName = (string)obj11;
		object obj13;
		if (oMk7L63wFsS71DHykJ1F2 == null)
		{
			obj13 = null;
		}
		else
		{
			obj13 = oMk7L63wFsS71DHykJ1F2.Name;
			if (obj13 != null)
			{
				goto IL_03b9;
			}
		}
		obj13 = "";
		goto IL_03b9;
		IL_040f:
		object obj14;
		beamPresentation2DSettings.SelectedMcdViewportTypeName = (string)obj14;
		beamPresentation2DSettings.DrawCuts = valueOrDefault;
		beamPresentation2DSettings.TagLongitudinal = valueOrDefault2;
		beamPresentation2DSettings.TagStirrup = valueOrDefault3;
		beamPresentation2DSettings.DrawDims = valueOrDefault4;
		beamPresentation2DSettings.AutoSection = valueOrDefault5;
		beamPresentation2DSettings.McnAddToSheet = valueOrDefault6;
		beamPresentation2DSettings.Clear2D = valueOrDefault7;
		beamPresentation2DSettings.TagElevation = valueOrDefault8;
		beamPresentation2DSettings.DetectPerpBeamAsSupport = valueOrDefault9;
		beamPresentation2DSettings.SkipRebarSetStirrup = valueOrDefault10;
		beamPresentation2DSettings.UseFoundationForTagAndMcn = useFoundationForTagAndMcn;
		beamPresentation2DSettings.CustomPresetFolderPath = zQDshpbbRZu ?? "";
		object cbPresetConfigs = CbPresetConfigs;
		object obj15;
		if (cbPresetConfigs == null)
		{
			obj15 = null;
		}
		else
		{
			obj15 = ((System.Windows.Controls.ComboBox)cbPresetConfigs).Text;
			if (obj15 != null)
			{
				goto IL_0493;
			}
		}
		obj15 = "";
		goto IL_0493;
		IL_0536:
		object obj16;
		beamPresentation2DSettings.McnSingleRebarTagTypeName = (string)obj16;
		object obj17;
		if (oMk7L63wFsS71DHykJ1F8 != null)
		{
			obj17 = oMk7L63wFsS71DHykJ1F8.Name;
			if (obj17 != null)
			{
				goto IL_0553;
			}
		}
		else
		{
			obj17 = null;
		}
		obj17 = "";
		goto IL_0553;
		IL_03b9:
		beamPresentation2DSettings.LongTagLeftTypeName = (string)obj13;
		object obj18;
		if (oMk7L63wFsS71DHykJ1F3 != null)
		{
			obj18 = oMk7L63wFsS71DHykJ1F3.Name;
			if (obj18 != null)
			{
				goto IL_03d3;
			}
		}
		else
		{
			obj18 = null;
		}
		obj18 = "";
		goto IL_03d3;
		IL_03d3:
		beamPresentation2DSettings.LongTagRightTypeName = (string)obj18;
		object obj19;
		if (oMk7L63wFsS71DHykJ1F4 == null)
		{
			obj19 = null;
		}
		else
		{
			obj19 = oMk7L63wFsS71DHykJ1F4.Name;
			if (obj19 != null)
			{
				goto IL_03e7;
			}
		}
		obj19 = "";
		goto IL_03e7;
		IL_0651:
		beamPresentation2DSettings.SelectedMcnViewportTypeName = (string)obj12;
		return beamPresentation2DSettings;
		IL_0553:
		beamPresentation2DSettings.McnStirrupRightTagTypeName = (string)obj17;
		object obj20;
		if (oMk7L63wFsS71DHykJ1F9 != null)
		{
			obj20 = oMk7L63wFsS71DHykJ1F9.Name;
			if (obj20 != null)
			{
				goto IL_056d;
			}
		}
		else
		{
			obj20 = null;
		}
		obj20 = "";
		goto IL_056d;
		IL_05ef:
		beamPresentation2DSettings.McnDetailViewTypePxName = (string)obj7;
		object obj21;
		if (oMk7L63wFsS71DHykJ1F21 != null)
		{
			obj21 = oMk7L63wFsS71DHykJ1F21.Name;
			if (obj21 != null)
			{
				goto IL_0609;
			}
		}
		else
		{
			obj21 = null;
		}
		obj21 = "";
		goto IL_0609;
		IL_056d:
		beamPresentation2DSettings.McnStirrupLeftTagTypeName = (string)obj20;
		object obj22;
		if (oMk7L63wFsS71DHykJ1F10 != null)
		{
			obj22 = oMk7L63wFsS71DHykJ1F10.Name;
			if (obj22 != null)
			{
				goto IL_0587;
			}
		}
		else
		{
			obj22 = null;
		}
		obj22 = "";
		goto IL_0587;
		IL_03e7:
		beamPresentation2DSettings.DimensionTypeName = (string)obj19;
		object obj23;
		if (oMk7L63wFsS71DHykJ1F5 == null)
		{
			obj23 = null;
		}
		else
		{
			obj23 = oMk7L63wFsS71DHykJ1F5.Name;
			if (obj23 != null)
			{
				goto IL_03fb;
			}
		}
		obj23 = "";
		goto IL_03fb;
		IL_0609:
		beamPresentation2DSettings.McnDetailViewTypePyName = (string)obj21;
		if (oMk7L63wFsS71DHykJ1F22 != null)
		{
			obj8 = oMk7L63wFsS71DHykJ1F22.Name;
			if (obj8 != null)
			{
				goto IL_0623;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = "";
		goto IL_0623;
		IL_03fb:
		beamPresentation2DSettings.SpotElevationTypeName = (string)obj23;
		if (oMk7L63wFsS71DHykJ1F14 == null)
		{
			obj14 = null;
		}
		else
		{
			obj14 = oMk7L63wFsS71DHykJ1F14.Name;
			if (obj14 != null)
			{
				goto IL_040f;
			}
		}
		obj14 = "";
		goto IL_040f;
		IL_0522:
		object obj24;
		beamPresentation2DSettings.McnMainTagTypeName = (string)obj24;
		if (oMk7L63wFsS71DHykJ1F7 == null)
		{
			obj16 = null;
		}
		else
		{
			obj16 = oMk7L63wFsS71DHykJ1F7.Name;
			if (obj16 != null)
			{
				goto IL_0536;
			}
		}
		obj16 = "";
		goto IL_0536;
		IL_0493:
		beamPresentation2DSettings.LastSelectedPresetName = ((string)obj15).Trim();
		beamPresentation2DSettings.McnTemplateName = mcnTemplateName;
		beamPresentation2DSettings.McnTagOffset = result9;
		beamPresentation2DSettings.McnTagHeight = result10;
		beamPresentation2DSettings.McnTagPadding = result11;
		beamPresentation2DSettings.McnMaxDeviation = result12;
		beamPresentation2DSettings.McnRebarOffsetFactor = result13;
		beamPresentation2DSettings.McnOuterTagGap = result14;
		beamPresentation2DSettings.McnDimTagOffset = result15;
		beamPresentation2DSettings.McnOuterTagSpacing = result16;
		beamPresentation2DSettings.McnCreateDim = valueOrDefault11;
		beamPresentation2DSettings.McnCreateMainTag = valueOrDefault12;
		beamPresentation2DSettings.McnCreateStirrupTag = valueOrDefault13;
		beamPresentation2DSettings.McnCreateSideTag = valueOrDefault14;
		beamPresentation2DSettings.McnCreateSpot = valueOrDefault15;
		beamPresentation2DSettings.McnCreateBreakLine = valueOrDefault16;
		if (oMk7L63wFsS71DHykJ1F6 == null)
		{
			obj24 = null;
		}
		else
		{
			obj24 = oMk7L63wFsS71DHykJ1F6.Name;
			if (obj24 != null)
			{
				goto IL_0522;
			}
		}
		obj24 = "";
		goto IL_0522;
		IL_0336:
		beamPresentation2DSettings.McdViewTypePxName = (string)obj;
		if (oMk7L63wFsS71DHykJ1F17 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = oMk7L63wFsS71DHykJ1F17.Name;
			if (obj4 != null)
			{
				goto IL_034a;
			}
		}
		obj4 = "";
		goto IL_034a;
		IL_0587:
		beamPresentation2DSettings.McnMultiRebarTagTypeName = (string)obj22;
		if (oMk7L63wFsS71DHykJ1F11 != null)
		{
			obj2 = oMk7L63wFsS71DHykJ1F11.Name;
			if (obj2 != null)
			{
				goto IL_05a4;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_05a4;
	}

	private void CrfshGK82tf(BeamPresentation2DSettings beamPresentation2DSettings_0)
	{
		if (beamPresentation2DSettings_0 == null)
		{
			return;
		}
		if (cSUshkAhWGv != null)
		{
			((Selector)CbMcdViewTypePx).SelectedItem = ((!string.IsNullOrEmpty(beamPresentation2DSettings_0.McdViewTypePxName)) ? (cSUshkAhWGv.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McdViewTypePxName) ?? nUmshhiiMKT(bool_5: true)) : nUmshhiiMKT(bool_5: true));
			((Selector)CbMcdViewTypePy).SelectedItem = ((!string.IsNullOrEmpty(beamPresentation2DSettings_0.McdViewTypePyName)) ? (cSUshkAhWGv.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McdViewTypePyName) ?? nUmshhiiMKT(bool_5: false)) : nUmshhiiMKT(bool_5: false));
		}
		if (qJRshFssoxk != null)
		{
			((Selector)CbMcdViewTemplatePx).SelectedItem = ((!string.IsNullOrEmpty(beamPresentation2DSettings_0.McdViewTemplatePxName)) ? (qJRshFssoxk.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McdViewTemplatePxName) ?? lHtshwPUG73(bool_5: true, bool_6: true)) : lHtshwPUG73(bool_5: true, bool_6: true));
			((Selector)CbMcdViewTemplatePy).SelectedItem = ((!string.IsNullOrEmpty(beamPresentation2DSettings_0.McdViewTemplatePyName)) ? (qJRshFssoxk.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McdViewTemplatePyName) ?? lHtshwPUG73(bool_5: true, bool_6: false)) : lHtshwPUG73(bool_5: true, bool_6: false));
		}
		if (TxtMcdNamingRule != null)
		{
			TxtMcdNamingRule.Text = (string.IsNullOrWhiteSpace(beamPresentation2DSettings_0.McdNamingRule) ? "CHI TIẾT DẦM {Mark}" : beamPresentation2DSettings_0.McdNamingRule);
		}
		TxtCutLength.Text = beamPresentation2DSettings_0.CutLength.ToString();
		TxtModelGap.Text = beamPresentation2DSettings_0.ModelGap.ToString();
		TxtModelTextHeight.Text = ((beamPresentation2DSettings_0.ModelTextHeight <= 0.0) ? 5.5 : beamPresentation2DSettings_0.ModelTextHeight).ToString();
		TxtModelDimGap.Text = beamPresentation2DSettings_0.ModelDimGap.ToString();
		TxtModelDimOffset.Text = beamPresentation2DSettings_0.ModelDimOffset.ToString();
		TxtSectionOffset.Text = beamPresentation2DSettings_0.SectionOffset.ToString();
		TxtTagOffset.Text = beamPresentation2DSettings_0.TagOffset.ToString();
		TxtTagElbowLength.Text = ((beamPresentation2DSettings_0.TagElbowLength <= 0.0) ? 12.0 : beamPresentation2DSettings_0.TagElbowLength).ToString();
		((System.Windows.Controls.Primitives.ToggleButton)ChkDrawCuts).IsChecked = beamPresentation2DSettings_0.DrawCuts;
		((System.Windows.Controls.Primitives.ToggleButton)ChkTagLongitudinal).IsChecked = beamPresentation2DSettings_0.TagLongitudinal;
		((System.Windows.Controls.Primitives.ToggleButton)ChkTagStirrup).IsChecked = beamPresentation2DSettings_0.TagStirrup;
		((System.Windows.Controls.Primitives.ToggleButton)ChkDrawDims).IsChecked = beamPresentation2DSettings_0.DrawDims;
		((System.Windows.Controls.Primitives.ToggleButton)ChkAutoSection).IsChecked = beamPresentation2DSettings_0.AutoSection;
		((System.Windows.Controls.Primitives.ToggleButton)ChkMcnAddToSheet).IsChecked = beamPresentation2DSettings_0.McnAddToSheet;
		((System.Windows.Controls.Primitives.ToggleButton)ChkClear2D).IsChecked = beamPresentation2DSettings_0.Clear2D;
		((System.Windows.Controls.Primitives.ToggleButton)ChkTagElevation).IsChecked = beamPresentation2DSettings_0.TagElevation;
		((System.Windows.Controls.Primitives.ToggleButton)ChkDetectPerpBeamAsSupport).IsChecked = beamPresentation2DSettings_0.DetectPerpBeamAsSupport;
		((System.Windows.Controls.Primitives.ToggleButton)ChkSkipRebarSetStirrup).IsChecked = beamPresentation2DSettings_0.SkipRebarSetStirrup;
		if (ChkUseFoundationForTagMcn != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkUseFoundationForTagMcn).IsChecked = beamPresentation2DSettings_0.UseFoundationForTagAndMcn;
			uLush8vNqpM();
		}
		if (CbScale != null && beamPresentation2DSettings_0.Scale > 0)
		{
			foreach (object item in (IEnumerable)((ItemsControl)CbScale).Items)
			{
				if (item is ComboBoxItem { Content: var content } comboBoxItem && int.TryParse(content?.ToString(), out var result) && result == beamPresentation2DSettings_0.Scale)
				{
					((Selector)CbScale).SelectedItem = comboBoxItem;
					break;
				}
			}
		}
		if (yagshqBMBaN == null || string.IsNullOrEmpty(beamPresentation2DSettings_0.LineStyleName))
		{
			if (yagshqBMBaN != null)
			{
				((Selector)CbLineStyles).SelectedItem = YTBshdWDSrj;
			}
		}
		else
		{
			((Selector)CbLineStyles).SelectedItem = yagshqBMBaN.FirstOrDefault((string s) => s == beamPresentation2DSettings_0.LineStyleName);
		}
		if (V8jshgq1VsH != null)
		{
			if (!string.IsNullOrEmpty(beamPresentation2DSettings_0.StirrupTagTypeName))
			{
				((Selector)CbStirrupTagTypes).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.StirrupTagTypeName) ?? V8jshgq1VsH.FirstOrDefault();
			}
			else
			{
				((Selector)CbStirrupTagTypes).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("DK&KC_MID") || i.Name.Contains("KC")) ?? V8jshgq1VsH.FirstOrDefault();
			}
			if (!string.IsNullOrEmpty(beamPresentation2DSettings_0.LongTagLeftTypeName))
			{
				((Selector)CbLongTagLeftTypes).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.LongTagLeftTypeName) ?? V8jshgq1VsH.FirstOrDefault();
			}
			else
			{
				((Selector)CbLongTagLeftTypes).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) =>
				{
					if (i.Name.Contains("A3_T_RT_SL&DK_BOT"))
					{
						return true;
					}
					return i.Name.Contains("SL&DK_BOT") && i.Name.Contains("T_");
				}) ?? V8jshgq1VsH.FirstOrDefault();
			}
			if (string.IsNullOrEmpty(beamPresentation2DSettings_0.LongTagRightTypeName))
			{
				((Selector)CbLongTagRightTypes).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("A3_P_RT_SL&DK_BOT") || (i.Name.Contains("SL&DK_BOT") && i.Name.Contains("P_"))) ?? V8jshgq1VsH.FirstOrDefault();
			}
			else
			{
				((Selector)CbLongTagRightTypes).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.LongTagRightTypeName) ?? V8jshgq1VsH.FirstOrDefault();
			}
		}
		if (YDQsha3cftV != null)
		{
			if (string.IsNullOrEmpty(beamPresentation2DSettings_0.DimensionTypeName))
			{
				((Selector)CbDimTypes).SelectedItem = YDQsha3cftV.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("390634") || i.Name.Contains("Linear") || i.Name.Contains("Dim")) ?? YDQsha3cftV.FirstOrDefault();
			}
			else
			{
				((Selector)CbDimTypes).SelectedItem = YDQsha3cftV.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.DimensionTypeName) ?? YDQsha3cftV.FirstOrDefault();
			}
		}
		if (xLAshKiJSXx != null)
		{
			if (string.IsNullOrEmpty(beamPresentation2DSettings_0.SpotElevationTypeName))
			{
				((Selector)CbSpotElevationTypes).SelectedItem = xLAshKiJSXx.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Contains("Cao độ mặt đứng") || i.Name.Contains("Spot") || i.Name.Contains("Cao do")) ?? xLAshKiJSXx.FirstOrDefault();
			}
			else
			{
				((Selector)CbSpotElevationTypes).SelectedItem = xLAshKiJSXx.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.SpotElevationTypeName) ?? xLAshKiJSXx.FirstOrDefault();
			}
		}
		if (o94shoLNyen != null)
		{
			((Selector)CbMcdViewportType).SelectedItem = o94shoLNyen.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.SelectedMcdViewportTypeName) ?? o94shoLNyen.FirstOrDefault();
		}
		string text = (string.IsNullOrEmpty(beamPresentation2DSettings_0.McnTemplateName) ? "Default" : beamPresentation2DSettings_0.McnTemplateName);
		if (FZfshYKx27Z != null)
		{
			((Selector)CbAutoMcnTemplates).SelectedItem = ((!FZfshYKx27Z.Contains(text)) ? "Default" : text);
		}
		TxtMcnTagOffset.Text = beamPresentation2DSettings_0.McnTagOffset.ToString();
		TxtMcnTagHeight.Text = beamPresentation2DSettings_0.McnTagHeight.ToString();
		TxtMcnTagPadding.Text = beamPresentation2DSettings_0.McnTagPadding.ToString();
		TxtMcnMaxDeviation.Text = beamPresentation2DSettings_0.McnMaxDeviation.ToString();
		TxtMcnRebarOffsetFactor.Text = beamPresentation2DSettings_0.McnRebarOffsetFactor.ToString();
		TxtMcnOuterTagGap.Text = beamPresentation2DSettings_0.McnOuterTagGap.ToString();
		TxtMcnDimTagOffset.Text = beamPresentation2DSettings_0.McnDimTagOffset.ToString();
		TxtMcnOuterTagSpacing.Text = beamPresentation2DSettings_0.McnOuterTagSpacing.ToString();
		((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateDim).IsChecked = beamPresentation2DSettings_0.McnCreateDim;
		((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateMainTag).IsChecked = beamPresentation2DSettings_0.McnCreateMainTag;
		((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateStirrupTag).IsChecked = beamPresentation2DSettings_0.McnCreateStirrupTag;
		((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSideTag).IsChecked = beamPresentation2DSettings_0.McnCreateSideTag;
		((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateSpot).IsChecked = beamPresentation2DSettings_0.McnCreateSpot;
		((System.Windows.Controls.Primitives.ToggleButton)ChkMcnCreateBreakLine).IsChecked = beamPresentation2DSettings_0.McnCreateBreakLine;
		if (V8jshgq1VsH != null)
		{
			if (!string.IsNullOrEmpty(beamPresentation2DSettings_0.McnMainTagTypeName))
			{
				((Selector)CbMcnMainTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnMainTagTypeName);
			}
			if (!string.IsNullOrEmpty(beamPresentation2DSettings_0.McnSingleRebarTagTypeName))
			{
				((Selector)CbMcnSingleRebarTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnSingleRebarTagTypeName);
			}
			if (!string.IsNullOrEmpty(beamPresentation2DSettings_0.McnStirrupRightTagTypeName))
			{
				((Selector)CbMcnStirrupRightTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnStirrupRightTagTypeName);
			}
			if (!string.IsNullOrEmpty(beamPresentation2DSettings_0.McnStirrupLeftTagTypeName))
			{
				((Selector)CbMcnStirrupLeftTagType).SelectedItem = V8jshgq1VsH.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnStirrupLeftTagTypeName);
			}
		}
		if (vHCshEHXcfe != null && !string.IsNullOrEmpty(beamPresentation2DSettings_0.McnMultiRebarTagTypeName))
		{
			((Selector)CbMcnMultiRebarTagType).SelectedItem = vHCshEHXcfe.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnMultiRebarTagTypeName);
		}
		if (YDQsha3cftV != null && !string.IsNullOrEmpty(beamPresentation2DSettings_0.McnDimTypeName))
		{
			((Selector)CbMcnDimType).SelectedItem = YDQsha3cftV.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnDimTypeName);
		}
		if (xLAshKiJSXx != null && !string.IsNullOrEmpty(beamPresentation2DSettings_0.McnSpotTypeName))
		{
			((Selector)CbMcnSpotType).SelectedItem = xLAshKiJSXx.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnSpotTypeName);
		}
		if (VfWsh4BA3KR != null && !string.IsNullOrEmpty(beamPresentation2DSettings_0.McnBreakLineTypeName))
		{
			((Selector)CbMcnBreakLineType).SelectedItem = VfWsh4BA3KR.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnBreakLineTypeName);
		}
		if (uNEshA5ipsd != null)
		{
			((Selector)CbMcnDetailViewTypePx).SelectedItem = ((!string.IsNullOrEmpty(beamPresentation2DSettings_0.McnDetailViewTypePxName)) ? (uNEshA5ipsd.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnDetailViewTypePxName) ?? xgnshQ50Q4P(bool_5: true)) : xgnshQ50Q4P(bool_5: true));
			((Selector)CbMcnDetailViewTypePy).SelectedItem = ((!string.IsNullOrEmpty(beamPresentation2DSettings_0.McnDetailViewTypePyName)) ? (uNEshA5ipsd.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnDetailViewTypePyName) ?? xgnshQ50Q4P(bool_5: false)) : xgnshQ50Q4P(bool_5: false));
		}
		if (qJRshFssoxk != null)
		{
			((Selector)CbMcnViewTemplatePx).SelectedItem = ((!string.IsNullOrEmpty(beamPresentation2DSettings_0.McnViewTemplatePxName)) ? (qJRshFssoxk.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnViewTemplatePxName) ?? lHtshwPUG73(bool_5: false, bool_6: true)) : lHtshwPUG73(bool_5: false, bool_6: true));
			((Selector)CbMcnViewTemplatePy).SelectedItem = (string.IsNullOrEmpty(beamPresentation2DSettings_0.McnViewTemplatePyName) ? lHtshwPUG73(bool_5: false, bool_6: false) : (qJRshFssoxk.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.McnViewTemplatePyName) ?? lHtshwPUG73(bool_5: false, bool_6: false)));
		}
		if (o94shoLNyen != null && !string.IsNullOrEmpty(beamPresentation2DSettings_0.SelectedMcnViewportTypeName))
		{
			((Selector)CbMcnViewportType).SelectedItem = o94shoLNyen.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name == beamPresentation2DSettings_0.SelectedMcnViewportTypeName);
		}
	}

	private OMk7L63wFsS71DHykJ1F nUmshhiiMKT(bool bool_5)
	{
		if (cSUshkAhWGv == null || cSUshkAhWGv.Count == 0)
		{
			return null;
		}
		string uy93Q1ohuVu = ((!bool_5) ? "PY" : "PX");
		string ijR3Q5ReBgD = (bool_5 ? "HT-10-MCD-CT-Dầm PX" : "HT-11-MCD-CT-Dầm PY");
		string SqC3QuV0pLV = ((!bool_5) ? "BS-11-MCD-CT-Dầm PY" : "BS-10-MCD-CT-Dầm PX");
		return cSUshkAhWGv.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Equals(ijR3Q5ReBgD, StringComparison.OrdinalIgnoreCase)) ?? cSUshkAhWGv.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Equals(SqC3QuV0pLV, StringComparison.OrdinalIgnoreCase)) ?? cSUshkAhWGv.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.IndexOf("MCD", StringComparison.OrdinalIgnoreCase) >= 0 && i.Name.IndexOf(uy93Q1ohuVu, StringComparison.OrdinalIgnoreCase) >= 0) ?? cSUshkAhWGv.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.IndexOf("MCD", StringComparison.OrdinalIgnoreCase) >= 0) ?? cSUshkAhWGv.FirstOrDefault();
	}

	private OMk7L63wFsS71DHykJ1F lHtshwPUG73(bool bool_5, bool bool_6)
	{
		if (qJRshFssoxk != null && qJRshFssoxk.Count != 0)
		{
			string bih3QqGQ15F = (bool_5 ? "MCD" : "MCN");
			string bhd3Qgc7Cib = (bool_6 ? "PX" : "PY");
			return qJRshFssoxk.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Id != ElementId.InvalidElementId && i.Name.IndexOf(bih3QqGQ15F, StringComparison.OrdinalIgnoreCase) >= 0 && i.Name.IndexOf(bhd3Qgc7Cib, StringComparison.OrdinalIgnoreCase) >= 0) ?? qJRshFssoxk.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Id != ElementId.InvalidElementId && i.Name.IndexOf(bih3QqGQ15F, StringComparison.OrdinalIgnoreCase) >= 0) ?? qJRshFssoxk.FirstOrDefault();
		}
		return null;
	}

	private OMk7L63wFsS71DHykJ1F xgnshQ50Q4P(bool bool_5)
	{
		if (uNEshA5ipsd == null || uNEshA5ipsd.Count == 0)
		{
			return null;
		}
		string RSb3QkYIQl6 = (bool_5 ? "PX" : "PY");
		string RQb3Q42OQxi = (bool_5 ? "HT-12-MCN-CT-Dầm PX" : "HT-13-MCN-CT-Dầm PY");
		string mqr3QoEAxqO = (bool_5 ? "BS-12-MCN-CT-Dầm PX" : "BS-13-MCN-CT-Dầm PY");
		return uNEshA5ipsd.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Equals(RQb3Q42OQxi, StringComparison.OrdinalIgnoreCase)) ?? uNEshA5ipsd.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.Equals(mqr3QoEAxqO, StringComparison.OrdinalIgnoreCase)) ?? uNEshA5ipsd.FirstOrDefault((OMk7L63wFsS71DHykJ1F i) => i.Name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 && i.Name.IndexOf(RSb3QkYIQl6, StringComparison.OrdinalIgnoreCase) >= 0) ?? uNEshA5ipsd.FirstOrDefault();
	}

	private void ijAsh6xJ3yq(object sender, RoutedEventArgs e)
	{
		try
		{
			BeamPresentation2DSettings beamPresentation2DSettings = yYSshBheSUv();
			if (beamPresentation2DSettings != null)
			{
				Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
				saveFileDialog.Filter = "JSON Files (*.json)|*.json";
				saveFileDialog.Title = "Luu file cau hinh";
				saveFileDialog.FileName = "BeamPresentation2D_Config.json";
				if (saveFileDialog.ShowDialog() == true)
				{
					string contents = JsonSerializerHelper.McUnYeWLV6q(beamPresentation2DSettings);
					File.WriteAllText(saveFileDialog.FileName, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Luu cau hinh thanh cong!");
				}
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Loi khi luu file: " + ex.Message);
		}
	}

	private void CRPshrlP6wF(object sender, RoutedEventArgs e)
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
			openFileDialog.Filter = "JSON Files (*.json)|*.json";
			openFileDialog.Title = "Chon file cau hinh";
			if (openFileDialog.ShowDialog() == true)
			{
				BeamPresentation2DSettings beamPresentation2DSettings = JsonSerializerHelper.cGBnYC0I6N9<BeamPresentation2DSettings>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
				if (beamPresentation2DSettings == null)
				{
					Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "File cau hinh khong hop le!");
					return;
				}
				CrfshGK82tf(beamPresentation2DSettings);
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Doc cau hinh thanh cong!");
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Loi khi doc file: " + ex.Message);
		}
	}

	private string E8xshXCRNnf()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamPresentation2D", "Presets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private void Uxqsh03RHOf(string string_1 = null)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(zQDshpbbRZu))
			{
				zQDshpbbRZu = E8xshXCRNnf();
			}
			if (!Directory.Exists(zQDshpbbRZu))
			{
				Directory.CreateDirectory(zQDshpbbRZu);
			}
			if (TxtPresetFolderPath != null)
			{
				((TextBlock)TxtPresetFolderPath).Text = "Luu tai: " + zQDshpbbRZu;
				((FrameworkElement)TxtPresetFolderPath).ToolTip = zQDshpbbRZu;
			}
			List<string> list = Directory.GetFiles(zQDshpbbRZu, "*.json").Select(Path.GetFileNameWithoutExtension).OrderBy((string n) => n, StringComparer.OrdinalIgnoreCase)
				.ToList();
			Ubbsht1PtCm = true;
			try
			{
				if (CbPresetConfigs == null)
				{
					return;
				}
				((ItemsControl)CbPresetConfigs).ItemsSource = list;
				if (string.IsNullOrWhiteSpace(string_1) || !list.Contains(string_1))
				{
					if (string.IsNullOrWhiteSpace(string_1))
					{
						if (list.Count > 0 && string.IsNullOrWhiteSpace(((System.Windows.Controls.ComboBox)CbPresetConfigs).Text))
						{
							((Selector)CbPresetConfigs).SelectedItem = list[0];
						}
					}
					else
					{
						((System.Windows.Controls.ComboBox)CbPresetConfigs).Text = string_1;
					}
				}
				else
				{
					((Selector)CbPresetConfigs).SelectedItem = string_1;
				}
			}
			finally
			{
				Ubbsht1PtCm = false;
			}
		}
		catch (Exception ex)
		{
			if (TxtPresetFolderPath != null)
			{
				((TextBlock)TxtPresetFolderPath).Text = "Loi tai danh sach mau: " + ex.Message;
			}
		}
	}

	private void yxAsh2CtjCE(object sender, SelectionChangedEventArgs e)
	{
		if (Ubbsht1PtCm)
		{
			return;
		}
		try
		{
			string text = ((Selector)CbPresetConfigs).SelectedItem as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			string path = Path.Combine(zQDshpbbRZu, text + ".json");
			if (!File.Exists(path))
			{
				return;
			}
			BeamPresentation2DSettings beamPresentation2DSettings = JsonSerializerHelper.cGBnYC0I6N9<BeamPresentation2DSettings>(File.ReadAllText(path, Encoding.UTF8));
			if (beamPresentation2DSettings != null)
			{
				CrfshGK82tf(beamPresentation2DSettings);
				if (TxtPresetFolderPath != null)
				{
					((TextBlock)TxtPresetFolderPath).Text = "Da nap mau cau hinh: " + text;
				}
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Loi khi nap mau cau hinh: " + ex.Message);
		}
	}

	private void NK0shf4J7Ov(object sender, RoutedEventArgs e)
	{
		try
		{
			object cbPresetConfigs = CbPresetConfigs;
			object obj;
			if (cbPresetConfigs != null)
			{
				obj = ((System.Windows.Controls.ComboBox)cbPresetConfigs).Text;
				if (obj != null)
				{
					goto IL_0018;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0018;
			IL_0018:
			string text = ((string)obj).Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Vui long nhap hoac chon Ten mau cau hinh truoc khi luu!");
				return;
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				text = text.Replace(oldChar, '_');
			}
			BeamPresentation2DSettings beamPresentation2DSettings = yYSshBheSUv();
			if (beamPresentation2DSettings == null)
			{
				return;
			}
			beamPresentation2DSettings.LastSelectedPresetName = text;
			beamPresentation2DSettings.CustomPresetFolderPath = zQDshpbbRZu ?? "";
			if (!Directory.Exists(zQDshpbbRZu))
			{
				Directory.CreateDirectory(zQDshpbbRZu);
			}
			string path = Path.Combine(zQDshpbbRZu, text + ".json");
			string contents = JsonSerializerHelper.McUnYeWLV6q(beamPresentation2DSettings);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			try
			{
				string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamPresentation2D");
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				File.WriteAllText(Path.Combine(text2, "settings.json"), contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch
			{
			}
			Uxqsh03RHOf(text);
			if (TxtPresetFolderPath != null)
			{
				((TextBlock)TxtPresetFolderPath).Text = "Da luu mau cau hinh: " + text;
			}
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Da luu mau cau hinh '" + text + "' thanh cong!");
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Loi khi luu mau: " + ex.Message);
		}
	}

	private void EO9shIYqJGW(object sender, RoutedEventArgs e)
	{
		try
		{
			object cbPresetConfigs = CbPresetConfigs;
			object obj;
			if (cbPresetConfigs == null)
			{
				obj = null;
			}
			else
			{
				obj = ((System.Windows.Controls.ComboBox)cbPresetConfigs).Text;
				if (obj != null)
				{
					goto IL_0012;
				}
			}
			obj = "";
			goto IL_0012;
			IL_0012:
			string text = ((string)obj).Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Vui long chon mau cau hinh can xoa!");
				return;
			}
			string path = Path.Combine(zQDshpbbRZu, text + ".json");
			if (!File.Exists(path))
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khong tim thay file mau: " + text);
				return;
			}
			File.Delete(path);
			((System.Windows.Controls.ComboBox)CbPresetConfigs).Text = "";
			Uxqsh03RHOf();
			if (TxtPresetFolderPath != null)
			{
				((TextBlock)TxtPresetFolderPath).Text = "Da xoa mau cau hinh: " + text;
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Loi khi xoa mau: " + ex.Message);
		}
	}

	private void iMPshyg36MX(object sender, RoutedEventArgs e)
	{
		try
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Chon thu muc luu tru danh sach mau cau hinh (*.json)";
			folderBrowserDialog.SelectedPath = (Directory.Exists(zQDshpbbRZu) ? zQDshpbbRZu : E8xshXCRNnf());
			folderBrowserDialog.ShowNewFolderButton = true;
			if (folderBrowserDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK || string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
			{
				return;
			}
			zQDshpbbRZu = folderBrowserDialog.SelectedPath;
			Uxqsh03RHOf();
			try
			{
				BeamPresentation2DSettings beamPresentation2DSettings = yYSshBheSUv();
				if (beamPresentation2DSettings != null)
				{
					beamPresentation2DSettings.CustomPresetFolderPath = zQDshpbbRZu;
					string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamPresentation2D");
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					File.WriteAllText(Path.Combine(text, "settings.json"), JsonSerializerHelper.McUnYeWLV6q(beamPresentation2DSettings), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
			}
			catch
			{
			}
			if (TxtPresetFolderPath != null)
			{
				((TextBlock)TxtPresetFolderPath).Text = "Da chuyen thu muc mau sang: " + zQDshpbbRZu;
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Loi khi chon thu muc: " + ex.Message);
		}
	}

	private void HSashSVI5Y5(object sender, RoutedEventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(zQDshpbbRZu))
			{
				zQDshpbbRZu = E8xshXCRNnf();
			}
			if (!Directory.Exists(zQDshpbbRZu))
			{
				Directory.CreateDirectory(zQDshpbbRZu);
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = "explorer.exe",
				Arguments = "\"" + zQDshpbbRZu + "\"",
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Loi khi mo thu muc: " + ex.Message);
		}
	}

	private void bRZshWuJeAy(object sender, RoutedEventArgs e)
	{
		uLush8vNqpM();
	}

	private void uLush8vNqpM()
	{
		bool flag = ChkUseFoundationForTagMcn != null && ((System.Windows.Controls.Primitives.ToggleButton)ChkUseFoundationForTagMcn).IsChecked == true;
		if (LblSectionOffset != null)
		{
			LblSectionOffset.Text = ((!flag) ? "Khoảng cách MCN tới mép Gối (mm thực):" : "Khoảng cách MCN tới mép Móng (mm thực):");
		}
		if (LblTagOffset != null)
		{
			LblTagOffset.Text = (flag ? "Khoảng cách Tag thép chủ tới mép Móng (mm thực):" : "Khoảng cách Tag thép chủ tới mép Gối (mm thực):");
		}
	}


	internal static bool f9YJDtwlOeQnrnhfF0Xf()
	{
		return NWrGnOwl7ZhVlV1MR67Z == null;
	}
}
