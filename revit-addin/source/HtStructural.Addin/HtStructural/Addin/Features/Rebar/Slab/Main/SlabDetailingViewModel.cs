using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Slab;
using HtStructural.Addin.Features.Rebar.Slab.FloorRebar;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Windows;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Unsorted;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

using Geometry = System.Windows.Media.Geometry;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class SlabDetailingViewModel : ObservableObject
{
	private class Xdy8coZhUuJKDekvtM7f
	{
		[CompilerGenerated]
		private double Rc2ZhLB8QZj;

		[CompilerGenerated]
		private double lZgZhCinqs7;

		[CompilerGenerated]
		private double mMQZhiUpyZd;

		[CompilerGenerated]
		private double gX0ZheQsD6Y;

		[CompilerGenerated]
		private bool oQrZhlMOhAt;

		internal static object LfTQ27XriLGnuVvmGur2;

		public double Start
		{
			[CompilerGenerated]
			get
			{
				return Rc2ZhLB8QZj;
			}
			[CompilerGenerated]
			set
			{
				Rc2ZhLB8QZj = value;
			}
		}

		public double End
		{
			[CompilerGenerated]
			get
			{
				return lZgZhCinqs7;
			}
			[CompilerGenerated]
			set
			{
				lZgZhCinqs7 = value;
			}
		}

		public double FirstPos
		{
			[CompilerGenerated]
			get
			{
				return mMQZhiUpyZd;
			}
			[CompilerGenerated]
			set
			{
				mMQZhiUpyZd = value;
			}
		}

		public double LastPos
		{
			[CompilerGenerated]
			get
			{
				return gX0ZheQsD6Y;
			}
			[CompilerGenerated]
			set
			{
				gX0ZheQsD6Y = value;
			}
		}

		public bool Updated
		{
			[CompilerGenerated]
			get
			{
				return oQrZhlMOhAt;
			}
			[CompilerGenerated]
			set
			{
				oQrZhlMOhAt = value;
			}
		}

		internal static bool ryUqfnXreQwPdy401CkI()
		{
			return LfTQ27XriLGnuVvmGur2 == null;
		}
	}

	public class qw0XoQZhMISGgE5cowFU : IFailuresPreprocessor
	{
		private static object maYHVpXrMk6kV7c0MGUt;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				if (failureMessage.GetSeverity() == FailureSeverity.Warning)
				{
					failuresAccessor_0.DeleteWarning(failureMessage);
				}
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool RieaMGXr9Ll4KKPVEv16()
		{
			return maYHVpXrMk6kV7c0MGUt == null;
		}
	}

	private struct ooASM5Zh91VkD0DYVSZ0
	{
		public double F85ZhxbOhI5;

		public double uGqZhmxPngy;

		public double swsZhjBUoBc;

		public double rK3ZhN6SNmF;
	}

	private class nPEdr7ZhccSndCuXHW7F
	{
		[CompilerGenerated]
		private SlabPanel PPSZhTvjrj8;

		[CompilerGenerated]
		private string x2mZh3kuFZi;

		[CompilerGenerated]
		private string pwqZhZSDdl3;

		[CompilerGenerated]
		private bool ekUZhPv3Bw8;

		[CompilerGenerated]
		private bool efRZhRUgXf9;

		[CompilerGenerated]
		private double cRQZhJW3H3X;

		[CompilerGenerated]
		private double rQFZhDXsV60;

		[CompilerGenerated]
		private double foNZhbbBLUH;

		[CompilerGenerated]
		private double IoGZhvdwXyR;

		[CompilerGenerated]
		private double y5jZhBMdb19;

		[CompilerGenerated]
		private double sgfZhGyI69y;

		[CompilerGenerated]
		private double Vv3ZhhycjNI;

		internal static object SIQ9IkXrcjEyBxKyAhPJ;

		public SlabPanel Panel
		{
			[CompilerGenerated]
			get
			{
				return PPSZhTvjrj8;
			}
			[CompilerGenerated]
			set
			{
				PPSZhTvjrj8 = value;
			}
		}

		public string SourceSide
		{
			[CompilerGenerated]
			get
			{
				return x2mZh3kuFZi;
			}
			[CompilerGenerated]
			set
			{
				x2mZh3kuFZi = value;
			}
		}

		public string SourceZoneKey
		{
			[CompilerGenerated]
			get
			{
				return pwqZhZSDdl3;
			}
			[CompilerGenerated]
			set
			{
				pwqZhZSDdl3 = value;
			}
		}

		public bool ForX
		{
			[CompilerGenerated]
			get
			{
				return ekUZhPv3Bw8;
			}
			[CompilerGenerated]
			set
			{
				ekUZhPv3Bw8 = value;
			}
		}

		public bool SourceAtStart
		{
			[CompilerGenerated]
			get
			{
				return efRZhRUgXf9;
			}
			[CompilerGenerated]
			set
			{
				efRZhRUgXf9 = value;
			}
		}

		public double SourceCoordinate
		{
			[CompilerGenerated]
			get
			{
				return cRQZhJW3H3X;
			}
			[CompilerGenerated]
			set
			{
				cRQZhJW3H3X = value;
			}
		}

		public double OtherCoordinate
		{
			[CompilerGenerated]
			get
			{
				return rQFZhDXsV60;
			}
			[CompilerGenerated]
			set
			{
				rQFZhDXsV60 = value;
			}
		}

		public double SegmentStart
		{
			[CompilerGenerated]
			get
			{
				return foNZhbbBLUH;
			}
			[CompilerGenerated]
			set
			{
				foNZhbbBLUH = value;
			}
		}

		public double SegmentEnd
		{
			[CompilerGenerated]
			get
			{
				return IoGZhvdwXyR;
			}
			[CompilerGenerated]
			set
			{
				IoGZhvdwXyR = value;
			}
		}

		public double DrawStart
		{
			[CompilerGenerated]
			get
			{
				return y5jZhBMdb19;
			}
			[CompilerGenerated]
			set
			{
				y5jZhBMdb19 = value;
			}
		}

		public double DrawEnd
		{
			[CompilerGenerated]
			get
			{
				return sgfZhGyI69y;
			}
			[CompilerGenerated]
			set
			{
				sgfZhGyI69y = value;
			}
		}

		public double DrawCoord
		{
			[CompilerGenerated]
			get
			{
				return Vv3ZhhycjNI;
			}
			[CompilerGenerated]
			set
			{
				Vv3ZhhycjNI = value;
			}
		}

		internal static bool uqalSpXrT7xU324la9xv()
		{
			return SIQ9IkXrcjEyBxKyAhPJ == null;
		}
	}

	private class I3w8NUZhw0Uu8mt4kXMr
	{
		[CompilerGenerated]
		private string w80ZhQaLXj4 = "Panel";

		[CompilerGenerated]
		private int k89Zh6fcsQe = -1;

		[CompilerGenerated]
		private SlabPanel j3KZhrFpYbM;

		[CompilerGenerated]
		private int EwZZhXWao3I;

		[CompilerGenerated]
		private (double, double) Th2Zh0sVxnx;

		[CompilerGenerated]
		private (double, double) ICRZh25h6PQ;

		internal static object Qch84OXrZvKlOvSJWGL9;

		public string Kind
		{
			[CompilerGenerated]
			get
			{
				return w80ZhQaLXj4;
			}
			[CompilerGenerated]
			set
			{
				w80ZhQaLXj4 = value;
			}
		}

		public int GeometryIndex
		{
			[CompilerGenerated]
			get
			{
				return k89Zh6fcsQe;
			}
			[CompilerGenerated]
			set
			{
				k89Zh6fcsQe = value;
			}
		}

		public SlabPanel Panel
		{
			[CompilerGenerated]
			get
			{
				return j3KZhrFpYbM;
			}
			[CompilerGenerated]
			set
			{
				j3KZhrFpYbM = value;
			}
		}

		public int EdgeIndex
		{
			[CompilerGenerated]
			get
			{
				return EwZZhXWao3I;
			}
			[CompilerGenerated]
			set
			{
				EwZZhXWao3I = value;
			}
		}

		public (double X, double Y) Start
		{
			[CompilerGenerated]
			get
			{
				return Th2Zh0sVxnx;
			}
			[CompilerGenerated]
			set
			{
				Th2Zh0sVxnx = value;
			}
		}

		public (double X, double Y) End
		{
			[CompilerGenerated]
			get
			{
				return ICRZh25h6PQ;
			}
			[CompilerGenerated]
			set
			{
				ICRZh25h6PQ = value;
			}
		}

		internal static bool Rsl6SEXrPl4CumNTvqyT()
		{
			return Qch84OXrZvKlOvSJWGL9 == null;
		}
	}

	private class hf5qYUZhfV28RHpKXjjp
	{
		[CompilerGenerated]
		private SlabDetailingSlab z9rZhI8qbQg;

		[CompilerGenerated]
		private SlabPanel faRZhyBBqDU;

		[CompilerGenerated]
		private string Mb4ZhSoUpjy;

		[CompilerGenerated]
		private string QOlZhWDidLU;

		[CompilerGenerated]
		private bool ttKZh8Ltg0X;

		[CompilerGenerated]
		private SlabEdgeLink fQ0Zh5V15R9;

		private static object RMJwPNXrJsj7prFJwWLv;

		public SlabDetailingSlab Slab
		{
			[CompilerGenerated]
			get
			{
				return z9rZhI8qbQg;
			}
			[CompilerGenerated]
			set
			{
				z9rZhI8qbQg = value;
			}
		}

		public SlabPanel Panel
		{
			[CompilerGenerated]
			get
			{
				return faRZhyBBqDU;
			}
			[CompilerGenerated]
			set
			{
				faRZhyBBqDU = value;
			}
		}

		public string SourceSide
		{
			[CompilerGenerated]
			get
			{
				return Mb4ZhSoUpjy;
			}
			[CompilerGenerated]
			set
			{
				Mb4ZhSoUpjy = value;
			}
		}

		public string SourceZoneKey
		{
			[CompilerGenerated]
			get
			{
				return QOlZhWDidLU;
			}
			[CompilerGenerated]
			set
			{
				QOlZhWDidLU = value;
			}
		}

		public bool SourceAtStart
		{
			[CompilerGenerated]
			get
			{
				return ttKZh8Ltg0X;
			}
			[CompilerGenerated]
			set
			{
				ttKZh8Ltg0X = value;
			}
		}

		public SlabEdgeLink Previous
		{
			[CompilerGenerated]
			get
			{
				return fQ0Zh5V15R9;
			}
			[CompilerGenerated]
			set
			{
				fQ0Zh5V15R9 = value;
			}
		}

		internal static bool bE1buEXrD4I9L6YhhQAm()
		{
			return RMJwPNXrJsj7prFJwWLv == null;
		}
	}

	private enum SlabEditUndoKind
	{
		FullSpan,
		RebarDelete
	}

	private class q03sfFZhuG29ZnGMyfGf
	{
		[CompilerGenerated]
		private SlabRebarZoneRange fksZh1Q4co8;

		[CompilerGenerated]
		private string iScZh7HGQbn;

		[CompilerGenerated]
		private bool FDdZhOrvXxg;

		[CompilerGenerated]
		private double lNVZhqm0tXC;

		[CompilerGenerated]
		private double Ns3ZhgHHJW5;

		[CompilerGenerated]
		private double Ej9ZhabfhUl;

		private static object ldhmngXrhREwhyAYEovZ;

		public SlabRebarZoneRange Exclusion
		{
			[CompilerGenerated]
			get
			{
				return fksZh1Q4co8;
			}
			[CompilerGenerated]
			set
			{
				fksZh1Q4co8 = value;
			}
		}

		public string SelectionKey
		{
			[CompilerGenerated]
			get
			{
				return iScZh7HGQbn;
			}
			[CompilerGenerated]
			set
			{
				iScZh7HGQbn = value;
			}
		}

		public bool ForX
		{
			[CompilerGenerated]
			get
			{
				return FDdZhOrvXxg;
			}
			[CompilerGenerated]
			set
			{
				FDdZhOrvXxg = value;
			}
		}

		public double DrawStart
		{
			[CompilerGenerated]
			get
			{
				return lNVZhqm0tXC;
			}
			[CompilerGenerated]
			set
			{
				lNVZhqm0tXC = value;
			}
		}

		public double DrawEnd
		{
			[CompilerGenerated]
			get
			{
				return Ns3ZhgHHJW5;
			}
			[CompilerGenerated]
			set
			{
				Ns3ZhgHHJW5 = value;
			}
		}

		public double DrawCoord
		{
			[CompilerGenerated]
			get
			{
				return Ej9ZhabfhUl;
			}
			[CompilerGenerated]
			set
			{
				Ej9ZhabfhUl = value;
			}
		}

		internal static bool qKhRFJXrwBM00gG1SuF1()
		{
			return ldhmngXrhREwhyAYEovZ == null;
		}
	}

	private class bgbaASZhKHkEbhGZPvwy
	{
		[CompilerGenerated]
		private SlabDetailingSlab AZqZhE4E2rJ;

		[CompilerGenerated]
		private List<SlabRebarZoneRange> s9EZh4BpMfp;

		internal static object ubo5ybXr6SOhhLDjNEK0;

		public SlabDetailingSlab Slab
		{
			[CompilerGenerated]
			get
			{
				return AZqZhE4E2rJ;
			}
			[CompilerGenerated]
			set
			{
				AZqZhE4E2rJ = value;
			}
		}

		public List<SlabRebarZoneRange> AddedItems
		{
			[CompilerGenerated]
			get
			{
				return s9EZh4BpMfp;
			}
			[CompilerGenerated]
			set
			{
				s9EZh4BpMfp = value;
			}
		}

		internal static bool hvfpQcXrreBWq5nbScCO()
		{
			return ubo5ybXr6SOhhLDjNEK0 == null;
		}
	}

	public class Cx8y4pZho8S9ttPqeDNc
	{
		[CompilerGenerated]
		private bool bA1ZhkONMJI;

		[CompilerGenerated]
		private double zfAZhAYBZDs;

		[CompilerGenerated]
		private double jr4ZhF6yBfb;

		[CompilerGenerated]
		private double LKnZhYytRc8;

		[CompilerGenerated]
		private double s2CZhdANJk6;

		[CompilerGenerated]
		private double pLlZhpVN5ID;

		[CompilerGenerated]
		private double g88ZhtGQY21;

		[CompilerGenerated]
		private double O7hZhzbp77x;

		private static object haH5ELXr0Tbu0dLHCYm6;

		public bool ForX
		{
			[CompilerGenerated]
			get
			{
				return bA1ZhkONMJI;
			}
			[CompilerGenerated]
			set
			{
				bA1ZhkONMJI = value;
			}
		}

		public double CoordMin
		{
			[CompilerGenerated]
			get
			{
				return zfAZhAYBZDs;
			}
			[CompilerGenerated]
			set
			{
				zfAZhAYBZDs = value;
			}
		}

		public double CoordMax
		{
			[CompilerGenerated]
			get
			{
				return jr4ZhF6yBfb;
			}
			[CompilerGenerated]
			set
			{
				jr4ZhF6yBfb = value;
			}
		}

		public double Start
		{
			[CompilerGenerated]
			get
			{
				return LKnZhYytRc8;
			}
			[CompilerGenerated]
			set
			{
				LKnZhYytRc8 = value;
			}
		}

		public double End
		{
			[CompilerGenerated]
			get
			{
				return s2CZhdANJk6;
			}
			[CompilerGenerated]
			set
			{
				s2CZhdANJk6 = value;
			}
		}

		public double DrawStart
		{
			[CompilerGenerated]
			get
			{
				return pLlZhpVN5ID;
			}
			[CompilerGenerated]
			set
			{
				pLlZhpVN5ID = value;
			}
		}

		public double DrawEnd
		{
			[CompilerGenerated]
			get
			{
				return g88ZhtGQY21;
			}
			[CompilerGenerated]
			set
			{
				g88ZhtGQY21 = value;
			}
		}

		public double DrawCoord
		{
			[CompilerGenerated]
			get
			{
				return O7hZhzbp77x;
			}
			[CompilerGenerated]
			set
			{
				O7hZhzbp77x = value;
			}
		}

		internal static bool TNSItjXr2X96ZIKtLkNe()
		{
			return haH5ELXr0Tbu0dLHCYm6 == null;
		}
	}

	private sealed class ryOAitZwVoNhCLlJB1IB
	{
		[CompilerGenerated]
		private string faJZwnKAB46;

		[CompilerGenerated]
		private double qZHZwsHnOYp;

		[CompilerGenerated]
		private double QEUZwHotlCg;

		internal static object yIBMaSXrIeQtUsiBK3El;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return faJZwnKAB46;
			}
			[CompilerGenerated]
			set
			{
				faJZwnKAB46 = value;
			}
		}

		public double MinAlong
		{
			[CompilerGenerated]
			get
			{
				return qZHZwsHnOYp;
			}
			[CompilerGenerated]
			set
			{
				qZHZwsHnOYp = value;
			}
		}

		public double MaxAlong
		{
			[CompilerGenerated]
			get
			{
				return QEUZwHotlCg;
			}
			[CompilerGenerated]
			set
			{
				QEUZwHotlCg = value;
			}
		}

		internal static bool tNaNfeXryUb67BHXIu2K()
		{
			return yIBMaSXrIeQtUsiBK3El == null;
		}
	}

	private sealed class aqKp2NZwU7rEg6eaA58g
	{
		[CompilerGenerated]
		private string SN4ZwLkKdoV;

		[CompilerGenerated]
		private string vXNZwCgUYu2;

		[CompilerGenerated]
		private Xdy8coZhUuJKDekvtM7f LoFZwiPZVBs;

		[CompilerGenerated]
		private bool g2EZweLGSCv;

		[CompilerGenerated]
		private XYZ HFTZwlBQPYM;

		[CompilerGenerated]
		private double vTFZwM3aFk7;

		[CompilerGenerated]
		private double L2mZw9c8ag4;

		[CompilerGenerated]
		private RebarBarType swhZwxI64Fq;

		[CompilerGenerated]
		private double TQCZwmwSPGa;

		[CompilerGenerated]
		private double iJ7ZwjqMsXN;

		[CompilerGenerated]
		private Element vcQZwNrnEtb;

		[CompilerGenerated]
		private string wD8ZwcmMppX;

		internal static object SDYYvDXrWpkPTa5RTHnO;

		public string ZoneId
		{
			[CompilerGenerated]
			get
			{
				return SN4ZwLkKdoV;
			}
			[CompilerGenerated]
			set
			{
				SN4ZwLkKdoV = value;
			}
		}

		public string SupportId
		{
			[CompilerGenerated]
			get
			{
				return vXNZwCgUYu2;
			}
			[CompilerGenerated]
			set
			{
				vXNZwCgUYu2 = value;
			}
		}

		public Xdy8coZhUuJKDekvtM7f Group
		{
			[CompilerGenerated]
			get
			{
				return LoFZwiPZVBs;
			}
			[CompilerGenerated]
			set
			{
				LoFZwiPZVBs = value;
			}
		}

		public bool IsDistY
		{
			[CompilerGenerated]
			get
			{
				return g2EZweLGSCv;
			}
			[CompilerGenerated]
			set
			{
				g2EZweLGSCv = value;
			}
		}

		public XYZ BasePoint
		{
			[CompilerGenerated]
			get
			{
				return HFTZwlBQPYM;
			}
			[CompilerGenerated]
			set
			{
				HFTZwlBQPYM = value;
			}
		}

		public double CoverFoot
		{
			[CompilerGenerated]
			get
			{
				return vTFZwM3aFk7;
			}
			[CompilerGenerated]
			set
			{
				vTFZwM3aFk7 = value;
			}
		}

		public double DistZOffset
		{
			[CompilerGenerated]
			get
			{
				return L2mZw9c8ag4;
			}
			[CompilerGenerated]
			set
			{
				L2mZw9c8ag4 = value;
			}
		}

		public RebarBarType BarType
		{
			[CompilerGenerated]
			get
			{
				return swhZwxI64Fq;
			}
			[CompilerGenerated]
			set
			{
				swhZwxI64Fq = value;
			}
		}

		public double Spacing
		{
			[CompilerGenerated]
			get
			{
				return TQCZwmwSPGa;
			}
			[CompilerGenerated]
			set
			{
				TQCZwmwSPGa = value;
			}
		}

		public double ThicknessFoot
		{
			[CompilerGenerated]
			get
			{
				return iJ7ZwjqMsXN;
			}
			[CompilerGenerated]
			set
			{
				iJ7ZwjqMsXN = value;
			}
		}

		public Element Host
		{
			[CompilerGenerated]
			get
			{
				return vcQZwNrnEtb;
			}
			[CompilerGenerated]
			set
			{
				vcQZwNrnEtb = value;
			}
		}

		public string Tag
		{
			[CompilerGenerated]
			get
			{
				return wD8ZwcmMppX;
			}
			[CompilerGenerated]
			set
			{
				wD8ZwcmMppX = value;
			}
		}

		internal static bool UKCARFXr82exG3KNgho9()
		{
			return SDYYvDXrWpkPTa5RTHnO == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass86_0
	{
		public SlabDetailingSlab slab;

		public double ELOZXQ5oFNo;

		internal static _003C_003Ec__DisplayClass86_0 jtCrc7XfDjqooRrGmv1Y;

		internal string yNxZXh6OU6k(string name, SlabRebarLayer layer, bool enabled)
		{
			if (enabled)
			{
				List<string> list = (from set in slab.RebarSets
					where set.Layer == layer
					orderby (!(set.Direction == "X")) ? 1 : 0
					select $"{set.Direction} {set.Diameter}a{set.Spacing:F0}").ToList();
				if (list.Count > 0)
				{
					return name + ": " + string.Join(" | ", list);
				}
				return name + ": Chưa cấu hình";
			}
			return name + ": Không bố trí";
		}

		internal System.Windows.Media.FormattedText HtgZXwIsl0p(string line)
		{
			return new System.Windows.Media.FormattedText(line, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, EqXHKQqbXiI, 12.0, Brushes.Gainsboro, ELOZXQ5oFNo);
		}

		internal static bool a5ttQCXfbVmAmaod6sw9()
		{
			return jtCrc7XfDjqooRrGmv1Y == null;
		}
	}

	private static readonly Brush okFHarh57Ey;

	private static readonly Pen pnbHaXBCcPY;

	private static readonly Brush g9VHa0qCEBT;

	private static readonly Brush QDZHa2rhunN;

	private static readonly Pen oWpHafW8tMS;

	private static readonly Pen pLwHaIc0WA2;

	private static readonly Brush qcUHayujLJv;

	private static readonly Pen hn8HaS1TuBb;

	private static readonly Pen gsjHaW7uoP2;

	private static readonly Pen GdcHa88dJop;

	private static readonly Pen o4UHa5DEngM;

	private static readonly Pen UR6HauXUICb;

	private static readonly Brush nDKHa1aoWMw;

	private static readonly Brush SEWHa7gq0iw;

	private static readonly Pen QtEHaOVLBm7;

	private static readonly Pen HSgHaqyTNPb;

	private static readonly Brush mkBHagA1SfK;

	private static readonly Pen bsjHaav9NAi;

	private static readonly Brush FcrHaKsrKfY;

	private static readonly Pen iYmHaEhotDB;

	private static readonly Brush jndHa4w9WGt;

	private static readonly Pen KitHao43S6w;

	private static readonly Pen hDrHakFNCab;

	private static readonly Pen StbHaAhWkHq;

	private static readonly Pen cKSHaFYEwyE;

	private static readonly Pen lHjHaY7gKrR;

	private static readonly Pen oArHad8hxC7;

	private static readonly Pen cGdHapbbEP5;

	private static readonly Pen vgmHatWVnMq;

	private static readonly Brush OkkHazQjPr0;

	private static readonly Brush ugGHKVs02Tx;

	private static readonly Brush ioCHKnkRD25;

	private static readonly Pen TpUHKsH1ryt;

	private static readonly Brush jnbHKHKrBXM;

	private static readonly Pen mnjHKUWCfEn;

	private static readonly Brush h1THKL8VgSB;

	private static readonly Brush AKaHKCpLoIx;

	private static readonly Pen xUEHKiFMudF;

	private static readonly Pen CfVHKeHCNaf;

	private static readonly Pen fPRHKlkS53K;

	private static readonly Pen w3eHKMg0Rbs;

	private static readonly Pen wQIHK98p7Jw;

	private static readonly Pen D0aHKxF0C1P;

	private static readonly Brush sdqHKmesFwf;

	private static readonly Brush R3fHKjSfDMd;

	private static readonly Pen GYdHKNo4ZK0;

	private static readonly Pen zbYHKcBfjrH;

	private static readonly Pen FIOHKTXtakW;

	private static readonly Pen PApHK3TVyLr;

	private static readonly Pen wyZHKZShHGs;

	private static readonly Pen mqaHKPZfabU;

	private static readonly Brush pecHKRWHBRE;

	private static readonly Brush zNrHKJX3uat;

	private static readonly Pen uHYHKDAlaAh;

	private static readonly Pen QwVHKbcs1oU;

	private static readonly Pen BFXHKv74cS2;

	private static readonly Pen itGHKB6n86x;

	private static readonly Pen ftQHKGXJfpD;

	private static readonly Pen iLUHKhrwKyF;

	private static readonly Typeface hIWHKwXShf4;

	private static readonly Typeface EqXHKQqbXiI;

	private static readonly Typeface iX6HK60CFV7;

	private bool nifHKr9J5Sn = true;

	private SlabDetailingSlab rRKHKXnSqZk;

	private object NE9HK040sB4;

	private object kyLHK2ILv1G;

	private List<(double, double)> kpgHKfAlN4y = new List<(double, double)>();

	private readonly Dictionary<(bool, long), List<(double, double)>> aoJHKIIR7B1 = new Dictionary<(bool, long), List<(double, double)>>();

	private SlabDetailingSlab txRHKyuhxHg;

	private List<(double, Geometry)> pEBHKSsKOhs = new List<(double, Geometry)>();

	private List<List<(double, double)>> f73HKWHPFnB = new List<List<(double, double)>>();

	private List<(List<(double, double)>, double, double, double, double)> UMlHK83Zubp = new List<(List<(double, double)>, double, double, double, double)>();

	private List<(List<(double, double)>, double, double, double, double)> zgdHK5hJOqQ = new List<(List<(double, double)>, double, double, double, double)>();

	private Document FqpHKu1FGtU;

	private object CW0HK10nVrj;

	[CompilerGenerated]
	private SlabDrawingCanvas dIOHK7Sqgcf;

	private bool PMOHKOaoX9w;

	private bool I6kHKqMOWWZ;

	private bool H3ZHKgvdWVP;

	private bool i3tHKa9MYLB;

	private bool J3XHKK91UkY;

	private bool vBgHKEPhEIp;

	[CompilerGenerated]
	private ObservableCollection<SlabPanel> xIRHK4tGkLf = new ObservableCollection<SlabPanel>();

	[CompilerGenerated]
	private ObservableCollection<string> M4KHKoVOZTq = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> fiEHKk31uk5 = new ObservableCollection<string>();

	private string zJWHKAZ5Us9 = "Chon doi tuong host";

	private bool e3EHKFoWK0G;

	private bool QEKHKYR550x = true;

	private bool vqOHKdtGW84;

	private SlabDrawingMode grqHKpjQmc9;

	private bool WAeHKt9xAh7 = true;

	private bool LpaHKz9mVBd = true;

	private bool xO0HEVAW9Xe = true;

	private bool JNHHEnFYsOO = true;

	private bool WjdHEsiTeUr = true;

	private bool pK6HEHRjfZo = true;

	private bool VVKHEUnvIPw = true;

	private bool fRjHEL3HEHe = true;

	private bool OstHECjTC9I;

	private bool GyAHEiaUZB7;

	private bool aenHEedV4Me;

	private bool brtHEllwhNk;

	private double X7tHEMmwJpQ;

	private double guIHE9RdmsM;

	private double z3wHExVlVNn;

	private double ipqHEmyA5AE;

	private double MsYHEjHRVoH;

	[CompilerGenerated]
	private double QguHENUQEjR = 1.0;

	private List<Rebar> wBuHEcfwYMd = new List<Rebar>();

	private readonly Dictionary<long, SlabLineSegment> bgpHET02G0q = new Dictionary<long, SlabLineSegment>();

	private bool hf8HE3LNUiq;

	private bool GAlHEZ7d7Vo = true;

	private FloorRebarSettings mKKHEPJV4cm;

	[CompilerGenerated]
	private readonly ObservableCollection<FamilySymbol> VMcHERVkaQh = new ObservableCollection<FamilySymbol>();

	[CompilerGenerated]
	private readonly ObservableCollection<DimensionType> DRgHEJHvxkU = new ObservableCollection<DimensionType>();

	[CompilerGenerated]
	private readonly ObservableCollection<Element> EdIHEDZNAHb = new ObservableCollection<Element>();

	[CompilerGenerated]
	private readonly ObservableCollection<LinePatternElement> iBEHEbOTxHG = new ObservableCollection<LinePatternElement>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabColorOption> VnmHEvYDuT5 = new ObservableCollection<SlabColorOption>
	{
		new SlabColorOption
		{
			Name = "Xanh lam",
			Hex = "#00AEEF"
		},
		new SlabColorOption
		{
			Name = "Đỏ",
			Hex = "#FF5A5F"
		},
		new SlabColorOption
		{
			Name = "Cam",
			Hex = "#FF9800"
		},
		new SlabColorOption
		{
			Name = "Xanh lá",
			Hex = "#00C853"
		},
		new SlabColorOption
		{
			Name = "Tím",
			Hex = "#AB47BC"
		},
		new SlabColorOption
		{
			Name = "Trắng",
			Hex = "#FFFFFF"
		}
	};

	private bool OfnHEBAQjsf;

	private Element FumHEGUhLJe;

	private double lGTHEhDvb9y = 500.0;

	private bool TIAHEwOPTDC = true;

	private SlabColorOption gcWHEQ2mxlX;

	private SlabColorOption CoeHE6ppVfo;

	private SlabColorOption gv0HErg1kEE;

	private LinePatternElement qPCHEXvbZi0;

	private LinePatternElement QIUHE0ijTG0;

	private LinePatternElement vYHHE2oPuTA;

	private FamilySymbol TYpHEflJwRK;

	private bool apsHEIsPyeh = true;

	private bool PAEHEyHbo4N = true;

	private double a4wHESCa1gI = 300.0;

	private DimensionType HDuHEW1VU6N;

	private double A0AHE84kKiM;

	private double IiKHE5SSKph;

	private double hLAHEuU260I;

	private double a2uHE1SeSwa;

	private double J72HE7KxXnZ;

	private double BJfHEOVm3Vg;

	[CompilerGenerated]
	private int kaFHEqRcYkI;

	[CompilerGenerated]
	private int JXaHEgWjTLm;

	[CompilerGenerated]
	private int equHEalZIxx;

	[CompilerGenerated]
	private int FlaHEKfqRUv;

	[CompilerGenerated]
	private int IKIHEE6J8LO;

	[CompilerGenerated]
	private int tBlHE4Ma0sU;

	[CompilerGenerated]
	private int v5LHEoUc68l;

	[CompilerGenerated]
	private string beGHEkvBIlP = string.Empty;

	private ooASM5Zh91VkD0DYVSZ0[] HakHEA8ppeC;

	private ooASM5Zh91VkD0DYVSZ0[] hFVHEFbiqJj;

	private ooASM5Zh91VkD0DYVSZ0[] wxXHEYZM5Yo;

	private ooASM5Zh91VkD0DYVSZ0[] wQFHEda1F6e;

	private readonly List<List<(double, double)>> slhHEp2enKs = new List<List<(double, double)>>();

	private readonly List<ooASM5Zh91VkD0DYVSZ0> w47HEt8koMa = new List<ooASM5Zh91VkD0DYVSZ0>();

	private readonly Dictionary<(bool, bool, long, long, long), List<(double, double)>> oLJHEzq63DX = new Dictionary<(bool, bool, long, long, long), List<(double, double)>>();

	private readonly Stack<hf5qYUZhfV28RHpKXjjp> U3lH4VnWsFb = new Stack<hf5qYUZhfV28RHpKXjjp>();

	private readonly Stack<bgbaASZhKHkEbhGZPvwy> emuH4ngIlBb = new Stack<bgbaASZhKHkEbhGZPvwy>();

	private readonly Stack<SlabEditUndoKind> EvGH4sHlhjr = new Stack<SlabEditUndoKind>();

	private readonly List<q03sfFZhuG29ZnGMyfGf> rhNH4HP7cyv = new List<q03sfFZhuG29ZnGMyfGf>();

	[CompilerGenerated]
	private nPEdr7ZhccSndCuXHW7F sQNH4UTRpXS;

	[CompilerGenerated]
	private Cx8y4pZho8S9ttPqeDNc fSNH4LDvgsb;

	[CompilerGenerated]
	private RebarInfoSettings qa6H4Canf6L = new RebarInfoSettings();

	private SlabDetailingSlab gJnH4iQhK5n;

	internal static object BOsatIwNgffLscZUXbQA;

	public Document Doc => FqpHKu1FGtU;

	public SlabDetailingModel Model
	{
		get
		{
			return (SlabDetailingModel)CW0HK10nVrj;
		}
		set
		{
			CW0HK10nVrj = value;
			OnPropertyChanged("Model");
		}
	}

	public SlabDrawingCanvas PlanetCanvas
	{
		[CompilerGenerated]
		get
		{
			return dIOHK7Sqgcf;
		}
		[CompilerGenerated]
		set
		{
			dIOHK7Sqgcf = value;
		}
	}

	public bool IsPickingEdge
	{
		get
		{
			return PMOHKOaoX9w;
		}
		set
		{
			if (PMOHKOaoX9w != value)
			{
				PMOHKOaoX9w = value;
				OnPropertyChanged("IsPickingEdge");
				if (value)
				{
					IsPickingFullSpan = false;
					IsPickingSkipEdge = false;
					IsPickingPanels = false;
					IsPickingZoneJoin = false;
					IsPickingAxisEdge = false;
				}
			}
		}
	}

	public bool IsPickingAxisEdge
	{
		get
		{
			return I6kHKqMOWWZ;
		}
		set
		{
			if (I6kHKqMOWWZ != value)
			{
				I6kHKqMOWWZ = value;
				OnPropertyChanged("IsPickingAxisEdge");
				if (value)
				{
					IsPickingEdge = false;
					IsPickingFullSpan = false;
					IsPickingSkipEdge = false;
					IsPickingPanels = false;
					IsPickingZoneJoin = false;
				}
			}
		}
	}

	public bool IsPickingFullSpan
	{
		get
		{
			return H3ZHKgvdWVP;
		}
		set
		{
			if (H3ZHKgvdWVP != value)
			{
				H3ZHKgvdWVP = value;
				OnPropertyChanged("IsPickingFullSpan");
				if (!value)
				{
					XfKHq1F18ud();
					return;
				}
				IsPickingEdge = false;
				IsPickingSkipEdge = false;
				IsPickingPanels = false;
				IsPickingZoneJoin = false;
				ShowTopPreview = true;
			}
		}
	}

	public bool IsPickingSkipEdge
	{
		get
		{
			return i3tHKa9MYLB;
		}
		set
		{
			if (i3tHKa9MYLB == value)
			{
				return;
			}
			if (!value || !IsTwoLayerDrawingMode)
			{
				i3tHKa9MYLB = value;
				OnPropertyChanged("IsPickingSkipEdge");
				if (value)
				{
					IsPickingEdge = false;
					IsPickingFullSpan = false;
					IsPickingPanels = false;
					IsPickingZoneJoin = false;
				}
				else
				{
					f5pHgVHO6f9();
				}
			}
			else
			{
				MessageBox.Show("Hãy chọn riêng Lớp trên hoặc Lớp dưới trước khi chọn thanh cần bỏ.", "Chọn thanh bỏ");
				OnPropertyChanged("IsPickingSkipEdge");
			}
		}
	}

	public bool IsPickingPanels
	{
		get
		{
			return J3XHKK91UkY;
		}
		set
		{
			if (J3XHKK91UkY != value)
			{
				J3XHKK91UkY = value;
				OnPropertyChanged("IsPickingPanels");
				if (value)
				{
					IsPickingEdge = false;
					IsPickingFullSpan = false;
					IsPickingSkipEdge = false;
					IsPickingZoneJoin = false;
				}
			}
		}
	}

	public bool IsPickingZoneJoin
	{
		get
		{
			return vBgHKEPhEIp;
		}
		set
		{
			if (vBgHKEPhEIp == value)
			{
				return;
			}
			vBgHKEPhEIp = value;
			OnPropertyChanged("IsPickingZoneJoin");
			if (!value)
			{
				jOmHqOxv4fK();
				return;
			}
			IsPickingEdge = false;
			IsPickingFullSpan = false;
			IsPickingSkipEdge = false;
			IsPickingPanels = false;
			if (ShowTopPreview)
			{
				ShowBottomPreview = true;
			}
		}
	}

	public ObservableCollection<SlabPanel> SelectedPanelsForMerging
	{
		[CompilerGenerated]
		get
		{
			return xIRHK4tGkLf;
		}
		[CompilerGenerated]
		set
		{
			xIRHK4tGkLf = value;
		}
	}

	public ObservableCollection<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return M4KHKoVOZTq;
		}
		[CompilerGenerated]
		set
		{
			M4KHKoVOZTq = value;
		}
	}

	public ObservableCollection<string> BarTypes
	{
		[CompilerGenerated]
		get
		{
			return fiEHKk31uk5;
		}
		[CompilerGenerated]
		set
		{
			fiEHKk31uk5 = value;
		}
	}

	public bool ShowTopPreview
	{
		get
		{
			return e3EHKFoWK0G;
		}
		set
		{
			if (e3EHKFoWK0G != value)
			{
				e3EHKFoWK0G = value;
				OnPropertyChanged("ShowTopPreview");
				if (value)
				{
					f5pHgVHO6f9();
					QEKHKYR550x = false;
					vqOHKdtGW84 = false;
					OnPropertyChanged("ShowBottomPreview");
					OnPropertyChanged("ShowTopLayerPreview");
				}
				UpdateCanvas();
			}
		}
	}

	public bool ShowBottomPreview
	{
		get
		{
			return QEKHKYR550x;
		}
		set
		{
			if (QEKHKYR550x != value)
			{
				QEKHKYR550x = value;
				OnPropertyChanged("ShowBottomPreview");
				if (value)
				{
					f5pHgVHO6f9();
					e3EHKFoWK0G = false;
					vqOHKdtGW84 = false;
					OnPropertyChanged("ShowTopPreview");
					OnPropertyChanged("ShowTopLayerPreview");
				}
				UpdateCanvas();
			}
		}
	}

	public bool ShowTopLayerPreview
	{
		get
		{
			return vqOHKdtGW84;
		}
		set
		{
			if (vqOHKdtGW84 != value)
			{
				vqOHKdtGW84 = value;
				OnPropertyChanged("ShowTopLayerPreview");
				if (value)
				{
					f5pHgVHO6f9();
					e3EHKFoWK0G = false;
					QEKHKYR550x = false;
					OnPropertyChanged("ShowTopPreview");
					OnPropertyChanged("ShowBottomPreview");
				}
				UpdateCanvas();
			}
		}
	}

	public SlabDrawingMode SelectedDrawingMode
	{
		get
		{
			return grqHKpjQmc9;
		}
		set
		{
			if (grqHKpjQmc9 != value)
			{
				grqHKpjQmc9 = value;
				OnPropertyChanged("SelectedDrawingMode");
				OnPropertyChanged("IsBottomDrawingMode");
				OnPropertyChanged("IsTopDrawingMode");
				OnPropertyChanged("IsHatDrawingMode");
				OnPropertyChanged("IsTwoLayerDrawingMode");
				JYCHOzujrkn();
			}
		}
	}

	public bool IsBottomDrawingMode => SelectedDrawingMode == SlabDrawingMode.Bottom;

	public bool IsTopDrawingMode => SelectedDrawingMode == SlabDrawingMode.Top;

	public bool IsHatDrawingMode => SelectedDrawingMode == SlabDrawingMode.HatWithDistribution;

	public bool IsTwoLayerDrawingMode => SelectedDrawingMode == SlabDrawingMode.TwoLayers;

	public bool IsShowDirX
	{
		get
		{
			return WAeHKt9xAh7;
		}
		set
		{
			WAeHKt9xAh7 = value;
			OnPropertyChanged("IsShowDirX");
			UpdateCanvas();
		}
	}

	public bool ShowGrids
	{
		get
		{
			return LpaHKz9mVBd;
		}
		set
		{
			if (LpaHKz9mVBd != value)
			{
				LpaHKz9mVBd = value;
				OnPropertyChanged("ShowGrids");
				UpdateCanvas();
			}
		}
	}

	public bool ShowOuterBoundary
	{
		get
		{
			return xO0HEVAW9Xe;
		}
		set
		{
			if (xO0HEVAW9Xe != value)
			{
				xO0HEVAW9Xe = value;
				OnPropertyChanged("ShowOuterBoundary");
				UpdateCanvas();
			}
		}
	}

	public bool ShowOpenings
	{
		get
		{
			return JNHHEnFYsOO;
		}
		set
		{
			if (JNHHEnFYsOO != value)
			{
				JNHHEnFYsOO = value;
				OnPropertyChanged("ShowOpenings");
				UpdateCanvas();
			}
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return WjdHEsiTeUr;
		}
		set
		{
			if (WjdHEsiTeUr != value)
			{
				WjdHEsiTeUr = value;
				OnPropertyChanged("ShowSlabs");
				UpdateCanvas();
			}
		}
	}

	public bool ShowBeams
	{
		get
		{
			return pK6HEHRjfZo;
		}
		set
		{
			if (pK6HEHRjfZo != value)
			{
				pK6HEHRjfZo = value;
				OnPropertyChanged("ShowBeams");
				UpdateCanvas();
			}
		}
	}

	public bool ShowColumns
	{
		get
		{
			return VVKHEUnvIPw;
		}
		set
		{
			if (VVKHEUnvIPw != value)
			{
				VVKHEUnvIPw = value;
				OnPropertyChanged("ShowColumns");
				UpdateCanvas();
			}
		}
	}

	public bool ShowWalls
	{
		get
		{
			return fRjHEL3HEHe;
		}
		set
		{
			if (fRjHEL3HEHe != value)
			{
				fRjHEL3HEHe = value;
				OnPropertyChanged("ShowWalls");
				UpdateCanvas();
			}
		}
	}

	public bool IsShowDirY
	{
		get
		{
			return OstHECjTC9I;
		}
		set
		{
			OstHECjTC9I = value;
			OnPropertyChanged("IsShowDirY");
			UpdateCanvas();
		}
	}

	public bool ShowPanelNames
	{
		get
		{
			return GyAHEiaUZB7;
		}
		set
		{
			GyAHEiaUZB7 = value;
			OnPropertyChanged("ShowPanelNames");
			UpdateCanvas();
		}
	}

	public bool IsShowRebarText
	{
		get
		{
			return aenHEedV4Me;
		}
		set
		{
			aenHEedV4Me = value;
			OnPropertyChanged("IsShowRebarText");
			UpdateCanvas();
		}
	}

	public bool ShowTopDistributionPreview
	{
		get
		{
			return brtHEllwhNk;
		}
		set
		{
			if (brtHEllwhNk != value)
			{
				brtHEllwhNk = value;
				OnPropertyChanged("ShowTopDistributionPreview");
				UpdateCanvas();
			}
		}
	}

	public double ZoomLevel
	{
		[CompilerGenerated]
		get
		{
			return QguHENUQEjR;
		}
		[CompilerGenerated]
		set
		{
			QguHENUQEjR = value;
		}
	}

	public bool IsCreate2DPresentation
	{
		get
		{
			return GAlHEZ7d7Vo;
		}
		set
		{
			if (GAlHEZ7d7Vo != value)
			{
				GAlHEZ7d7Vo = value;
				OnPropertyChanged("IsCreate2DPresentation");
			}
		}
	}

	public ObservableCollection<FamilySymbol> RebarTagTypes2D
	{
		[CompilerGenerated]
		get
		{
			return VMcHERVkaQh;
		}
	}

	public ObservableCollection<DimensionType> DimensionTypes2D
	{
		[CompilerGenerated]
		get
		{
			return DRgHEJHvxkU;
		}
	}

	public ObservableCollection<Element> BendingDetailTypes2D
	{
		[CompilerGenerated]
		get
		{
			return EdIHEDZNAHb;
		}
	}

	public ObservableCollection<LinePatternElement> BendingLinePatterns2D
	{
		[CompilerGenerated]
		get
		{
			return iBEHEbOTxHG;
		}
	}

	public ObservableCollection<SlabColorOption> BendingColors2D
	{
		[CompilerGenerated]
		get
		{
			return VnmHEvYDuT5;
		}
	}

	public bool UseBendingDetail2D
	{
		get
		{
			return OfnHEBAQjsf;
		}
		set
		{
			if (OfnHEBAQjsf != value)
			{
				OfnHEBAQjsf = value;
				OnPropertyChanged("UseBendingDetail2D");
			}
		}
	}

	public Element SelectedBendingDetailType2D
	{
		get
		{
			return FumHEGUhLJe;
		}
		set
		{
			if (FumHEGUhLJe != value)
			{
				FumHEGUhLJe = value;
				OnPropertyChanged("SelectedBendingDetailType2D");
			}
		}
	}

	public double BendingDetailTwoLayerSpacing2D
	{
		get
		{
			return lGTHEhDvb9y;
		}
		set
		{
			lGTHEhDvb9y = value;
			OnPropertyChanged("BendingDetailTwoLayerSpacing2D");
		}
	}

	public bool OverrideBendingDetailGraphics2D
	{
		get
		{
			return TIAHEwOPTDC;
		}
		set
		{
			TIAHEwOPTDC = value;
			OnPropertyChanged("OverrideBendingDetailGraphics2D");
		}
	}

	public SlabColorOption SelectedBendingBottomColor2D
	{
		get
		{
			return gcWHEQ2mxlX;
		}
		set
		{
			gcWHEQ2mxlX = value;
			OnPropertyChanged("SelectedBendingBottomColor2D");
		}
	}

	public SlabColorOption SelectedBendingTopColor2D
	{
		get
		{
			return CoeHE6ppVfo;
		}
		set
		{
			CoeHE6ppVfo = value;
			OnPropertyChanged("SelectedBendingTopColor2D");
		}
	}

	public SlabColorOption SelectedBendingHatColor2D
	{
		get
		{
			return gv0HErg1kEE;
		}
		set
		{
			gv0HErg1kEE = value;
			OnPropertyChanged("SelectedBendingHatColor2D");
		}
	}

	public LinePatternElement SelectedBendingBottomLinePattern2D
	{
		get
		{
			return qPCHEXvbZi0;
		}
		set
		{
			qPCHEXvbZi0 = value;
			OnPropertyChanged("SelectedBendingBottomLinePattern2D");
		}
	}

	public LinePatternElement SelectedBendingTopLinePattern2D
	{
		get
		{
			return QIUHE0ijTG0;
		}
		set
		{
			QIUHE0ijTG0 = value;
			OnPropertyChanged("SelectedBendingTopLinePattern2D");
		}
	}

	public LinePatternElement SelectedBendingHatLinePattern2D
	{
		get
		{
			return vYHHE2oPuTA;
		}
		set
		{
			vYHHE2oPuTA = value;
			OnPropertyChanged("SelectedBendingHatLinePattern2D");
		}
	}

	public FamilySymbol SelectedRebarTagType2D
	{
		get
		{
			return TYpHEflJwRK;
		}
		set
		{
			if (TYpHEflJwRK != value)
			{
				TYpHEflJwRK = value;
				OnPropertyChanged("SelectedRebarTagType2D");
			}
		}
	}

	public bool IsAutoTag2D
	{
		get
		{
			return apsHEIsPyeh;
		}
		set
		{
			if (apsHEIsPyeh != value)
			{
				apsHEIsPyeh = value;
				OnPropertyChanged("IsAutoTag2D");
			}
		}
	}

	public bool IsAutoDimHat2D
	{
		get
		{
			return PAEHEyHbo4N;
		}
		set
		{
			if (PAEHEyHbo4N != value)
			{
				PAEHEyHbo4N = value;
				OnPropertyChanged("IsAutoDimHat2D");
			}
		}
	}

	public double DimOffsetHat2D
	{
		get
		{
			return a4wHESCa1gI;
		}
		set
		{
			a4wHESCa1gI = value;
			OnPropertyChanged("DimOffsetHat2D");
		}
	}

	public DimensionType SelectedDimensionType2D
	{
		get
		{
			return HDuHEW1VU6N;
		}
		set
		{
			if (HDuHEW1VU6N != value)
			{
				HDuHEW1VU6N = value;
				OnPropertyChanged("SelectedDimensionType2D");
			}
		}
	}

	public double TagOffsetXBottom2D
	{
		get
		{
			return A0AHE84kKiM;
		}
		set
		{
			A0AHE84kKiM = value;
			OnPropertyChanged("TagOffsetXBottom2D");
		}
	}

	public double TagOffsetYBottom2D
	{
		get
		{
			return IiKHE5SSKph;
		}
		set
		{
			IiKHE5SSKph = value;
			OnPropertyChanged("TagOffsetYBottom2D");
		}
	}

	public double TagOffsetXTop2D
	{
		get
		{
			return hLAHEuU260I;
		}
		set
		{
			hLAHEuU260I = value;
			OnPropertyChanged("TagOffsetXTop2D");
		}
	}

	public double TagOffsetYTop2D
	{
		get
		{
			return a2uHE1SeSwa;
		}
		set
		{
			a2uHE1SeSwa = value;
			OnPropertyChanged("TagOffsetYTop2D");
		}
	}

	public double TagOffsetXHat2D
	{
		get
		{
			return J72HE7KxXnZ;
		}
		set
		{
			J72HE7KxXnZ = value;
			OnPropertyChanged("TagOffsetXHat2D");
		}
	}

	public double TagOffsetYHat2D
	{
		get
		{
			return BJfHEOVm3Vg;
		}
		set
		{
			BJfHEOVm3Vg = value;
			OnPropertyChanged("TagOffsetYHat2D");
		}
	}

	public int LastRebarCount
	{
		[CompilerGenerated]
		get
		{
			return kaFHEqRcYkI;
		}
		[CompilerGenerated]
		private set
		{
			kaFHEqRcYkI = value;
		}
	}

	public int Last2DItemCount
	{
		[CompilerGenerated]
		get
		{
			return JXaHEgWjTLm;
		}
		[CompilerGenerated]
		private set
		{
			JXaHEgWjTLm = value;
		}
	}

	public int LastBendingDetailCount
	{
		[CompilerGenerated]
		get
		{
			return equHEalZIxx;
		}
		[CompilerGenerated]
		private set
		{
			equHEalZIxx = value;
		}
	}

	public int LastSpreadRegionCount
	{
		[CompilerGenerated]
		get
		{
			return FlaHEKfqRUv;
		}
		[CompilerGenerated]
		private set
		{
			FlaHEKfqRUv = value;
		}
	}

	public int LastRebarTagCount
	{
		[CompilerGenerated]
		get
		{
			return IKIHEE6J8LO;
		}
		[CompilerGenerated]
		private set
		{
			IKIHEE6J8LO = value;
		}
	}

	public int Last2DDimensionCount
	{
		[CompilerGenerated]
		get
		{
			return tBlHE4Ma0sU;
		}
		[CompilerGenerated]
		private set
		{
			tBlHE4Ma0sU = value;
		}
	}

	public int Last2DSingleSkippedCount
	{
		[CompilerGenerated]
		get
		{
			return v5LHEoUc68l;
		}
		[CompilerGenerated]
		private set
		{
			v5LHEoUc68l = value;
		}
	}

	public string Last2DWarning
	{
		[CompilerGenerated]
		get
		{
			return beGHEkvBIlP;
		}
		[CompilerGenerated]
		private set
		{
			beGHEkvBIlP = value;
		}
	}

	public bool CanUndoFullSpan => EvGH4sHlhjr.Count > 0;

	public bool CanConfirmRebarDelete => rhNH4HP7cyv.Count > 0;

	public int PendingRebarDeleteCount => rhNH4HP7cyv.Count;

	private nPEdr7ZhccSndCuXHW7F PendingFullSpanSource
	{
		[CompilerGenerated]
		get
		{
			return sQNH4UTRpXS;
		}
		[CompilerGenerated]
		set
		{
			sQNH4UTRpXS = value;
		}
	}

	public Cx8y4pZho8S9ttPqeDNc PendingJoinSource
	{
		[CompilerGenerated]
		get
		{
			return fSNH4LDvgsb;
		}
		[CompilerGenerated]
		private set
		{
			fSNH4LDvgsb = value;
		}
	}

	public RebarInfoSettings CurrentInfoSettings
	{
		[CompilerGenerated]
		get
		{
			return qa6H4Canf6L;
		}
		[CompilerGenerated]
		set
		{
			qa6H4Canf6L = value;
		}
	}

	private static Brush tpNHOIolRUT(byte byte_0, byte byte_1, byte byte_2, byte byte_3)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte_0, byte_1, byte_2, byte_3));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private static Pen sxZHOy4DtB5(Brush brush_18, double double_14, DashStyle dashStyle_0 = null)
	{
		Pen pen = new Pen(brush_18, double_14);
		if (dashStyle_0 != null)
		{
			pen.DashStyle = dashStyle_0;
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	public void peuHOSl3pet()
	{
		nifHKr9J5Sn = true;
	}

	public void IjMHOWBbfDQ()
	{
		rRKHKXnSqZk = null;
		NE9HK040sB4 = null;
		kyLHK2ILv1G = null;
		kpgHKfAlN4y.Clear();
		aoJHKIIR7B1.Clear();
		txRHKyuhxHg = null;
		pEBHKSsKOhs.Clear();
		f73HKWHPFnB.Clear();
		UMlHK83Zubp.Clear();
		zgdHK5hJOqQ.Clear();
		nifHKr9J5Sn = true;
	}

	private IReadOnlyList<(double, Geometry)> dklHO8gL3Tu(SlabDetailingSlab slabDetailingSlab_3)
	{
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		if (txRHKyuhxHg != slabDetailingSlab_3)
		{
			txRHKyuhxHg = slabDetailingSlab_3;
			pEBHKSsKOhs.Clear();
			f73HKWHPFnB.Clear();
			UMlHK83Zubp.Clear();
			zgdHK5hJOqQ.Clear();
			List<List<(double, double)>> list = new List<List<(double, double)>>();
			if (slabDetailingSlab_3.HoleVertices != null)
			{
				list.AddRange(slabDetailingSlab_3.HoleVertices);
			}
			if (slabDetailingSlab_3.Panels != null)
			{
				foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
				{
					if (panel.HoleVertices != null)
					{
						list.AddRange(panel.HoleVertices);
					}
				}
			}
			if (slabDetailingSlab_3.SlabCoverageRegions != null)
			{
				foreach (SlabCoverageRegion slabCoverageRegion in slabDetailingSlab_3.SlabCoverageRegions)
				{
					if (slabCoverageRegion.HoleVertices != null)
					{
						list.AddRange(slabCoverageRegion.HoleVertices);
					}
				}
			}
			List<List<(double, double)>> list2 = new List<List<(double, double)>>();
			foreach (List<(double, double)> XAoZXeW24Rs in list)
			{
				if (XAoZXeW24Rs != null && XAoZXeW24Rs.Count >= 3 && !LJaHa3LlGKc(XAoZXeW24Rs) && !list2.Any((List<(double X, double Y)> existing) => SlabGeometryHelper.niunFX1X3Lb(existing, XAoZXeW24Rs)))
				{
					list2.Add(XAoZXeW24Rs);
				}
			}
			list = list2;
			if (slabDetailingSlab_3.SlabCoverageRegions != null)
			{
				foreach (SlabCoverageRegion slabCoverageRegion2 in slabDetailingSlab_3.SlabCoverageRegions)
				{
					List<(double, double)> boundaryVertices = slabCoverageRegion2.BoundaryVertices;
					if (boundaryVertices != null && boundaryVertices.Count >= 3)
					{
						UMlHK83Zubp.Add((boundaryVertices, boundaryVertices.Min(((double X, double Y) point) => point.X), boundaryVertices.Min(((double X, double Y) point) => point.Y), boundaryVertices.Max(((double X, double Y) point) => point.X), boundaryVertices.Max(((double X, double Y) point) => point.Y)));
					}
				}
			}
			foreach (List<(double, double)> item in list)
			{
				if (item != null && item.Count >= 3 && (!slabDetailingSlab_3.IgnoreSmallHoles || !(SlabGeometryHelper.duMnFrMNSX2(item) <= slabDetailingSlab_3.SmallHoleThreshold)))
				{
					zgdHK5hJOqQ.Add((item, item.Min(((double X, double Y) point) => point.X), item.Min(((double X, double Y) point) => point.Y), item.Max(((double X, double Y) point) => point.X), item.Max(((double X, double Y) point) => point.Y)));
				}
			}
			List<IGrouping<double, SlabCoverageRegion>> list3 = slabDetailingSlab_3.SlabCoverageRegions?.Where((SlabCoverageRegion region) => region.BoundaryVertices != null && region.BoundaryVertices.Count >= 3).GroupBy((SlabCoverageRegion region) => Math.Round(region.ElevationTop, 1)).ToList();
			if (list3 == null || list3.Count <= 0)
			{
				if (slabDetailingSlab_3.Panels == null || slabDetailingSlab_3.Panels.Count <= 0)
				{
					Geometry geometry = null;
					IEnumerable<List<(double, double)>> boundaryLoops = slabDetailingSlab_3.BoundaryLoops;
					foreach (List<(double, double)> item2 in boundaryLoops ?? Enumerable.Empty<List<(double, double)>>())
					{
						Geometry geometry2 = svgHacjYrfM(item2);
						if (geometry2 != null)
						{
							geometry = ((geometry != null) ? Geometry.Combine(geometry, geometry2, GeometryCombineMode.Union, null) : geometry2);
						}
					}
					if (geometry != null)
					{
						geometry = geometry.GetFlattenedPathGeometry();
						((Freezable)geometry).Freeze();
						pEBHKSsKOhs.Add((0.0, geometry));
					}
				}
				else
				{
					foreach (IGrouping<double, SlabPanel> item3 in from panel in slabDetailingSlab_3.Panels
						where panel.BoundaryVertices != null && panel.BoundaryVertices.Count >= 3
						group panel by Math.Round(panel.ElevationTop, 1))
					{
						Geometry geometry3 = null;
						foreach (SlabPanel item4 in item3)
						{
							Geometry geometry4 = svgHacjYrfM(item4.BoundaryVertices);
							if (geometry4 != null)
							{
								geometry3 = ((geometry3 != null) ? Geometry.Combine(geometry3, geometry4, GeometryCombineMode.Union, null) : geometry4);
							}
						}
						if (geometry3 != null)
						{
							geometry3 = geometry3.GetFlattenedPathGeometry();
							((Freezable)geometry3).Freeze();
							pEBHKSsKOhs.Add((item3.Key, geometry3));
						}
					}
				}
			}
			else
			{
				foreach (IGrouping<double, SlabCoverageRegion> item5 in list3)
				{
					Geometry geometry5 = null;
					foreach (SlabCoverageRegion item6 in item5)
					{
						Geometry geometry6 = svgHacjYrfM(item6.BoundaryVertices);
						if (geometry6 != null)
						{
							geometry5 = ((geometry5 != null) ? Geometry.Combine(geometry5, geometry6, GeometryCombineMode.Union, null) : geometry6);
						}
					}
					if (geometry5 == null)
					{
						continue;
					}
					foreach (List<(double, double)> item7 in list)
					{
						if (!slabDetailingSlab_3.IgnoreSmallHoles || !(SlabGeometryHelper.duMnFrMNSX2(item7) <= slabDetailingSlab_3.SmallHoleThreshold))
						{
							Geometry geometry7 = svgHacjYrfM(item7);
							if (geometry7 != null)
							{
								geometry5 = Geometry.Combine(geometry5, geometry7, GeometryCombineMode.Exclude, null);
							}
						}
					}
					geometry5 = geometry5.GetFlattenedPathGeometry();
					((Freezable)geometry5).Freeze();
					pEBHKSsKOhs.Add((item5.Key, geometry5));
				}
			}
			foreach (var pEBHKSsKOh in pEBHKSsKOhs)
			{
				foreach (PathFigure figure in pEBHKSsKOh.Item2.GetFlattenedPathGeometry().Figures)
				{
					List<(double, double)> list4 = new List<(double, double)>();
					Point val = figure.StartPoint;
					double x = val.X;
					val = figure.StartPoint;
					list4.Add((x, val.Y));
					List<(double, double)> list5 = list4;
					foreach (PathSegment segment in figure.Segments)
					{
						if (!(segment is System.Windows.Media.LineSegment lineSegment))
						{
							if (!(segment is PolyLineSegment polyLineSegment))
							{
								continue;
							}
							foreach (Point point in polyLineSegment.Points)
							{
								Point current9 = point;
								list5.Add((current9.X, current9.Y));
							}
						}
						else
						{
							val = lineSegment.Point;
							double x2 = val.X;
							val = lineSegment.Point;
							list5.Add((x2, val.Y));
						}
					}
					if (list5.Count >= 3)
					{
						f73HKWHPFnB.Add(list5);
					}
				}
			}
			return pEBHKSsKOhs;
		}
		return pEBHKSsKOhs;
		bool LJaHa3LlGKc(List<(double, double)> list_9)
		{
			if (list_9 == null || list_9.Count < 3 || OfvHaTycD1n(list_9) || slabDetailingSlab_3.BeamGeometries == null || slabDetailingSlab_3.BeamGeometries.Count == 0)
			{
				return false;
			}
			Geometry geometry8 = svgHacjYrfM(list_9);
			if (geometry8 == null)
			{
				return false;
			}
			double num = Math.Abs(geometry8.GetArea());
			if (!(num >= 1.0))
			{
				return false;
			}
			double num2 = list_9.Min(((double X, double Y) point) => point.X);
			double num3 = list_9.Max(((double X, double Y) point) => point.X);
			double num4 = list_9.Min(((double X, double Y) point) => point.Y);
			double num5 = list_9.Max(((double X, double Y) point) => point.Y);
			for (int num6 = 0; num6 < slabDetailingSlab_3.BeamGeometries.Count; num6++)
			{
				List<(double, double)> list6 = slabDetailingSlab_3.BeamGeometries[num6];
				if (list6 != null && list6.Count >= 3)
				{
					double num7;
					double num8;
					double num9;
					double num10;
					if (HakHEA8ppeC == null || num6 >= HakHEA8ppeC.Length)
					{
						num7 = list6.Min(((double X, double Y) point) => point.X);
						num8 = list6.Min(((double X, double Y) point) => point.Y);
						num9 = list6.Max(((double X, double Y) point) => point.X);
						num10 = list6.Max(((double X, double Y) point) => point.Y);
					}
					else
					{
						ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = HakHEA8ppeC[num6];
						num7 = ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
						num8 = ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
						num9 = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc;
						num10 = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF;
					}
					if (!(num9 < num2) && !(num7 > num3) && !(num10 < num4) && !(num8 > num5))
					{
						Geometry geometry9 = svgHacjYrfM(list6);
						if (geometry9 != null && Math.Abs(Geometry.Combine(geometry8, geometry9, GeometryCombineMode.Intersect, null).GetArea()) >= num * 0.8)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		bool OfvHaTycD1n(List<(double, double)> list_9)
		{
			if (slabDetailingSlab_3.IgnoredOpeningVertices == null)
			{
				return false;
			}
			return slabDetailingSlab_3.IgnoredOpeningVertices.Any((List<(double X, double Y)> opening) => SlabGeometryHelper.niunFX1X3Lb(list_9, opening));
		}
	}

	private List<double> kSyHO5tB5Ik(SlabDetailingSlab slabDetailingSlab_3, double double_14, bool bool_28)
	{
		dklHO8gL3Tu(slabDetailingSlab_3);
		List<double> list = new List<double>();
		foreach (List<(double, double)> item in f73HKWHPFnB)
		{
			list.AddRange(p1SHqDNeKS0(item, double_14, bool_28));
		}
		List<double> list2 = new List<double>();
		foreach (double item2 in list.OrderBy((double value) => value))
		{
			if (list2.Count == 0 || Math.Abs(item2 - list2.Last()) > 0.5)
			{
				list2.Add(item2);
			}
		}
		return list2;
	}

	private bool hQsHOuTBVch(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15)
	{
		if (slabDetailingSlab_3.SlabCoverageRegions == null || slabDetailingSlab_3.SlabCoverageRegions.Count == 0)
		{
			return false;
		}
		dklHO8gL3Tu(slabDetailingSlab_3);
		foreach (var item in zgdHK5hJOqQ)
		{
			if (!(double_14 < item.Item2) && !(double_14 > item.Item4) && !(double_15 < item.Item3) && !(double_15 > item.Item5) && SlabGeometryHelper.mLLnF6i8R1h(double_14, double_15, item.Item1))
			{
				return false;
			}
		}
		foreach (var item2 in UMlHK83Zubp)
		{
			if (!(double_14 < item2.Item2) && !(double_14 > item2.Item4) && !(double_15 < item2.Item3) && double_15 <= item2.Item5 && SlabGeometryHelper.mLLnF6i8R1h(double_14, double_15, item2.Item1))
			{
				return true;
			}
		}
		return false;
	}

	private Geometry ID8HO1u2BoW(SlabDetailingSlab slabDetailingSlab_3)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		Geometry geometry;
		object obj;
		if (rRKHKXnSqZk != slabDetailingSlab_3 || NE9HK040sB4 == null)
		{
			geometry = null;
			List<List<(double, double)>> list = new List<List<(double, double)>>();
			list.AddRange(slabDetailingSlab_3.BoundaryLoops.Where((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3));
			list.AddRange(slabDetailingSlab_3.BeamGeometries.Where((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3));
			list.AddRange(slabDetailingSlab_3.ColumnGeometries.Where((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3));
			list.AddRange(slabDetailingSlab_3.WallGeometries.Where((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3));
			foreach (List<(double, double)> item in list)
			{
				StreamGeometry streamGeometry = new StreamGeometry
				{
					FillRule = FillRule.Nonzero
				};
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(new Point(item[0].Item1, item[0].Item2), isFilled: true, isClosed: true);
					for (int num = 1; num < item.Count; num++)
					{
						streamGeometryContext.LineTo(new Point(item[num].Item1, item[num].Item2), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry).Freeze();
				geometry = ((geometry != null) ? ((Geometry)Geometry.Combine(geometry, streamGeometry, GeometryCombineMode.Union, null)) : ((Geometry)streamGeometry));
			}
			rRKHKXnSqZk = slabDetailingSlab_3;
			aoJHKIIR7B1.Clear();
			if (geometry == null)
			{
				obj = null;
			}
			else
			{
				obj = geometry.GetFlattenedPathGeometry();
				if (obj != null)
				{
					goto IL_0198;
				}
			}
			obj = Geometry.Empty;
			goto IL_0198;
		}
		return (Geometry)NE9HK040sB4;
		IL_01ea:
		object obj2;
		PathFigure pathFigure = (PathFigure)obj2;
		kpgHKfAlN4y.Clear();
		PathFigure pathFigure2 = ((pathFigure != null) ? new PathGeometry(new PathFigure[1] { pathFigure.Clone() }).GetFlattenedPathGeometry().Figures.FirstOrDefault() : null);
		if (pathFigure2 != null)
		{
			List<(double, double)> list2 = kpgHKfAlN4y;
			Point val = pathFigure2.StartPoint;
			double x = val.X;
			val = pathFigure2.StartPoint;
			list2.Add((x, val.Y));
			foreach (PathSegment segment in pathFigure2.Segments)
			{
				if (segment is System.Windows.Media.LineSegment lineSegment)
				{
					List<(double, double)> list3 = kpgHKfAlN4y;
					val = lineSegment.Point;
					double x2 = val.X;
					val = lineSegment.Point;
					list3.Add((x2, val.Y));
				}
				else
				{
					if (!(segment is PolyLineSegment polyLineSegment))
					{
						continue;
					}
					foreach (Point point in polyLineSegment.Points)
					{
						Point current3 = point;
						kpgHKfAlN4y.Add((current3.X, current3.Y));
					}
				}
			}
		}
		ah5HO79rTWU(kpgHKfAlN4y);
		if (kpgHKfAlN4y.Count < 3)
		{
			NE9HK040sB4 = Geometry.Empty;
		}
		else
		{
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(new Point(kpgHKfAlN4y[0].Item1, kpgHKfAlN4y[0].Item2), isFilled: true, isClosed: true);
				for (int num2 = 1; num2 < kpgHKfAlN4y.Count; num2++)
				{
					streamGeometryContext2.LineTo(new Point(kpgHKfAlN4y[num2].Item1, kpgHKfAlN4y[num2].Item2), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry2).Freeze();
			NE9HK040sB4 = streamGeometry2;
		}
		((Freezable)NE9HK040sB4).Freeze();
		return (Geometry)NE9HK040sB4;
		IL_0198:
		kyLHK2ILv1G = obj;
		((Freezable)kyLHK2ILv1G).Freeze();
		object obj3;
		if (geometry != null)
		{
			obj3 = geometry.GetOutlinedPathGeometry();
			if (obj3 != null)
			{
				obj2 = ((PathGeometry)obj3).Figures.OrderByDescending((PathFigure figure) =>
				{
					//IL_000f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0014: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0030: Unknown result type (might be due to invalid IL or missing references)
					Rect bounds = new PathGeometry(new PathFigure[1] { figure }).Bounds;
					double width = bounds.Width;
					bounds = new PathGeometry(new PathFigure[1] { figure }).Bounds;
					return width * bounds.Height;
				}).FirstOrDefault();
				goto IL_01ea;
			}
		}
		else
		{
			obj3 = null;
		}
		obj2 = null;
		goto IL_01ea;
	}

	private static void ah5HO79rTWU(List<(double, double)> list_9)
	{
		for (int num = list_9.Count - 1; num > 0; num--)
		{
			if (rG6HaZyTgGj(list_9[num], list_9[num - 1]))
			{
				list_9.RemoveAt(num);
			}
		}
		if (list_9.Count > 1 && rG6HaZyTgGj(list_9[0], list_9[list_9.Count - 1]))
		{
			list_9.RemoveAt(list_9.Count - 1);
		}
		bool flag;
		do
		{
			flag = false;
			for (int i = 1; i + 1 < list_9.Count; i++)
			{
				if (rG6HaZyTgGj(list_9[i - 1], list_9[i + 1]))
				{
					list_9.RemoveAt(i + 1);
					list_9.RemoveAt(i);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			for (int j = 0; j < list_9.Count - 2; j++)
			{
				if (flag)
				{
					break;
				}
				for (int k = j + 2; k < list_9.Count; k++)
				{
					if (rG6HaZyTgGj(list_9[j], list_9[k]))
					{
						double num2 = 0.0;
						for (int l = j; l < k; l++)
						{
							num2 += list_9[l].Item1 * list_9[l + 1].Item2 - list_9[l + 1].Item1 * list_9[l].Item2;
						}
						if (!(Math.Abs(num2) > 2.0))
						{
							list_9.RemoveRange(j + 1, k - j);
							flag = true;
							break;
						}
					}
				}
			}
		}
		while (flag && list_9.Count >= 3);
	}

	private (double, double)? N82HOO4V2yG(SlabDetailingSlab slabDetailingSlab_3, double double_14, bool bool_28, double double_15)
	{
		foreach (var item in YwBHOq8k6c6(slabDetailingSlab_3, double_15, bool_28))
		{
			if (double_14 >= item.Item1 - 1.0 && !(double_14 > item.Item2 + 1.0))
			{
				return item;
			}
		}
		return null;
	}

	private List<(double, double)> YwBHOq8k6c6(SlabDetailingSlab slabDetailingSlab_3, double double_14, bool bool_28)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		ID8HO1u2BoW(slabDetailingSlab_3);
		(bool, long) key = (bool_28, (long)Math.Round(double_14 * 10.0));
		if (!aoJHKIIR7B1.TryGetValue(key, out var value))
		{
			List<(double, double)> list = new List<(double, double)>();
			if (kyLHK2ILv1G == null || kyLHK2ILv1G == Geometry.Empty)
			{
				return list;
			}
			List<double> list2 = new List<double>();
			foreach (PathFigure figure in ((Geometry)kyLHK2ILv1G).GetFlattenedPathGeometry().Figures)
			{
				List<(double, double)> list3 = new List<(double, double)>();
				Point val = figure.StartPoint;
				double x = val.X;
				val = figure.StartPoint;
				list3.Add((x, val.Y));
				List<(double, double)> list4 = list3;
				foreach (PathSegment segment in figure.Segments)
				{
					if (!(segment is System.Windows.Media.LineSegment lineSegment))
					{
						if (!(segment is PolyLineSegment polyLineSegment))
						{
							continue;
						}
						foreach (Point point in polyLineSegment.Points)
						{
							Point current3 = point;
							list4.Add((current3.X, current3.Y));
						}
					}
					else
					{
						val = lineSegment.Point;
						double x2 = val.X;
						val = lineSegment.Point;
						list4.Add((x2, val.Y));
					}
				}
				if (list4.Count >= 3)
				{
					list2.AddRange(p1SHqDNeKS0(list4, double_14, bool_28));
				}
			}
			List<double> list5 = new List<double>();
			foreach (double item in list2.OrderBy((double result) => result))
			{
				if (list5.Count == 0 || Math.Abs(item - list5.Last()) > 0.5)
				{
					list5.Add(item);
				}
			}
			for (int num = 0; num + 1 < list5.Count; num++)
			{
				double num2 = list5[num];
				double num3 = list5[num + 1];
				if (!(num3 - num2 > 1.0))
				{
					continue;
				}
				double num4 = (num2 + num3) / 2.0;
				Point hitPoint = ((!bool_28) ? new Point(double_14, num4) : new Point(num4, double_14));
				if (((Geometry)kyLHK2ILv1G).FillContains(hitPoint, 0.5, ToleranceType.Absolute))
				{
					if (list.Count <= 0 || !(num2 - list.Last().Item2 <= 1.0))
					{
						list.Add((num2, num3));
					}
					else
					{
						list[list.Count - 1] = (list.Last().Item1, num3);
					}
				}
			}
			aoJHKIIR7B1[key] = list;
			return list;
		}
		return value;
	}

	private void jjbHOgeOpf3(SlabDetailingSlab slabDetailingSlab_3, double double_14, bool bool_28, List<(double, double)> list_9)
	{
		if (kpgHKfAlN4y.Count < 3)
		{
			ID8HO1u2BoW(slabDetailingSlab_3);
		}
		if (kpgHKfAlN4y.Count < 3)
		{
			return;
		}
		List<(double, double)> list = YwBHOq8k6c6(slabDetailingSlab_3, double_14, bool_28);
		List<(double, double)> list2 = new List<(double, double)>();
		foreach (var item in list_9)
		{
			foreach (var item2 in list)
			{
				double num = Math.Max(item.Item1, item2.Item1);
				double num2 = Math.Min(item.Item2, item2.Item2);
				if (num2 - num >= 50.0)
				{
					list2.Add((num, num2));
				}
			}
		}
		list_9.Clear();
		list_9.AddRange(list2);
	}

	public void UpdateCanvas()
	{
		if (PlanetCanvas == null || ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null)
		{
			return;
		}
		SlabDetailingSlab model = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		double actualWidth = PlanetCanvas.ActualWidth;
		double actualHeight = PlanetCanvas.ActualHeight;
		if (actualWidth == 0.0 || actualHeight == 0.0)
		{
			return;
		}
		double num = double.MaxValue;
		double b30ZXjoyNnV = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MinValue;
		List<(double, double)> list = model.BoundaryVertices.ToList();
		foreach (List<(double, double)> boundaryLoop in model.BoundaryLoops)
		{
			list.AddRange(boundaryLoop);
		}
		foreach (List<(double, double)> beamGeometry in model.BeamGeometries)
		{
			list.AddRange(beamGeometry);
		}
		if (ShowGrids && model.Grids != null)
		{
			foreach (SlabGridLine grid in model.Grids)
			{
				list.Add((grid.X1, grid.Y1));
				list.Add((grid.X2, grid.Y2));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (var item in list)
		{
			if (!(item.Item1 >= num))
			{
				(num, _) = item;
			}
			if (!(item.Item1 <= num2))
			{
				(num2, _) = item;
			}
			if (!(item.Item2 >= b30ZXjoyNnV))
			{
				b30ZXjoyNnV = item.Item2;
			}
			if (item.Item2 > num3)
			{
				num3 = item.Item2;
			}
		}
		double num4 = num2 - num;
		double pcAZXmu3FYp = num3 - b30ZXjoyNnV;
		if (!(num4 > 0.0))
		{
			num4 = 1000.0;
		}
		if (!(pcAZXmu3FYp > 0.0))
		{
			pcAZXmu3FYp = 1000.0;
		}
		double num5 = 40.0;
		double val = (actualWidth - 80.0) / num4;
		double val2 = (actualHeight - 80.0) / pcAZXmu3FYp;
		double iwfZXNmioqI = Math.Min(val, val2);
		if (!(iwfZXNmioqI > 0.0))
		{
			iwfZXNmioqI = 0.1;
		}
		double sTGZXTo6erN = num5 + (actualWidth - 2.0 * num5 - num4 * iwfZXNmioqI) / 2.0 - num * iwfZXNmioqI;
		double yTSZXxKRlyc = num5 + (actualHeight - 2.0 * num5 - pcAZXmu3FYp * iwfZXNmioqI) / 2.0;
		X7tHEMmwJpQ = iwfZXNmioqI;
		guIHE9RdmsM = sTGZXTo6erN;
		z3wHExVlVNn = yTSZXxKRlyc;
		ipqHEmyA5AE = pcAZXmu3FYp;
		MsYHEjHRVoH = b30ZXjoyNnV;
		Func<double, double> WHBZX33Ch4H = (double y) => yTSZXxKRlyc + (pcAZXmu3FYp - (y - b30ZXjoyNnV)) * iwfZXNmioqI;
		mxrHq3Xgyef(model);
		double Jk4ZXPXmLNA = VisualTreeHelper.GetDpi(PlanetCanvas).PixelsPerDip;
		double jaLZXZWqrAD = ((ZoomLevel <= 0.1) ? 1.0 : ZoomLevel);
		PlanetCanvas.Redraw((DrawingContext dc) =>
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_0458: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0620: Unknown result type (might be due to invalid IL or missing references)
			//IL_076e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0539: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
			//IL_0891: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f69: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fb1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fd5: Unknown result type (might be due to invalid IL or missing references)
			//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ff0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ffc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ffe: Unknown result type (might be due to invalid IL or missing references)
			//IL_13f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1424: Unknown result type (might be due to invalid IL or missing references)
			//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c20: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
			//IL_1120: Unknown result type (might be due to invalid IL or missing references)
			//IL_114c: Unknown result type (might be due to invalid IL or missing references)
			//IL_133f: Unknown result type (might be due to invalid IL or missing references)
			//IL_136b: Unknown result type (might be due to invalid IL or missing references)
			//IL_126d: Unknown result type (might be due to invalid IL or missing references)
			//IL_11eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_1157: Unknown result type (might be due to invalid IL or missing references)
			//IL_1159: Unknown result type (might be due to invalid IL or missing references)
			//IL_11f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_129e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1222: Unknown result type (might be due to invalid IL or missing references)
			//IL_1227: Unknown result type (might be due to invalid IL or missing references)
			//IL_122f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cc2: Unknown result type (might be due to invalid IL or missing references)
			//IL_119f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cc7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
			if (ShowGrids && model.Grids != null && model.Grids.Count > 0)
			{
				V31HOKh4PF7(dc, model, iwfZXNmioqI, sTGZXTo6erN, WHBZX33Ch4H, jaLZXZWqrAD, Jk4ZXPXmLNA);
			}
			StreamGeometry streamGeometry = new StreamGeometry
			{
				FillRule = FillRule.EvenOdd
			};
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				foreach (List<(double, double)> boundaryLoop2 in model.BoundaryLoops)
				{
					if (boundaryLoop2.Count >= 3)
					{
						streamGeometryContext.BeginFigure(new Point(sTGZXTo6erN + boundaryLoop2[0].Item1 * iwfZXNmioqI, WHBZX33Ch4H(boundaryLoop2[0].Item2)), isFilled: true, isClosed: true);
						for (int i = 1; i < boundaryLoop2.Count; i++)
						{
							streamGeometryContext.LineTo(new Point(sTGZXTo6erN + boundaryLoop2[i].Item1 * iwfZXNmioqI, WHBZX33Ch4H(boundaryLoop2[i].Item2)), isStroked: true, isSmoothJoin: false);
						}
					}
				}
			}
			((Freezable)streamGeometry).Freeze();
			if (ShowSlabs)
			{
				dc.DrawGeometry(okFHarh57Ey, pnbHaXBCcPY, streamGeometry);
			}
			StreamGeometry streamGeometry2 = new StreamGeometry();
			StreamGeometry streamGeometry3 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				using StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open();
				foreach (SlabPanel item2 in (!ShowSlabs) ? Enumerable.Empty<SlabPanel>() : model.Panels.Where((SlabPanel item) => !item.IsCantileverRegion))
				{
					if (item2.BoundaryVertices.Count != 0)
					{
						StreamGeometryContext streamGeometryContext4 = ((!SelectedPanelsForMerging.Contains(item2)) ? streamGeometryContext2 : streamGeometryContext3);
						streamGeometryContext4.BeginFigure(new Point(sTGZXTo6erN + item2.BoundaryVertices[0].X * iwfZXNmioqI, WHBZX33Ch4H(item2.BoundaryVertices[0].Y)), isFilled: true, isClosed: true);
						for (int num6 = 1; num6 < item2.BoundaryVertices.Count; num6++)
						{
							streamGeometryContext4.LineTo(new Point(sTGZXTo6erN + item2.BoundaryVertices[num6].X * iwfZXNmioqI, WHBZX33Ch4H(item2.BoundaryVertices[num6].Y)), isStroked: true, isSmoothJoin: false);
						}
					}
				}
			}
			((Freezable)streamGeometry2).Freeze();
			((Freezable)streamGeometry3).Freeze();
			dc.DrawGeometry(g9VHa0qCEBT, oWpHafW8tMS, streamGeometry2);
			dc.DrawGeometry(QDZHa2rhunN, pLwHaIc0WA2, streamGeometry3);
			foreach (SlabPanel item3 in (!ShowSlabs) ? Enumerable.Empty<SlabPanel>() : model.Panels.Where((SlabPanel item) => !item.IsCantileverRegion))
			{
				if (item3.BoundaryVertices.Count > 0)
				{
					double num7 = item3.BoundaryVertices.Average(((double X, double Y) v) => v.X);
					double arg = item3.BoundaryVertices.Average(((double X, double Y) v) => v.Y);
					double value = item3.BaseElevation * 304.8 + item3.ElevationTop;
					if (ShowPanelNames)
					{
						System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText($"{value:F0}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, iX6HK60CFV7, 7.0 / jaLZXZWqrAD, Brushes.DeepSkyBlue, Jk4ZXPXmLNA);
						dc.DrawText(formattedText, new Point(sTGZXTo6erN + num7 * iwfZXNmioqI - formattedText.Width / 2.0, WHBZX33Ch4H(arg) + 12.0));
					}
				}
				if (item3.HoleVertices != null)
				{
					foreach (List<(double, double)> holeVertex in item3.HoleVertices)
					{
						StreamGeometry streamGeometry4 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext5 = streamGeometry4.Open())
						{
							if (holeVertex.Count > 0)
							{
								streamGeometryContext5.BeginFigure(new Point(sTGZXTo6erN + holeVertex[0].Item1 * iwfZXNmioqI, WHBZX33Ch4H(holeVertex[0].Item2)), isFilled: true, isClosed: true);
								for (int num8 = 1; num8 < holeVertex.Count; num8++)
								{
									streamGeometryContext5.LineTo(new Point(sTGZXTo6erN + holeVertex[num8].Item1 * iwfZXNmioqI, WHBZX33Ch4H(holeVertex[num8].Item2)), isStroked: true, isSmoothJoin: false);
								}
							}
						}
						((Freezable)streamGeometry4).Freeze();
						dc.DrawGeometry(null, hn8HaS1TuBb, streamGeometry4);
					}
				}
				if (item3.BoundaryVertices.Count > 0 && ShowPanelNames)
				{
					double num9 = item3.BoundaryVertices.Average(((double X, double Y) p) => p.X);
					double arg2 = item3.BoundaryVertices.Average(((double X, double Y) p) => p.Y);
					System.Windows.Media.FormattedText formattedText2 = new System.Windows.Media.FormattedText(item3.Mark, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, hIWHKwXShf4, 14.0 / jaLZXZWqrAD, Brushes.Tomato, Jk4ZXPXmLNA);
					Point val3 = new Point(sTGZXTo6erN + num9 * iwfZXNmioqI - formattedText2.Width / 2.0, WHBZX33Ch4H(arg2) - formattedText2.Height / 2.0);
					dc.DrawRectangle(qcUHayujLJv, null, new Rect(val3, new Size(formattedText2.Width, formattedText2.Height)));
					dc.DrawText(formattedText2, val3);
				}
			}
			if (ShowOpenings)
			{
				List<List<(double, double)>> AQyZXDfswnL = new List<List<(double, double)>>();
				Action<List<List<(double, double)>>> action = (List<List<(double X, double Y)>> src) =>
				{
					if (src != null)
					{
						foreach (List<(double, double)> y0nZXvUjQwC in src)
						{
							if (y0nZXvUjQwC != null && y0nZXvUjQwC.Count >= 3 && !AQyZXDfswnL.Any((List<(double X, double Y)> p) => SlabGeometryHelper.niunFX1X3Lb(p, y0nZXvUjQwC)))
							{
								AQyZXDfswnL.Add(y0nZXvUjQwC);
							}
						}
					}
				};
				action(model.HoleVertices);
				action(model.IgnoredOpeningVertices);
				foreach (SlabPanel panel in model.Panels)
				{
					action(panel.HoleVertices);
				}
				foreach (List<(double, double)> item4 in AQyZXDfswnL)
				{
					bool flag = model.IgnoreSmallHoles && SlabGeometryHelper.duMnFrMNSX2(item4) <= model.SmallHoleThreshold;
					StreamGeometry streamGeometry5 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext6 = streamGeometry5.Open())
					{
						streamGeometryContext6.BeginFigure(new Point(sTGZXTo6erN + item4[0].Item1 * iwfZXNmioqI, WHBZX33Ch4H(item4[0].Item2)), isFilled: true, isClosed: true);
						for (int num10 = 1; num10 < item4.Count; num10++)
						{
							streamGeometryContext6.LineTo(new Point(sTGZXTo6erN + item4[num10].Item1 * iwfZXNmioqI, WHBZX33Ch4H(item4[num10].Item2)), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry5).Freeze();
					dc.DrawGeometry((!flag) ? nDKHa1aoWMw : SEWHa7gq0iw, flag ? gsjHaW7uoP2 : GdcHa88dJop, streamGeometry5);
					double num11 = item4.Min(((double X, double Y) v) => v.X);
					double num12 = item4.Max(((double X, double Y) v) => v.X);
					double arg3 = item4.Min(((double X, double Y) v) => v.Y);
					double arg4 = item4.Max(((double X, double Y) v) => v.Y);
					Point point = new Point(sTGZXTo6erN + num11 * iwfZXNmioqI, WHBZX33Ch4H(arg3));
					Point point2 = new Point(sTGZXTo6erN + num12 * iwfZXNmioqI, WHBZX33Ch4H(arg4));
					Point point3 = new Point(sTGZXTo6erN + num11 * iwfZXNmioqI, WHBZX33Ch4H(arg4));
					Point point4 = new Point(sTGZXTo6erN + num12 * iwfZXNmioqI, WHBZX33Ch4H(arg3));
					Pen pen = (flag ? HSgHaqyTNPb : QtEHaOVLBm7);
					dc.PushClip(streamGeometry5);
					dc.DrawLine(pen, point, point2);
					dc.DrawLine(pen, point3, point4);
					dc.Pop();
				}
			}
			StreamGeometry streamGeometry6 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext7 = streamGeometry6.Open())
			{
				foreach (List<(double, double)> beamGeometry2 in model.BeamGeometries)
				{
					if (beamGeometry2.Count >= 2)
					{
						streamGeometryContext7.BeginFigure(new Point(sTGZXTo6erN + beamGeometry2[0].Item1 * iwfZXNmioqI, WHBZX33Ch4H(beamGeometry2[0].Item2)), isFilled: true, isClosed: true);
						for (int num13 = 1; num13 < beamGeometry2.Count; num13++)
						{
							streamGeometryContext7.LineTo(new Point(sTGZXTo6erN + beamGeometry2[num13].Item1 * iwfZXNmioqI, WHBZX33Ch4H(beamGeometry2[num13].Item2)), isStroked: true, isSmoothJoin: false);
						}
					}
				}
			}
			((Freezable)streamGeometry6).Freeze();
			if (ShowBeams)
			{
				dc.DrawGeometry(mkBHagA1SfK, bsjHaav9NAi, streamGeometry6);
			}
			StreamGeometry streamGeometry7 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext8 = streamGeometry7.Open())
			{
				foreach (List<(double, double)> columnGeometry in model.ColumnGeometries)
				{
					if (columnGeometry.Count >= 2)
					{
						streamGeometryContext8.BeginFigure(new Point(sTGZXTo6erN + columnGeometry[0].Item1 * iwfZXNmioqI, WHBZX33Ch4H(columnGeometry[0].Item2)), isFilled: true, isClosed: true);
						for (int num14 = 1; num14 < columnGeometry.Count; num14++)
						{
							streamGeometryContext8.LineTo(new Point(sTGZXTo6erN + columnGeometry[num14].Item1 * iwfZXNmioqI, WHBZX33Ch4H(columnGeometry[num14].Item2)), isStroked: true, isSmoothJoin: false);
						}
					}
				}
			}
			((Freezable)streamGeometry7).Freeze();
			if (ShowColumns)
			{
				dc.DrawGeometry(FcrHaKsrKfY, iYmHaEhotDB, streamGeometry7);
			}
			StreamGeometry streamGeometry8 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext9 = streamGeometry8.Open())
			{
				foreach (List<(double, double)> wallGeometry in model.WallGeometries)
				{
					if (wallGeometry.Count >= 2)
					{
						streamGeometryContext9.BeginFigure(new Point(sTGZXTo6erN + wallGeometry[0].Item1 * iwfZXNmioqI, WHBZX33Ch4H(wallGeometry[0].Item2)), isFilled: true, isClosed: true);
						for (int num15 = 1; num15 < wallGeometry.Count; num15++)
						{
							streamGeometryContext9.LineTo(new Point(sTGZXTo6erN + wallGeometry[num15].Item1 * iwfZXNmioqI, WHBZX33Ch4H(wallGeometry[num15].Item2)), isStroked: true, isSmoothJoin: false);
						}
					}
				}
			}
			((Freezable)streamGeometry8).Freeze();
			if (ShowWalls)
			{
				dc.DrawGeometry(jndHa4w9WGt, KitHao43S6w, streamGeometry8);
			}
			if (ShowOuterBoundary)
			{
				MatrixTransform transform = new MatrixTransform(iwfZXNmioqI, 0.0, 0.0, 0.0 - iwfZXNmioqI, sTGZXTo6erN, yTSZXxKRlyc + (pcAZXmu3FYp + b30ZXjoyNnV) * iwfZXNmioqI);
				foreach (var item5 in dklHO8gL3Tu(model))
				{
					PathGeometry pathGeometry = item5.Item2.GetOutlinedPathGeometry().Clone();
					pathGeometry.Transform = transform;
					((Freezable)pathGeometry).Freeze();
					dc.DrawGeometry(null, UR6HauXUICb, pathGeometry);
				}
				Geometry geometry = ID8HO1u2BoW(model).Clone();
				geometry.Transform = transform;
				((Freezable)geometry).Freeze();
				dc.DrawGeometry(null, o4UHa5DEngM, geometry);
			}
			if (ShowTopPreview && model.IsCreateTopAdd)
			{
				if (nifHKr9J5Sn)
				{
					PhKHgo5OMtW();
					nifHKr9J5Sn = false;
				}
				vtyHOFbXnsr(dc, iwfZXNmioqI, sTGZXTo6erN, yTSZXxKRlyc, pcAZXmu3FYp, b30ZXjoyNnV);
				guHHOpJugXP(dc, iwfZXNmioqI, sTGZXTo6erN, yTSZXxKRlyc, pcAZXmu3FYp, b30ZXjoyNnV);
				if (ShowTopDistributionPreview && model.IsCreateTopAddDistribution)
				{
					hKLHOddAtMy(dc, iwfZXNmioqI, sTGZXTo6erN, yTSZXxKRlyc, pcAZXmu3FYp, b30ZXjoyNnV);
				}
			}
			if (ShowTopLayerPreview && model.IsCreateTop)
			{
				qWQHO4K2oLV(dc, iwfZXNmioqI, sTGZXTo6erN, yTSZXxKRlyc, pcAZXmu3FYp, b30ZXjoyNnV);
			}
			if (ShowBottomPreview && model.IsCreateBottom)
			{
				PsSHOEXcsm5(dc, iwfZXNmioqI, sTGZXTo6erN, yTSZXxKRlyc, pcAZXmu3FYp, b30ZXjoyNnV);
			}
			if (rhNH4HP7cyv.Count > 0)
			{
				foreach (q03sfFZhuG29ZnGMyfGf item6 in from item in S2tHgsINNBK()
					where rhNH4HP7cyv.Any((q03sfFZhuG29ZnGMyfGf selected) => selected.SelectionKey == item.SelectionKey)
					select item)
				{
					Point point5 = ((!item6.ForX) ? new Point(sTGZXTo6erN + item6.DrawCoord * iwfZXNmioqI, WHBZX33Ch4H(item6.DrawStart)) : new Point(sTGZXTo6erN + item6.DrawStart * iwfZXNmioqI, WHBZX33Ch4H(item6.DrawCoord)));
					Point point6 = ((!item6.ForX) ? new Point(sTGZXTo6erN + item6.DrawCoord * iwfZXNmioqI, WHBZX33Ch4H(item6.DrawEnd)) : new Point(sTGZXTo6erN + item6.DrawEnd * iwfZXNmioqI, WHBZX33Ch4H(item6.DrawCoord)));
					dc.DrawLine(lHjHaY7gKrR, point5, point6);
				}
			}
			if (PendingJoinSource != null)
			{
				Cx8y4pZho8S9ttPqeDNc pendingJoinSource = PendingJoinSource;
				Point point7;
				Point point8;
				if (!pendingJoinSource.ForX)
				{
					point7 = new Point(sTGZXTo6erN + pendingJoinSource.DrawCoord * iwfZXNmioqI, WHBZX33Ch4H(pendingJoinSource.DrawStart));
					point8 = new Point(sTGZXTo6erN + pendingJoinSource.DrawCoord * iwfZXNmioqI, WHBZX33Ch4H(pendingJoinSource.DrawEnd));
				}
				else
				{
					point7 = new Point(sTGZXTo6erN + pendingJoinSource.DrawStart * iwfZXNmioqI, WHBZX33Ch4H(pendingJoinSource.DrawCoord));
					point8 = new Point(sTGZXTo6erN + pendingJoinSource.DrawEnd * iwfZXNmioqI, WHBZX33Ch4H(pendingJoinSource.DrawCoord));
				}
				dc.DrawLine(lHjHaY7gKrR, point7, point8);
			}
			if (PendingFullSpanSource != null)
			{
				nPEdr7ZhccSndCuXHW7F pendingFullSpanSource = PendingFullSpanSource;
				Point point9;
				Point point10;
				if (!pendingFullSpanSource.ForX)
				{
					point9 = new Point(sTGZXTo6erN + pendingFullSpanSource.DrawCoord * iwfZXNmioqI, WHBZX33Ch4H(pendingFullSpanSource.DrawStart));
					point10 = new Point(sTGZXTo6erN + pendingFullSpanSource.DrawCoord * iwfZXNmioqI, WHBZX33Ch4H(pendingFullSpanSource.DrawEnd));
				}
				else
				{
					point9 = new Point(sTGZXTo6erN + pendingFullSpanSource.DrawStart * iwfZXNmioqI, WHBZX33Ch4H(pendingFullSpanSource.DrawCoord));
					point10 = new Point(sTGZXTo6erN + pendingFullSpanSource.DrawEnd * iwfZXNmioqI, WHBZX33Ch4H(pendingFullSpanSource.DrawCoord));
				}
				dc.DrawLine(oArHad8hxC7, point9, point10);
				double num16 = ((!pendingFullSpanSource.SourceAtStart) ? pendingFullSpanSource.DrawEnd : pendingFullSpanSource.DrawStart);
				Point center = (pendingFullSpanSource.ForX ? new Point(sTGZXTo6erN + num16 * iwfZXNmioqI, WHBZX33Ch4H(pendingFullSpanSource.DrawCoord)) : new Point(sTGZXTo6erN + pendingFullSpanSource.DrawCoord * iwfZXNmioqI, WHBZX33Ch4H(num16)));
				dc.DrawEllipse(Brushes.Yellow, null, center, 2.5, 2.5);
			}
			JdHHOa5XGUh(dc, model, Jk4ZXPXmLNA);
		});
	}

	private void JdHHOa5XGUh(DrawingContext drawingContext_0, SlabDetailingSlab slabDetailingSlab_3, double double_14)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass86_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass86_0();
		CS_0024_003C_003E8__locals9.slab = slabDetailingSlab_3;
		CS_0024_003C_003E8__locals9.ELOZXQ5oFNo = double_14;
		List<System.Windows.Media.FormattedText> list = new string[3]
		{
			CS_0024_003C_003E8__locals9.yNxZXh6OU6k("Dưới", SlabRebarLayer.Bottom, CS_0024_003C_003E8__locals9.slab.IsCreateBottom),
			CS_0024_003C_003E8__locals9.yNxZXh6OU6k("Trên", SlabRebarLayer.Top, CS_0024_003C_003E8__locals9.slab.IsCreateTop),
			CS_0024_003C_003E8__locals9.yNxZXh6OU6k("Mũ", SlabRebarLayer.TopAdd, CS_0024_003C_003E8__locals9.slab.IsCreateTopAdd)
		}.Select((string line) => new System.Windows.Media.FormattedText(line, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, EqXHKQqbXiI, 12.0, Brushes.Gainsboro, CS_0024_003C_003E8__locals9.ELOZXQ5oFNo)).ToList();
		double num = list.Max((System.Windows.Media.FormattedText text) => text.Width) + 16.0;
		double num2 = list.Sum((System.Windows.Media.FormattedText text) => text.Height) + 16.0 + 3.0 * (double)(list.Count - 1);
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(190, 20, 24, 30));
		((Freezable)solidColorBrush).Freeze();
		drawingContext_0.DrawRectangle(solidColorBrush, null, new Rect(10.0, 10.0, num, num2));
		double num3 = 18.0;
		foreach (System.Windows.Media.FormattedText item in list)
		{
			drawingContext_0.DrawText(item, new Point(18.0, num3));
			num3 += item.Height + 3.0;
		}
	}

	private void V31HOKh4PF7(DrawingContext drawingContext_0, SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, Func<double, double> func_0, double double_16, double double_17)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		double num = 9.0 / double_16;
		double emSize = 8.0 / double_16;
		foreach (SlabGridLine grid in slabDetailingSlab_3.Grids)
		{
			Point point = new Point(double_15 + grid.X1 * double_14, func_0(grid.Y1));
			Point point2 = new Point(double_15 + grid.X2 * double_14, func_0(grid.Y2));
			drawingContext_0.DrawLine(cGdHapbbEP5, point, point2);
			if (string.IsNullOrEmpty(grid.Name))
			{
				continue;
			}
			double num2 = point2.X - point.X;
			double num3 = point2.Y - point.Y;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 >= 1E-06)
			{
				double num5 = num2 / num4;
				double num6 = num3 / num4;
				double num7 = num * 1.4;
				Point[] array = new Point[2]
				{
					new Point(point.X - num5 * num7, point.Y - num6 * num7),
					new Point(point2.X + num5 * num7, point2.Y + num6 * num7)
				};
				for (int i = 0; i < array.Length; i++)
				{
					Point center = array[i];
					drawingContext_0.DrawEllipse(OkkHazQjPr0, vgmHatWVnMq, center, num, num);
					System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(grid.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, iX6HK60CFV7, emSize, ugGHKVs02Tx, double_17);
					drawingContext_0.DrawText(formattedText, new Point(center.X - formattedText.Width / 2.0, center.Y - formattedText.Height / 2.0));
				}
			}
		}
	}

	private void PsSHOEXcsm5(DrawingContext drawingContext_0, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		SlabDetailingSlab slab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (slab == null || slab.BoundaryVertices.Count == 0)
		{
			return;
		}
		List<(double, double)> list = slab.BoundaryLoops.SelectMany((List<(double X, double Y)> l) => l).ToList();
		list.AddRange(slab.Panels.SelectMany((SlabPanel p) => p.BoundaryVertices));
		if (list.Count == 0)
		{
			return;
		}
		double pusZXyUfAiU = list.Min(((double X, double Y) v) => v.X);
		double v4yZXSH5tlM = list.Max(((double X, double Y) v) => v.X);
		double jWBZXfg17gh = list.Min(((double X, double Y) v) => v.Y);
		double fE2ZXI0iorB = list.Max(((double X, double Y) v) => v.Y);
		double OwDZXO0tsdB = slab.Cover;
		Action action = () =>
		{
			SlabRebarSetItem slabRebarSetItem = slab.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Bottom && s.Direction == "X");
			if (slabRebarSetItem != null)
			{
				double double_19 = ((!(slabRebarSetItem.Spacing <= 1.0)) ? slabRebarSetItem.Spacing : 200.0);
				List<double> list_ = uGUHqWvXcLx(jWBZXfg17gh, fE2ZXI0iorB, double_19);
				List<(double, double, double, double)> list2 = auYHOo6mOH4(list_, pusZXyUfAiU, v4yZXSH5tlM, slab);
				string string_ = $"{slabRebarSetItem.Diameter}a{slabRebarSetItem.Spacing:F0}";
				foreach (var item in list2)
				{
					if (!Ly5HgCuH0iA(slab, SlabRebarLayer.Bottom, bool_28: true, item.Item1, item.Item2, item.Item3, item.Item4))
					{
						gJ5HOAGiiCy(drawingContext_0, double_14, double_15, double_16, double_17, double_18, item.Item1, item.Item2, item.Item3, item.Item4, "X", sdqHKmesFwf, GYdHKNo4ZK0, FIOHKTXtakW, wyZHKZShHGs, string_, OwDZXO0tsdB, (slab.BendLengthA <= 0.0) ? 150.0 : slab.BendLengthA, (slab.BendLengthB <= 0.0) ? 150.0 : slab.BendLengthB, bool_28: true);
					}
				}
			}
		};
		Action action2 = () =>
		{
			SlabRebarSetItem slabRebarSetItem = slab.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Bottom && s.Direction == "Y");
			if (slabRebarSetItem != null)
			{
				double double_19 = ((slabRebarSetItem.Spacing <= 1.0) ? 200.0 : slabRebarSetItem.Spacing);
				List<double> list_ = uGUHqWvXcLx(pusZXyUfAiU, v4yZXSH5tlM, double_19);
				List<(double, double, double, double)> list2 = pKrHOknrm1x(list_, jWBZXfg17gh, fE2ZXI0iorB, slab);
				string string_ = $"{slabRebarSetItem.Diameter}a{slabRebarSetItem.Spacing:F0}";
				foreach (var item2 in list2)
				{
					if (!Ly5HgCuH0iA(slab, SlabRebarLayer.Bottom, bool_28: false, item2.Item3, item2.Item4, item2.Item1, item2.Item2))
					{
						gJ5HOAGiiCy(drawingContext_0, double_14, double_15, double_16, double_17, double_18, item2.Item1, item2.Item2, item2.Item3, item2.Item4, "Y", R3fHKjSfDMd, zbYHKcBfjrH, PApHK3TVyLr, mqaHKPZfabU, string_, OwDZXO0tsdB, (slab.BendLengthA <= 0.0) ? 150.0 : slab.BendLengthA, (slab.BendLengthB <= 0.0) ? 150.0 : slab.BendLengthB, bool_28: true);
					}
				}
			}
		};
		if (!slab.IsInvertBottom)
		{
			if (IsShowDirX)
			{
				action();
			}
			if (IsShowDirY)
			{
				action2();
			}
		}
		else
		{
			if (IsShowDirY)
			{
				action2();
			}
			if (IsShowDirX)
			{
				action();
			}
		}
	}

	private void qWQHO4K2oLV(DrawingContext drawingContext_0, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		SlabDetailingSlab slab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (slab == null || slab.BoundaryVertices.Count == 0)
		{
			return;
		}
		List<(double, double)> list = slab.BoundaryLoops.SelectMany((List<(double X, double Y)> l) => l).ToList();
		list.AddRange(slab.Panels.SelectMany((SlabPanel p) => p.BoundaryVertices));
		if (list.Count == 0)
		{
			return;
		}
		double P2PZX4H86VB = list.Min(((double X, double Y) v) => v.X);
		double duSZXokI7Bp = list.Max(((double X, double Y) v) => v.X);
		double LJtZXKR5lLi = list.Min(((double X, double Y) v) => v.Y);
		double PUlZXEcUe5A = list.Max(((double X, double Y) v) => v.Y);
		double MeqZXtZD02q = slab.Cover;
		Action action = () =>
		{
			SlabRebarSetItem slabRebarSetItem = slab.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "X");
			if (slabRebarSetItem != null)
			{
				double double_19 = ((slabRebarSetItem.Spacing <= 1.0) ? 200.0 : slabRebarSetItem.Spacing);
				List<double> list_ = uGUHqWvXcLx(LJtZXKR5lLi, PUlZXEcUe5A, double_19);
				List<(double, double, double, double)> list2 = auYHOo6mOH4(list_, P2PZX4H86VB, duSZXokI7Bp, slab);
				string string_ = $"{slabRebarSetItem.Diameter}a{slabRebarSetItem.Spacing:F0}";
				foreach (var item in list2)
				{
					if (!Ly5HgCuH0iA(slab, SlabRebarLayer.Top, bool_28: true, item.Item1, item.Item2, item.Item3, item.Item4))
					{
						gJ5HOAGiiCy(drawingContext_0, double_14, double_15, double_16, double_17, double_18, item.Item1, item.Item2, item.Item3, item.Item4, "X", pecHKRWHBRE, uHYHKDAlaAh, BFXHKv74cS2, ftQHKGXJfpD, string_, MeqZXtZD02q, (slab.BendLengthA <= 0.0) ? 150.0 : slab.BendLengthA, (slab.BendLengthB <= 0.0) ? 150.0 : slab.BendLengthB, bool_28: false);
					}
				}
			}
		};
		Action action2 = () =>
		{
			SlabRebarSetItem slabRebarSetItem = slab.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "Y");
			if (slabRebarSetItem != null)
			{
				double double_19 = ((slabRebarSetItem.Spacing <= 1.0) ? 200.0 : slabRebarSetItem.Spacing);
				List<double> list_ = uGUHqWvXcLx(P2PZX4H86VB, duSZXokI7Bp, double_19);
				List<(double, double, double, double)> list2 = pKrHOknrm1x(list_, LJtZXKR5lLi, PUlZXEcUe5A, slab);
				string string_ = $"{slabRebarSetItem.Diameter}a{slabRebarSetItem.Spacing:F0}";
				foreach (var item2 in list2)
				{
					if (!Ly5HgCuH0iA(slab, SlabRebarLayer.Top, bool_28: false, item2.Item3, item2.Item4, item2.Item1, item2.Item2))
					{
						gJ5HOAGiiCy(drawingContext_0, double_14, double_15, double_16, double_17, double_18, item2.Item1, item2.Item2, item2.Item3, item2.Item4, "Y", zNrHKJX3uat, QwVHKbcs1oU, itGHKB6n86x, iLUHKhrwKyF, string_, MeqZXtZD02q, (slab.BendLengthA <= 0.0) ? 150.0 : slab.BendLengthA, (slab.BendLengthB <= 0.0) ? 150.0 : slab.BendLengthB, bool_28: false);
					}
				}
			}
		};
		if (slab.IsInvertTop)
		{
			if (IsShowDirY)
			{
				action2();
			}
			if (IsShowDirX)
			{
				action();
			}
		}
		else
		{
			if (IsShowDirX)
			{
				action();
			}
			if (IsShowDirY)
			{
				action2();
			}
		}
	}

	private List<(double, double, double, double)> auYHOo6mOH4(List<double> list_9, double double_14, double double_15, SlabDetailingSlab slabDetailingSlab_3)
	{
		List<(double, double, double, double)> list = new List<(double, double, double, double)>();
		_ = slabDetailingSlab_3.Cover;
		foreach (double item in list_9)
		{
			foreach (var item2 in S2fHqBs80YE(item, double_14, double_15, bool_28: true, slabDetailingSlab_3, bool_29: true))
			{
				double num = slabDetailingSlab_3.XWYn8u0PXEB(bool_12: true);
				double num2 = slabDetailingSlab_3.Gkqn81m2wdY(bool_12: true);
				double num3 = item2.Item1 + num;
				double num4 = item2.Item2 - num2;
				double num5 = JTSHqZXPbQW(slabDetailingSlab_3, item2.Item1, bool_28: true, item, item, bool_29: true);
				double num6 = JTSHqZXPbQW(slabDetailingSlab_3, item2.Item2, bool_28: true, item, item, bool_29: false);
				if (!(num5 <= 0.0))
				{
					num3 = item2.Item1 - (num5 - num);
				}
				if (!(num6 <= 0.0))
				{
					num4 = item2.Item2 + (num6 - num2);
				}
				if (!(num4 > num3))
				{
					continue;
				}
				bool flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					(double, double, double, double) tuple = list[i];
					if (!(Math.Abs(tuple.Item1 - num3) >= 50.0) && Math.Abs(tuple.Item2 - num4) < 50.0 && Math.Abs(tuple.Item4 - item) < 400.0)
					{
						list[i] = (tuple.Item1, tuple.Item2, tuple.Item3, item);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add((num3, num4, item, item));
				}
			}
		}
		return list;
	}

	private List<(double, double, double, double)> pKrHOknrm1x(List<double> list_9, double double_14, double double_15, SlabDetailingSlab slabDetailingSlab_3)
	{
		List<(double, double, double, double)> list = new List<(double, double, double, double)>();
		_ = slabDetailingSlab_3.Cover;
		foreach (double item in list_9)
		{
			foreach (var item2 in S2fHqBs80YE(item, double_14, double_15, bool_28: false, slabDetailingSlab_3, bool_29: true))
			{
				double num = slabDetailingSlab_3.XWYn8u0PXEB(bool_12: false);
				double num2 = slabDetailingSlab_3.Gkqn81m2wdY(bool_12: false);
				double num3 = item2.Item1 + num;
				double num4 = item2.Item2 - num2;
				double num5 = JTSHqZXPbQW(slabDetailingSlab_3, item2.Item1, bool_28: false, item, item, bool_29: true);
				double num6 = JTSHqZXPbQW(slabDetailingSlab_3, item2.Item2, bool_28: false, item, item, bool_29: false);
				if (!(num5 <= 0.0))
				{
					num3 = item2.Item1 - (num5 - num);
				}
				if (!(num6 <= 0.0))
				{
					num4 = item2.Item2 + (num6 - num2);
				}
				if (!(num4 > num3))
				{
					continue;
				}
				bool flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					(double, double, double, double) tuple = list[i];
					if (!(Math.Abs(tuple.Item3 - num3) >= 50.0) && Math.Abs(tuple.Item4 - num4) < 50.0 && Math.Abs(tuple.Item2 - item) < 400.0)
					{
						list[i] = (tuple.Item1, item, tuple.Item3, tuple.Item4);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add((item, item, num3, num4));
				}
			}
		}
		return list;
	}

	private void gJ5HOAGiiCy(DrawingContext drawingContext_0, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, string string_2, Brush brush_18, Pen pen_38, Pen pen_39, Pen pen_40, string string_3, double double_23, double double_24, double double_25, bool bool_28)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		Func<double, double, Point> func = (double x, double y) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			return (double.IsNaN(x) || double.IsNaN(y)) ? new Point(-2000.0, -2000.0) : new Point(double_15 + x * double_14, double_16 + (double_17 - (y - double_18)) * double_14);
		};
		double num = ((ZoomLevel <= 0.1) ? 1.0 : ZoomLevel);
		double pixelsPerDip = VisualTreeHelper.GetDpi(PlanetCanvas).PixelsPerDip;
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(func(double_19, double_21), isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(func(double_20, double_21), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(func(double_20, double_22), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(func(double_19, double_22), isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush_18, pen_38, streamGeometry);
		double num2 = (double_19 + double_20) / 2.0;
		double num3 = (double_21 + double_22) / 2.0;
		StreamGeometry streamGeometry2 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
		{
			if (!(string_2 == "X"))
			{
				Point startPoint = func(num2, double_21);
				Point val = func(num2, double_22);
				streamGeometryContext2.BeginFigure(startPoint, isFilled: false, isClosed: false);
				streamGeometryContext2.LineTo(val, isStroked: true, isSmoothJoin: false);
				double num4 = (bool_28 ? double_24 : (0.0 - double_24));
				if (!(double_24 <= 0.0))
				{
					streamGeometryContext2.BeginFigure(startPoint, isFilled: false, isClosed: false);
					streamGeometryContext2.LineTo(func(num2 + num4, double_21), isStroked: true, isSmoothJoin: false);
				}
				if (!(double_25 <= 0.0))
				{
					double num5 = ((!bool_28) ? (0.0 - double_25) : double_25);
					streamGeometryContext2.BeginFigure(val, isFilled: false, isClosed: false);
					streamGeometryContext2.LineTo(func(num2 + num5, double_22), isStroked: true, isSmoothJoin: false);
				}
			}
			else
			{
				Point startPoint2 = func(double_19, num3);
				Point val2 = func(double_20, num3);
				streamGeometryContext2.BeginFigure(startPoint2, isFilled: false, isClosed: false);
				streamGeometryContext2.LineTo(val2, isStroked: true, isSmoothJoin: false);
				double num6 = (bool_28 ? double_24 : (0.0 - double_24));
				if (!(double_24 <= 0.0))
				{
					streamGeometryContext2.BeginFigure(startPoint2, isFilled: false, isClosed: false);
					streamGeometryContext2.LineTo(func(double_19, num3 + num6), isStroked: true, isSmoothJoin: false);
				}
				if (double_25 > 0.0)
				{
					double num7 = ((!bool_28) ? (0.0 - double_25) : double_25);
					streamGeometryContext2.BeginFigure(val2, isFilled: false, isClosed: false);
					streamGeometryContext2.LineTo(func(double_20, num3 + num7), isStroked: true, isSmoothJoin: false);
				}
			}
		}
		((Freezable)streamGeometry2).Freeze();
		drawingContext_0.DrawGeometry(null, pen_39, streamGeometry2);
		if (!string.IsNullOrEmpty(string_3) && IsShowRebarText)
		{
			System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(string_3, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqXHKQqbXiI, 10.0 / num, pen_39.Brush, pixelsPerDip);
			Point val3 = new Point(double_15 + num2 * double_14, double_16 + (double_17 - (num3 - double_18)) * double_14);
			Point val4 = new Point(val3.X - formattedText.Width / 2.0, val3.Y - formattedText.Height / 2.0);
			if (string_2 == "Y")
			{
				drawingContext_0.PushTransform(new RotateTransform(-90.0, val3.X, val3.Y));
			}
			drawingContext_0.DrawRectangle(qcUHayujLJv, null, new Rect(val4, new Size(formattedText.Width, formattedText.Height)));
			drawingContext_0.DrawText(formattedText, val4);
			if (string_2 == "Y")
			{
				drawingContext_0.Pop();
			}
		}
	}

	private void vtyHOFbXnsr(DrawingContext drawingContext_0, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		double result = 4.0;
		if (!string.IsNullOrEmpty(selectedSlab.HatLengthFactor) && selectedSlab.HatLengthFactor.Contains("/"))
		{
			double.TryParse(selectedSlab.HatLengthFactor.Split('/').Last(), out result);
		}
		if (result == 0.0)
		{
			result = 4.0;
		}
		Func<double, double, Point> func = (double x, double y) =>
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			return new Point(double_15 + x * double_14, double_16 + (double_17 - (y - double_18)) * double_14);
		};
		foreach (SlabPanel panel in selectedSlab.Panels)
		{
			panel.Divisor = result;
			panel.Rounding = selectedSlab.L4Rounding;
			List<(double, double)> boundaryVertices = panel.BoundaryVertices;
			if (boundaryVertices.Count < 3)
			{
				continue;
			}
			List<double> source = boundaryVertices.Select(((double X, double Y) v) => v.X).ToList();
			List<double> source2 = boundaryVertices.Select(((double X, double Y) v) => v.Y).ToList();
			double num = source.Min();
			double num2 = source.Max();
			double num3 = source2.Min();
			double num4 = source2.Max();
			double num5 = num2 - num;
			double num6 = num4 - num3;
			double num7 = (num + num2) / 2.0;
			double num8 = (num3 + num4) / 2.0;
			double num9 = Math.Min(num5, num6) / result;
			if (!(selectedSlab.L4Rounding <= 0.0))
			{
				num9 = Math.Round(num9 / selectedSlab.L4Rounding) * selectedSlab.L4Rounding;
			}
			double num10 = 0.0;
			for (int num11 = 0; num11 < boundaryVertices.Count; num11++)
			{
				(double, double) tuple = boundaryVertices[num11];
				(double, double) tuple2 = boundaryVertices[(num11 + 1) % boundaryVertices.Count];
				num10 += (tuple2.Item1 - tuple.Item1) * (tuple2.Item2 + tuple.Item2);
			}
			double num12 = ((!(num10 <= 0.0)) ? (-1.0) : 1.0);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			foreach (int alignedEdge in panel.AlignedEdges)
			{
				if (alignedEdge >= boundaryVertices.Count)
				{
					continue;
				}
				(double, double) tuple3 = boundaryVertices[alignedEdge];
				(double, double) tuple4 = boundaryVertices[(alignedEdge + 1) % boundaryVertices.Count];
				double num13 = (tuple3.Item1 + tuple4.Item1) / 2.0;
				double num14 = (tuple3.Item2 + tuple4.Item2) / 2.0;
				double num15 = Math.Abs(tuple4.Item1 - tuple3.Item1);
				double num16 = Math.Abs(tuple4.Item2 - tuple3.Item2);
				if (num15 <= num16)
				{
					if (num13 >= num7)
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
				}
				else if (!(num14 < num8))
				{
					flag3 = true;
				}
				else
				{
					flag4 = true;
				}
			}
			if (!flag)
			{
				KIBHOYBZ1RJ(drawingContext_0, num, num3, num9, num6, func);
			}
			if (!flag2)
			{
				KIBHOYBZ1RJ(drawingContext_0, num2 - num9, num3, num9, num6, func);
			}
			if (!flag4)
			{
				KIBHOYBZ1RJ(drawingContext_0, num, num3, num5, num9, func);
			}
			if (!flag3)
			{
				KIBHOYBZ1RJ(drawingContext_0, num, num4 - num9, num5, num9, func);
			}
			foreach (int alignedEdge2 in panel.AlignedEdges)
			{
				if (alignedEdge2 >= boundaryVertices.Count)
				{
					continue;
				}
				(double, double) tuple5 = boundaryVertices[alignedEdge2];
				(double, double) tuple6 = boundaryVertices[(alignedEdge2 + 1) % boundaryVertices.Count];
				double num17 = tuple6.Item1 - tuple5.Item1;
				double num18 = tuple6.Item2 - tuple5.Item2;
				double num19 = Math.Sqrt(num17 * num17 + num18 * num18);
				if (!(num19 < 1.0))
				{
					num17 /= num19;
					num18 /= num19;
					double num20 = num12 * (0.0 - num18);
					double num21 = num12 * num17;
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						Point startPoint = func(tuple5.Item1, tuple5.Item2);
						Point point = func(tuple6.Item1, tuple6.Item2);
						Point point2 = func(tuple6.Item1 + num20 * num9, tuple6.Item2 + num21 * num9);
						Point point3 = func(tuple5.Item1 + num20 * num9, tuple5.Item2 + num21 * num9);
						streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext_0.DrawGeometry(jnbHKHKrBXM, mnjHKUWCfEn, streamGeometry);
				}
			}
		}
	}

	private void KIBHOYBZ1RJ(DrawingContext drawingContext_0, double double_14, double double_15, double double_16, double double_17, Func<double, double, Point> func_0)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (double_16 > 0.0 && double_17 > 0.0)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				Point startPoint = func_0(double_14, double_15);
				Point point = func_0(double_14 + double_16, double_15);
				Point point2 = func_0(double_14 + double_16, double_15 + double_17);
				Point point3 = func_0(double_14, double_15 + double_17);
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(ioCHKnkRD25, TpUHKsH1ryt, streamGeometry);
		}
	}

	private void hKLHOddAtMy(DrawingContext drawingContext_0, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (selectedSlab?.TopRebarZones == null || selectedSlab.TopRebarZones.Count == 0 || !(selectedSlab.TopAddDistributionSpacing > 1.0))
		{
			return;
		}
		Dictionary<(string, bool, long), List<(double, double)>> dictionary = new Dictionary<(string, bool, long), List<(double, double)>>();
		foreach (SlabTopRebarZone cAIZ0xhC7MW in selectedSlab.TopRebarZones)
		{
			if (cAIZ0xhC7MW.IsBridgedSkip || KsxHgUEkLER(selectedSlab, cAIZ0xhC7MW) || cAIZ0xhC7MW.Direction == "Custom" || (cAIZ0xhC7MW.Direction == "X" && !IsShowDirX) || (cAIZ0xhC7MW.Direction == "Y" && !IsShowDirY))
			{
				continue;
			}
			SlabRebarSetItem slabRebarSetItem = selectedSlab.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.TopAdd && set.Direction == cAIZ0xhC7MW.Direction);
			if (slabRebarSetItem == null || !(slabRebarSetItem.Spacing > 1.0))
			{
				continue;
			}
			List<double> list = new List<double>();
			for (double num = cAIZ0xhC7MW.MinAlongRebar + slabRebarSetItem.Spacing / 2.0; num <= cAIZ0xhC7MW.MaxAlongRebar; num += slabRebarSetItem.Spacing)
			{
				list.Add(num);
			}
			if (list.Count < 2)
			{
				continue;
			}
			bool flag = cAIZ0xhC7MW.Direction == "X";
			double num2 = cAIZ0xhC7MW.BridgedStartCoord ?? cAIZ0xhC7MW.StartCoord;
			double num3 = cAIZ0xhC7MW.BridgedEndCoord ?? cAIZ0xhC7MW.EndCoord;
			double double_19 = list.First();
			double double_20 = list.Last();
			double topAddDistributionSpacing = selectedSlab.TopAddDistributionSpacing;
			double num4 = num3 - topAddDistributionSpacing / 3.0;
			double WWBZ0jHHT3f;
			for (WWBZ0jHHT3f = num2 + topAddDistributionSpacing / 2.0; WWBZ0jHHT3f <= num4; WWBZ0jHHT3f += topAddDistributionSpacing)
			{
				foreach (var item in IjLHamWQ7A0(WWBZ0jHHT3f, double_19, double_20, !flag, selectedSlab, cAIZ0xhC7MW))
				{
					double double_21 = (item.Item1 + item.Item2) / 2.0;
					if (IjLHamWQ7A0(double_21, num2, num3, flag, selectedSlab, cAIZ0xhC7MW).Any(((double Start, double End) item) => !(WWBZ0jHHT3f < item.Start - 1.0) && WWBZ0jHHT3f <= item.End + 1.0))
					{
						(string, bool, long) key = (cAIZ0xhC7MW.ZoneId ?? cAIZ0xhC7MW.StableKey ?? string.Empty, flag, (long)Math.Round(WWBZ0jHHT3f * 10.0));
						if (!dictionary.TryGetValue(key, out var value))
						{
							value = (dictionary[key] = new List<(double, double)>());
						}
						value.Add((item.Item1, item.Item2));
					}
				}
			}
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			foreach (KeyValuePair<(string, bool, long), List<(double, double)>> item2 in dictionary)
			{
				double num5 = (double)item2.Key.Item3 / 10.0;
				List<(double, double)> list3 = new List<(double, double)>();
				foreach (var item3 in item2.Value.OrderBy(((double Start, double End) item) => item.Start))
				{
					if (list3.Count == 0 || item3.Item1 > list3[list3.Count - 1].Item2 + 1.0)
					{
						list3.Add(item3);
						continue;
					}
					(double, double) tuple = list3[list3.Count - 1];
					list3[list3.Count - 1] = (tuple.Item1, Math.Max(tuple.Item2, item3.Item2));
				}
				foreach (var item4 in list3)
				{
					Point startPoint = ((!item2.Key.Item2) ? new Point(double_15 + item4.Item1 * double_14, double_16 + (double_17 - (num5 - double_18)) * double_14) : new Point(double_15 + num5 * double_14, double_16 + (double_17 - (item4.Item1 - double_18)) * double_14));
					Point point = (item2.Key.Item2 ? new Point(double_15 + num5 * double_14, double_16 + (double_17 - (item4.Item2 - double_18)) * double_14) : new Point(double_15 + item4.Item2 * double_14, double_16 + (double_17 - (num5 - double_18)) * double_14));
					streamGeometryContext.BeginFigure(startPoint, isFilled: false, isClosed: false);
					streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				}
			}
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(null, D0aHKxF0C1P, streamGeometry);
	}

	private void guHHOpJugXP(DrawingContext drawingContext_0, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b63: Unknown result type (might be due to invalid IL or missing references)
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (selectedSlab.TopRebarZones == null || selectedSlab.TopRebarZones.Count == 0)
		{
			return;
		}
		double num = ((ZoomLevel <= 0.1) ? 1.0 : ZoomLevel);
		double pixelsPerDip = VisualTreeHelper.GetDpi(PlanetCanvas).PixelsPerDip;
		Func<double, double, Point> func = (double x, double y) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			return (double.IsNaN(x) || double.IsNaN(y) || double.IsInfinity(x) || double.IsInfinity(y)) ? new Point(-2000.0, -2000.0) : new Point(double_15 + x * double_14, double_16 + (double_17 - (y - double_18)) * double_14);
		};
		double value = 200.0;
		SlabRebarSetItem slabRebarSetItem = selectedSlab.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.TopAdd);
		if (slabRebarSetItem == null || slabRebarSetItem.Spacing <= 50.0)
		{
			if (slabRebarSetItem != null && !(slabRebarSetItem.Spacing > 50.0))
			{
				value = 50.0;
			}
		}
		else
		{
			value = slabRebarSetItem.Spacing;
		}
		foreach (SlabTopRebarZone topRebarZone in selectedSlab.TopRebarZones)
		{
			if (topRebarZone.IsBridgedSkip || KsxHgUEkLER(selectedSlab, topRebarZone) || (topRebarZone.Direction == "X" && !IsShowDirX) || (topRebarZone.Direction == "Y" && !IsShowDirY))
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				if (topRebarZone.ZoneVertices.Count > 0)
				{
					(double, double) tuple = topRebarZone.ZoneVertices[0];
					streamGeometryContext.BeginFigure(func(tuple.Item1, tuple.Item2), isFilled: true, isClosed: true);
					for (int num2 = 1; num2 < topRebarZone.ZoneVertices.Count; num2++)
					{
						streamGeometryContext.LineTo(func(topRebarZone.ZoneVertices[num2].X, topRebarZone.ZoneVertices[num2].Y), isStroked: true, isSmoothJoin: false);
					}
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(topRebarZone.IsBridging ? AKaHKCpLoIx : h1THKL8VgSB, (!topRebarZone.IsBridging) ? xUEHKiFMudF : CfVHKeHCNaf, streamGeometry);
			double num3 = selectedSlab.BoundaryVertices.Min(((double X, double Y) v) => v.X);
			double num4 = selectedSlab.BoundaryVertices.Max(((double X, double Y) v) => v.X);
			double num5 = selectedSlab.BoundaryVertices.Min(((double X, double Y) v) => v.Y);
			double num6 = selectedSlab.BoundaryVertices.Max(((double X, double Y) v) => v.Y);
			_ = selectedSlab.Cover;
			_ = selectedSlab.BendLengthA;
			double bendLengthB = selectedSlab.BendLengthB;
			Pen pen = ((!topRebarZone.BridgedEndCoord.HasValue && !topRebarZone.BridgedStartCoord.HasValue) ? fPRHKlkS53K : w3eHKMg0Rbs);
			double num7;
			double num8;
			double num9;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			object obj;
			if (topRebarZone.Direction == "X")
			{
				num7 = topRebarZone.BridgedStartCoord ?? topRebarZone.StartCoord;
				num8 = topRebarZone.BridgedEndCoord ?? topRebarZone.EndCoord;
				num9 = (topRebarZone.MinAlongRebar + topRebarZone.MaxAlongRebar) / 2.0;
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					foreach (var item in S2fHqBs80YE(num9, num7, num8, bool_28: true, selectedSlab, topRebarZone.IsBridging))
					{
						double num10 = Math.Max(item.Item1, num7);
						double num11 = Math.Min(item.Item2, num8);
						if (num11 - num10 < 50.0)
						{
							continue;
						}
						double num12 = JTSHqZXPbQW(selectedSlab, num10, bool_28: true, num9, num9, bool_29: true);
						double num13 = JTSHqZXPbQW(selectedSlab, num11, bool_28: true, num9, num9, bool_29: false);
						double num14 = ((slabRebarSetItem != null) ? WRwHaCgVZZL(selectedSlab, topRebarZone, slabRebarSetItem, bool_28: true, item.Item1, num9, bool_29: true, num12) : bendLengthB);
						double num15 = ((slabRebarSetItem == null) ? bendLengthB : WRwHaCgVZZL(selectedSlab, topRebarZone, slabRebarSetItem, bool_28: false, item.Item2, num9, bool_29: true, num13));
						if (num12 <= 0.0)
						{
							if (Math.Abs(num10 - num3) < 300.0)
							{
								num10 = num3 + selectedSlab.EffectiveCoverAnchor;
							}
						}
						else
						{
							num10 = AmKHqRRNsg1(selectedSlab, num10, bool_28: true, num9, bool_29: true) + selectedSlab.EffectiveCoverAnchor;
						}
						if (!(num13 > 0.0))
						{
							if (!(Math.Abs(num11 - num4) >= 300.0))
							{
								num11 = num4 - selectedSlab.EffectiveCoverAnchor;
							}
						}
						else
						{
							num11 = AmKHqRRNsg1(selectedSlab, num11, bool_28: true, num9, bool_29: false) - selectedSlab.EffectiveCoverAnchor;
						}
						Point startPoint = func(num10, num9);
						Point val = func(num11, num9);
						streamGeometryContext2.BeginFigure(startPoint, isFilled: false, isClosed: false);
						streamGeometryContext2.LineTo(val, isStroked: true, isSmoothJoin: false);
						if (!(num14 <= 0.0))
						{
							Point point = func(num10, num9 - num14);
							streamGeometryContext2.BeginFigure(startPoint, isFilled: false, isClosed: false);
							streamGeometryContext2.LineTo(point, isStroked: true, isSmoothJoin: false);
						}
						if (num15 > 0.0)
						{
							Point point2 = func(num11, num9 - num15);
							streamGeometryContext2.BeginFigure(val, isFilled: false, isClosed: false);
							streamGeometryContext2.LineTo(point2, isStroked: true, isSmoothJoin: false);
						}
					}
				}
				((Freezable)streamGeometry2).Freeze();
				drawingContext_0.DrawGeometry(null, pen, streamGeometry2);
				if (!IsShowRebarText)
				{
					continue;
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				if (slabRebarSetItem != null)
				{
					obj = slabRebarSetItem.Diameter;
					if (obj != null)
					{
						goto IL_05c5;
					}
				}
				else
				{
					obj = null;
				}
				obj = "D10";
				goto IL_05c5;
			}
			double edgeDirX;
			double edgeDirY;
			double maxAlongRebar;
			double num16;
			double num17;
			double num18;
			Pen pen2;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
			object obj2;
			if (!(topRebarZone.Direction == "Y"))
			{
				if (!(topRebarZone.Direction == "Custom"))
				{
					continue;
				}
				edgeDirX = topRebarZone.EdgeDirX;
				edgeDirY = topRebarZone.EdgeDirY;
				maxAlongRebar = topRebarZone.MaxAlongRebar;
				num16 = 0.0 - edgeDirY;
				num17 = edgeDirX;
				num18 = 0.0;
				if (topRebarZone.ZoneVertices.Count >= 4)
				{
					(double, double) tuple2 = topRebarZone.ZoneVertices[0];
					(double, double) tuple3 = topRebarZone.ZoneVertices[3];
					num18 = Math.Sqrt(Math.Pow(tuple3.Item1 - tuple2.Item1, 2.0) + Math.Pow(tuple3.Item2 - tuple2.Item2, 2.0));
				}
				pen2 = new Pen(Brushes.Orchid, 1.0);
				((Freezable)pen2).Freeze();
				StreamGeometry streamGeometry3 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
				{
					double num19 = maxAlongRebar / 2.0;
					double num20 = topRebarZone.EdgeStart.X + edgeDirX * num19;
					double num21 = topRebarZone.EdgeStart.Y + edgeDirY * num19;
					double arg = num20 + num16 * num18;
					double arg2 = num21 + num17 * num18;
					Point startPoint2 = func(num20, num21);
					Point point3 = func(arg, arg2);
					streamGeometryContext3.BeginFigure(startPoint2, isFilled: false, isClosed: false);
					streamGeometryContext3.LineTo(point3, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry3).Freeze();
				drawingContext_0.DrawGeometry(null, pen2, streamGeometry3);
				if (!IsShowRebarText)
				{
					continue;
				}
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
				if (slabRebarSetItem == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = slabRebarSetItem.Diameter;
					if (obj2 != null)
					{
						goto IL_06f1;
					}
				}
				obj2 = "D10";
				goto IL_06f1;
			}
			double num22 = topRebarZone.BridgedStartCoord ?? topRebarZone.StartCoord;
			double num23 = topRebarZone.BridgedEndCoord ?? topRebarZone.EndCoord;
			double num24 = (topRebarZone.MinAlongRebar + topRebarZone.MaxAlongRebar) / 2.0;
			StreamGeometry streamGeometry4 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
			{
				foreach (var item2 in S2fHqBs80YE(num24, num22, num23, bool_28: false, selectedSlab, topRebarZone.IsBridging))
				{
					double num25 = Math.Max(item2.Item1, num22);
					double num26 = Math.Min(item2.Item2, num23);
					if (num26 - num25 < 50.0)
					{
						continue;
					}
					double num27 = JTSHqZXPbQW(selectedSlab, num25, bool_28: false, num24, num24, bool_29: true);
					double num28 = JTSHqZXPbQW(selectedSlab, num26, bool_28: false, num24, num24, bool_29: false);
					double num29 = ((slabRebarSetItem != null) ? WRwHaCgVZZL(selectedSlab, topRebarZone, slabRebarSetItem, bool_28: true, item2.Item1, num24, bool_29: false, num27) : bendLengthB);
					double num30 = ((slabRebarSetItem == null) ? bendLengthB : WRwHaCgVZZL(selectedSlab, topRebarZone, slabRebarSetItem, bool_28: false, item2.Item2, num24, bool_29: false, num28));
					if (num27 <= 0.0)
					{
						if (Math.Abs(num25 - num5) < 300.0)
						{
							num25 = num5 + selectedSlab.EffectiveCoverAnchor;
						}
					}
					else
					{
						num25 = AmKHqRRNsg1(selectedSlab, num25, bool_28: false, num24, bool_29: true) + selectedSlab.EffectiveCoverAnchor;
					}
					if (!(num28 > 0.0))
					{
						if (!(Math.Abs(num26 - num6) >= 300.0))
						{
							num26 = num6 - selectedSlab.EffectiveCoverAnchor;
						}
					}
					else
					{
						num26 = AmKHqRRNsg1(selectedSlab, num26, bool_28: false, num24, bool_29: false) - selectedSlab.EffectiveCoverAnchor;
					}
					Point startPoint3 = func(num24, num25);
					Point val2 = func(num24, num26);
					streamGeometryContext4.BeginFigure(startPoint3, isFilled: false, isClosed: false);
					streamGeometryContext4.LineTo(val2, isStroked: true, isSmoothJoin: false);
					if (!(num29 <= 0.0))
					{
						Point point4 = func(num24 - num29, num25);
						streamGeometryContext4.BeginFigure(startPoint3, isFilled: false, isClosed: false);
						streamGeometryContext4.LineTo(point4, isStroked: true, isSmoothJoin: false);
					}
					if (num30 > 0.0)
					{
						Point point5 = func(num24 - num30, num26);
						streamGeometryContext4.BeginFigure(val2, isFilled: false, isClosed: false);
						streamGeometryContext4.LineTo(point5, isStroked: true, isSmoothJoin: false);
					}
				}
			}
			((Freezable)streamGeometry4).Freeze();
			drawingContext_0.DrawGeometry(null, pen, streamGeometry4);
			if (!IsShowRebarText)
			{
				continue;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
			object obj3;
			if (slabRebarSetItem != null)
			{
				obj3 = slabRebarSetItem.Diameter;
				if (obj3 != null)
				{
					goto IL_08c0;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "D10";
			goto IL_08c0;
			IL_08c0:
			defaultInterpolatedStringHandler3.AppendFormatted((string?)obj3);
			defaultInterpolatedStringHandler3.AppendLiteral("a");
			defaultInterpolatedStringHandler3.AppendFormatted(value, "F0");
			string textToFormat = defaultInterpolatedStringHandler3.ToStringAndClear();
			double num31 = (num22 + num23) / 2.0;
			System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqXHKQqbXiI, 10.0 / num, pen.Brush, pixelsPerDip);
			Point val3 = new Point(double_15 + num24 * double_14, double_16 + (double_17 - (num31 - double_18)) * double_14);
			Point val4 = new Point(val3.X - formattedText.Width / 2.0, val3.Y - formattedText.Height / 2.0);
			drawingContext_0.PushTransform(new RotateTransform(-90.0, val3.X, val3.Y));
			drawingContext_0.DrawRectangle(qcUHayujLJv, null, new Rect(val4, new Size(formattedText.Width, formattedText.Height)));
			drawingContext_0.DrawText(formattedText, val4);
			drawingContext_0.Pop();
			continue;
			IL_06f1:
			defaultInterpolatedStringHandler2.AppendFormatted((string?)obj2);
			defaultInterpolatedStringHandler2.AppendLiteral("a");
			defaultInterpolatedStringHandler2.AppendFormatted(value, "F0");
			string textToFormat2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			double num32 = topRebarZone.EdgeStart.X + edgeDirX * (maxAlongRebar / 2.0) + num16 * (num18 / 2.0);
			double num33 = topRebarZone.EdgeStart.Y + edgeDirY * (maxAlongRebar / 2.0) + num17 * (num18 / 2.0);
			System.Windows.Media.FormattedText formattedText2 = new System.Windows.Media.FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqXHKQqbXiI, 10.0 / num, pen2.Brush, pixelsPerDip);
			Point val5 = new Point(double_15 + num32 * double_14, double_16 + (double_17 - (num33 - double_18)) * double_14);
			Point val6 = new Point(val5.X - formattedText2.Width / 2.0, val5.Y - formattedText2.Height / 2.0);
			double num34 = Math.Atan2(0.0 - num17, num16) * 180.0 / Math.PI;
			if (!(num34 <= 90.0))
			{
				num34 -= 180.0;
			}
			if (!(num34 >= -90.0))
			{
				num34 += 180.0;
			}
			drawingContext_0.PushTransform(new RotateTransform(num34, val5.X, val5.Y));
			drawingContext_0.DrawRectangle(qcUHayujLJv, null, new Rect(val6, new Size(formattedText2.Width, formattedText2.Height)));
			drawingContext_0.DrawText(formattedText2, val6);
			drawingContext_0.Pop();
			continue;
			IL_05c5:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			defaultInterpolatedStringHandler.AppendLiteral("a");
			defaultInterpolatedStringHandler.AppendFormatted(value, "F0");
			string textToFormat3 = defaultInterpolatedStringHandler.ToStringAndClear();
			double num35 = (num7 + num8) / 2.0;
			System.Windows.Media.FormattedText formattedText3 = new System.Windows.Media.FormattedText(textToFormat3, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqXHKQqbXiI, 10.0 / num, pen.Brush, pixelsPerDip);
			Point val7 = new Point(double_15 + num35 * double_14 - formattedText3.Width / 2.0, double_16 + (double_17 - (num9 - double_18)) * double_14 - formattedText3.Height / 2.0);
			drawingContext_0.DrawRectangle(qcUHayujLJv, null, new Rect(val7, new Size(formattedText3.Width, formattedText3.Height)));
			drawingContext_0.DrawText(formattedText3, val7);
		}
	}

	public void XMyHOtA0m2U(SlabDrawingMode slabDrawingMode_1)
	{
		if (grqHKpjQmc9 != slabDrawingMode_1)
		{
			SelectedDrawingMode = slabDrawingMode_1;
		}
		else
		{
			JYCHOzujrkn();
		}
	}

	private void JYCHOzujrkn()
	{
		if (((SlabDetailingModel)CW0HK10nVrj)?.SlabList == null)
		{
			return;
		}
		bool flag = SelectedDrawingMode == SlabDrawingMode.Bottom || SelectedDrawingMode == SlabDrawingMode.TwoLayers;
		bool isCreateTop = SelectedDrawingMode == SlabDrawingMode.Top || SelectedDrawingMode == SlabDrawingMode.TwoLayers;
		bool flag2 = SelectedDrawingMode == SlabDrawingMode.HatWithDistribution;
		foreach (SlabDetailingSlab slab in ((SlabDetailingModel)CW0HK10nVrj).SlabList)
		{
			slab.IsCreateBottom = flag;
			slab.IsCreateTop = isCreateTop;
			slab.IsCreateTopAdd = flag2;
			if (flag2)
			{
				slab.IsCreateTopAddDistribution = true;
			}
		}
		f5pHgVHO6f9();
		QEKHKYR550x = flag;
		vqOHKdtGW84 = isCreateTop;
		e3EHKFoWK0G = flag2;
		OnPropertyChanged("ShowBottomPreview");
		OnPropertyChanged("ShowTopLayerPreview");
		OnPropertyChanged("ShowTopPreview");
		if (flag2)
		{
			PhKHgo5OMtW();
		}
		UpdateCanvas();
	}

	public SlabDetailingViewModel(Document document_1, SlabDetailingModel slabDetailingModel_0)
	{
		FqpHKu1FGtU = document_1;
		CW0HK10nVrj = slabDetailingModel_0;
		LiYHqlLjA7M();
		LHgHqMTh6O3();
		LYTHgauZwdV();
		xt0HqefyuLh();
		IRWHqV1fPiZ();
		((ObservableObject)CW0HK10nVrj).PropertyChanged += XAVHqsdff0y;
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab != null)
		{
			yxhHqLEHMMe(((SlabDetailingModel)CW0HK10nVrj).SelectedSlab);
		}
		try
		{
			SlabUserSettings slabUserSettings = SlabUserSettingsStorage.zF8sCP1Et1W();
			if (slabUserSettings != null)
			{
				if (slabUserSettings.InfoSettings != null)
				{
					CurrentInfoSettings = slabUserSettings.InfoSettings;
				}
				((SlabDetailingModel)CW0HK10nVrj).BeamTolerance = slabUserSettings.BeamTolerance;
				((SlabDetailingModel)CW0HK10nVrj).EdgeBeamWidth = slabUserSettings.EdgeBeamWidth;
				((SlabDetailingModel)CW0HK10nVrj).InternalBeamWidth = slabUserSettings.InternalBeamWidth;
				IsCreate2DPresentation = slabUserSettings.IsCreate2DPresentation;
				foreach (SlabDetailingSlab slab in ((SlabDetailingModel)CW0HK10nVrj).SlabList)
				{
					slab.Cover = slabUserSettings.Cover;
					slab.HatLengthFactor = slabUserSettings.HatLengthFactor;
					slab.L4Rounding = slabUserSettings.L4Rounding;
					slab.MinHatSpan = slabUserSettings.MinHatSpan;
					slab.BendLengthA = slabUserSettings.BendLengthA;
					slab.BendLengthB = slabUserSettings.BendLengthB;
					slab.IsCreateBottom = slabUserSettings.IsCreateBottom;
					slab.IsCreateTop = slabUserSettings.IsCreateTop;
					slab.IsInvertBottom = slabUserSettings.IsInvertBottom;
					slab.IsInvertTop = slabUserSettings.IsInvertTop;
					slab.IsCreateBottomHook = slabUserSettings.IsCreateBottomHook;
					slab.UseVaryingConstraints = slabUserSettings.UseVaryingConstraints;
					slab.BottomHookType = slabUserSettings.BottomHookType;
					SlabRebarSetItem slabRebarSetItem = slab.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "X");
					SlabRebarSetItem slabRebarSetItem2 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "Y");
					if (slabRebarSetItem != null)
					{
						slabRebarSetItem.HookLength = slabUserSettings.BottomHookLengthX;
					}
					if (slabRebarSetItem2 != null)
					{
						slabRebarSetItem2.HookLength = slabUserSettings.BottomHookLengthY;
					}
					slab.IsCreateTopHook = slabUserSettings.IsCreateTopHook;
					slab.TopHookType = slabUserSettings.TopHookType;
					slab.IsCreateTopAdd = slabUserSettings.IsCreateTopAdd;
					slab.ExtendTopAddToCantileverBoundary = slabUserSettings.ExtendTopAddToCantileverBoundary;
					slab.IsCreateTopAddDistribution = slabUserSettings.IsCreateTopAddDistribution;
					slab.TopAddDistributionDiameter = slabUserSettings.TopAddDistributionDiameter;
					slab.TopAddDistributionSpacing = slabUserSettings.TopAddDistributionSpacing;
					slab.IsCreateSpacer = slabUserSettings.IsCreateSpacer;
					slab.SpacerDiameter = slabUserSettings.SpacerDiameter;
					slab.SpacerSpacingX = slabUserSettings.SpacerSpacingX;
					slab.SpacerSpacingY = slabUserSettings.SpacerSpacingY;
					slab.SpacerHookLength = slabUserSettings.SpacerHookLength;
					slab.IgnoreSmallHoles = slabUserSettings.IgnoreSmallHoles;
					slab.SmallHoleThreshold = slabUserSettings.SmallHoleThreshold;
					slab.CoverTop = slabUserSettings.CoverTop;
					slab.CoverBottom = slabUserSettings.CoverBottom;
					slab.CoverAnchor = slabUserSettings.CoverAnchor;
					slab.SplitThreshold = ((slabUserSettings.SplitThreshold == 0.0) ? 100.0 : slabUserSettings.SplitThreshold);
				}
				XMyHOtA0m2U(slabUserSettings.DrawingMode);
				LogHelper.Log("Settings loaded and applied to model.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("Error loading settings: " + ex.Message);
		}
		JYCHOzujrkn();
	}

	private void IRWHqV1fPiZ()
	{
		mKKHEPJV4cm = FloorRebarSettings.Load();
		RebarTagTypes2D.Clear();
		List<FamilySymbol> list = (from FamilySymbol symbol in new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby symbol.FamilyName, symbol.Name
			select symbol).ToList();
		foreach (FamilySymbol item in list)
		{
			RebarTagTypes2D.Add(item);
		}
		DimensionTypes2D.Clear();
		List<DimensionType> list2 = (from DimensionType item in new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(DimensionType))
			where item.StyleType == DimensionStyleType.Linear || item.StyleType == DimensionStyleType.LinearFixed
			orderby item.Name
			select item).ToList();
		foreach (DimensionType item2 in list2)
		{
			DimensionTypes2D.Add(item2);
		}
		BendingDetailTypes2D.Clear();
		List<Element> list3 = (from item in SlabRebarPresentationHelper.oAfitpc4GW9(FqpHKu1FGtU)
			orderby item.Name
			select item).ToList();
		foreach (Element item3 in list3)
		{
			BendingDetailTypes2D.Add(item3);
		}
		BendingLinePatterns2D.Clear();
		List<LinePatternElement> list4 = (from LinePatternElement item in new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(LinePatternElement))
			orderby item.Name
			select item).ToList();
		LinePatternElement PDyZwQGFooT = FqpHKu1FGtU.GetElement(LinePatternElement.GetSolidPatternId()) as LinePatternElement;
		if (PDyZwQGFooT != null && !list4.Any((LinePatternElement item) => item.Id.bqynAg4Pog4() == PDyZwQGFooT.Id.bqynAg4Pog4()))
		{
			list4.Insert(0, PDyZwQGFooT);
		}
		else if (PDyZwQGFooT != null)
		{
			list4.RemoveAll((LinePatternElement item) => item.Id.bqynAg4Pog4() == PDyZwQGFooT.Id.bqynAg4Pog4());
			list4.Insert(0, PDyZwQGFooT);
		}
		foreach (LinePatternElement item4 in list4)
		{
			BendingLinePatterns2D.Add(item4);
		}
		LinePatternElement linePatternElement = list4.FirstOrDefault((LinePatternElement item) => (PDyZwQGFooT == null || item.Id.bqynAg4Pog4() != PDyZwQGFooT.Id.bqynAg4Pog4()) && (item.Name.IndexOf("dash", StringComparison.OrdinalIgnoreCase) >= 0 || item.Name.IndexOf("gạch", StringComparison.OrdinalIgnoreCase) >= 0 || item.Name.IndexOf("đứt", StringComparison.OrdinalIgnoreCase) >= 0));
		SelectedRebarTagType2D = list.FirstOrDefault((FamilySymbol symbol) =>
		{
			if (!string.Equals(symbol.Name, mKKHEPJV4cm.SlabRebarTagTypeName, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return string.IsNullOrWhiteSpace(mKKHEPJV4cm.SlabRebarTagFamilyName) || string.Equals(symbol.FamilyName, mKKHEPJV4cm.SlabRebarTagFamilyName, StringComparison.OrdinalIgnoreCase);
		}) ?? list.FirstOrDefault((FamilySymbol symbol) => symbol.Name.IndexOf("ThepSan", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.FirstOrDefault();
		IsAutoTag2D = mKKHEPJV4cm.IsAutoTag;
		IsAutoDimHat2D = mKKHEPJV4cm.IsAutoDimL4Zones;
		DimOffsetHat2D = mKKHEPJV4cm.DraftDimOffset;
		SelectedDimensionType2D = list2.FirstOrDefault((DimensionType item) => string.Equals(item.Name, mKKHEPJV4cm.HatDimensionTypeName, StringComparison.OrdinalIgnoreCase)) ?? list2.FirstOrDefault((DimensionType item) => item.Name.IndexOf("Linear", StringComparison.OrdinalIgnoreCase) >= 0) ?? list2.FirstOrDefault();
		UseBendingDetail2D = mKKHEPJV4cm.UseBendingDetail2D;
		SelectedBendingDetailType2D = list3.FirstOrDefault((Element item) => string.Equals(item.Name, mKKHEPJV4cm.BendingDetailTypeName, StringComparison.OrdinalIgnoreCase)) ?? list3.FirstOrDefault();
		BendingDetailTwoLayerSpacing2D = mKKHEPJV4cm.BendingDetailTwoLayerSpacing;
		OverrideBendingDetailGraphics2D = mKKHEPJV4cm.OverrideBendingDetailGraphics;
		SelectedBendingBottomColor2D = BendingColors2D.FirstOrDefault((SlabColorOption item) => string.Equals(item.Hex, mKKHEPJV4cm.BendingDetailBottomColor, StringComparison.OrdinalIgnoreCase)) ?? BendingColors2D.First();
		SelectedBendingTopColor2D = BendingColors2D.FirstOrDefault((SlabColorOption item) => string.Equals(item.Hex, mKKHEPJV4cm.BendingDetailTopColor, StringComparison.OrdinalIgnoreCase)) ?? BendingColors2D.Skip(1).FirstOrDefault() ?? BendingColors2D.First();
		SelectedBendingHatColor2D = BendingColors2D.FirstOrDefault((SlabColorOption item) => string.Equals(item.Hex, mKKHEPJV4cm.BendingDetailHatColor, StringComparison.OrdinalIgnoreCase)) ?? BendingColors2D.Skip(2).FirstOrDefault() ?? BendingColors2D.First();
		SelectedBendingBottomLinePattern2D = list4.FirstOrDefault((LinePatternElement item) => string.Equals(item.Name, mKKHEPJV4cm.BendingDetailBottomLinePattern, StringComparison.OrdinalIgnoreCase)) ?? PDyZwQGFooT ?? list4.FirstOrDefault();
		SelectedBendingTopLinePattern2D = list4.FirstOrDefault((LinePatternElement item) => string.Equals(item.Name, mKKHEPJV4cm.BendingDetailTopLinePattern, StringComparison.OrdinalIgnoreCase)) ?? linePatternElement ?? PDyZwQGFooT ?? list4.FirstOrDefault();
		SelectedBendingHatLinePattern2D = list4.FirstOrDefault((LinePatternElement item) => string.Equals(item.Name, mKKHEPJV4cm.BendingDetailHatLinePattern, StringComparison.OrdinalIgnoreCase)) ?? PDyZwQGFooT ?? list4.FirstOrDefault();
		TagOffsetXBottom2D = mKKHEPJV4cm.TagOffsetX_0 ?? mKKHEPJV4cm.TagOffsetX;
		TagOffsetYBottom2D = mKKHEPJV4cm.TagOffsetY_0 ?? mKKHEPJV4cm.TagOffsetY;
		TagOffsetXTop2D = mKKHEPJV4cm.TagOffsetX_1 ?? mKKHEPJV4cm.TagOffsetX;
		TagOffsetYTop2D = mKKHEPJV4cm.TagOffsetY_1 ?? mKKHEPJV4cm.TagOffsetY;
		TagOffsetXHat2D = mKKHEPJV4cm.TagOffsetX_2 ?? mKKHEPJV4cm.TagOffsetX;
		TagOffsetYHat2D = mKKHEPJV4cm.TagOffsetY_2 ?? mKKHEPJV4cm.TagOffsetY;
	}

	internal FloorRebarSettings LN1HqnMiB5n(bool bool_28)
	{
		if (mKKHEPJV4cm == null)
		{
			mKKHEPJV4cm = FloorRebarSettings.Load();
		}
		mKKHEPJV4cm.SelectedOptionIndex = ((SelectedDrawingMode != SlabDrawingMode.Bottom) ? ((SelectedDrawingMode == SlabDrawingMode.Top) ? 1 : ((SelectedDrawingMode != SlabDrawingMode.HatWithDistribution) ? 3 : 2)) : 0);
		mKKHEPJV4cm.IsAutoTag = IsAutoTag2D;
		mKKHEPJV4cm.IsAutoDimL4Zones = IsAutoDimHat2D;
		mKKHEPJV4cm.DraftDimOffset = DimOffsetHat2D;
		FloorRebarSettings floorRebarSettings = mKKHEPJV4cm;
		DimensionType selectedDimensionType2D = SelectedDimensionType2D;
		object obj;
		if (selectedDimensionType2D != null)
		{
			obj = selectedDimensionType2D.Name;
			if (obj != null)
			{
				goto IL_0080;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0080;
		IL_01b2:
		FloorRebarSettings floorRebarSettings2;
		object obj2;
		floorRebarSettings2.BendingDetailHatLinePattern = (string)obj2;
		FloorRebarSettings floorRebarSettings3 = mKKHEPJV4cm;
		FamilySymbol selectedRebarTagType2D = SelectedRebarTagType2D;
		object obj3;
		if (selectedRebarTagType2D != null)
		{
			obj3 = selectedRebarTagType2D.Name;
			if (obj3 != null)
			{
				goto IL_01d4;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_01d4;
		IL_0106:
		FloorRebarSettings floorRebarSettings4;
		object obj4;
		floorRebarSettings4.BendingDetailBottomColor = (string)obj4;
		FloorRebarSettings floorRebarSettings5 = mKKHEPJV4cm;
		SlabColorOption selectedBendingTopColor2D = SelectedBendingTopColor2D;
		object obj5;
		if (selectedBendingTopColor2D == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = selectedBendingTopColor2D.Hex;
			if (obj5 != null)
			{
				goto IL_0126;
			}
		}
		obj5 = "#FF5A5F";
		goto IL_0126;
		IL_0146:
		FloorRebarSettings floorRebarSettings6;
		object obj6;
		floorRebarSettings6.BendingDetailHatColor = (string)obj6;
		FloorRebarSettings floorRebarSettings7 = mKKHEPJV4cm;
		LinePatternElement selectedBendingBottomLinePattern2D = SelectedBendingBottomLinePattern2D;
		object obj7;
		if (selectedBendingBottomLinePattern2D != null)
		{
			obj7 = selectedBendingBottomLinePattern2D.Name;
			if (obj7 != null)
			{
				goto IL_016b;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = string.Empty;
		goto IL_016b;
		IL_0126:
		floorRebarSettings5.BendingDetailTopColor = (string)obj5;
		floorRebarSettings6 = mKKHEPJV4cm;
		SlabColorOption selectedBendingHatColor2D = SelectedBendingHatColor2D;
		if (selectedBendingHatColor2D == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedBendingHatColor2D.Hex;
			if (obj6 != null)
			{
				goto IL_0146;
			}
		}
		obj6 = "#FF9800";
		goto IL_0146;
		IL_00b3:
		FloorRebarSettings floorRebarSettings8;
		object obj8;
		floorRebarSettings8.BendingDetailTypeName = (string)obj8;
		mKKHEPJV4cm.SpreadRegionFamilyName = "HT_ThepSan_RaiThep";
		mKKHEPJV4cm.BendingDetailTwoLayerSpacing = BendingDetailTwoLayerSpacing2D;
		mKKHEPJV4cm.OverrideBendingDetailGraphics = OverrideBendingDetailGraphics2D;
		floorRebarSettings4 = mKKHEPJV4cm;
		SlabColorOption selectedBendingBottomColor2D = SelectedBendingBottomColor2D;
		if (selectedBendingBottomColor2D == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedBendingBottomColor2D.Hex;
			if (obj4 != null)
			{
				goto IL_0106;
			}
		}
		obj4 = "#00AEEF";
		goto IL_0106;
		IL_0190:
		FloorRebarSettings floorRebarSettings9;
		object obj9;
		floorRebarSettings9.BendingDetailTopLinePattern = (string)obj9;
		floorRebarSettings2 = mKKHEPJV4cm;
		LinePatternElement selectedBendingHatLinePattern2D = SelectedBendingHatLinePattern2D;
		if (selectedBendingHatLinePattern2D != null)
		{
			obj2 = selectedBendingHatLinePattern2D.Name;
			if (obj2 != null)
			{
				goto IL_01b2;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_01b2;
		IL_016b:
		floorRebarSettings7.BendingDetailBottomLinePattern = (string)obj7;
		floorRebarSettings9 = mKKHEPJV4cm;
		LinePatternElement selectedBendingTopLinePattern2D = SelectedBendingTopLinePattern2D;
		if (selectedBendingTopLinePattern2D != null)
		{
			obj9 = selectedBendingTopLinePattern2D.Name;
			if (obj9 != null)
			{
				goto IL_0190;
			}
		}
		else
		{
			obj9 = null;
		}
		obj9 = string.Empty;
		goto IL_0190;
		IL_01f3:
		FloorRebarSettings floorRebarSettings10;
		object obj10;
		floorRebarSettings10.SlabRebarTagFamilyName = (string)obj10;
		mKKHEPJV4cm.TagOffsetX_0 = TagOffsetXBottom2D;
		mKKHEPJV4cm.TagOffsetY_0 = TagOffsetYBottom2D;
		mKKHEPJV4cm.TagOffsetX_1 = TagOffsetXTop2D;
		mKKHEPJV4cm.TagOffsetY_1 = TagOffsetYTop2D;
		mKKHEPJV4cm.TagOffsetX_2 = TagOffsetXHat2D;
		mKKHEPJV4cm.TagOffsetY_2 = TagOffsetYHat2D;
		if (bool_28)
		{
			mKKHEPJV4cm.Save();
		}
		return mKKHEPJV4cm;
		IL_0080:
		floorRebarSettings.HatDimensionTypeName = (string)obj;
		mKKHEPJV4cm.UseBendingDetail2D = UseBendingDetail2D;
		floorRebarSettings8 = mKKHEPJV4cm;
		Element selectedBendingDetailType2D = SelectedBendingDetailType2D;
		if (selectedBendingDetailType2D != null)
		{
			obj8 = selectedBendingDetailType2D.Name;
			if (obj8 != null)
			{
				goto IL_00b3;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = string.Empty;
		goto IL_00b3;
		IL_01d4:
		floorRebarSettings3.SlabRebarTagTypeName = (string)obj3;
		floorRebarSettings10 = mKKHEPJV4cm;
		FamilySymbol selectedRebarTagType2D2 = SelectedRebarTagType2D;
		if (selectedRebarTagType2D2 == null)
		{
			obj10 = null;
		}
		else
		{
			obj10 = selectedRebarTagType2D2.FamilyName;
			if (obj10 != null)
			{
				goto IL_01f3;
			}
		}
		obj10 = string.Empty;
		goto IL_01f3;
	}

	private void XAVHqsdff0y(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedSlab")
		{
			iWqHqUJfIL4();
		}
	}

	public void UFHHqH3NTfA()
	{
		LogHelper.Log("CLEANUP: Starting ViewModel cleanup...");
		try
		{
			SlabUserSettingsStorage.MjHsCZNuPWS((SlabDetailingModel)CW0HK10nVrj, CurrentInfoSettings, IsCreate2DPresentation, SelectedDrawingMode);
			LN1HqnMiB5n(bool_28: true);
			LogHelper.Log("Settings saved successfully.");
		}
		catch (Exception ex)
		{
			LogHelper.Log("Error saving settings: " + ex.Message);
		}
		if (hf8HE3LNUiq)
		{
			LogHelper.Log("CLEANUP: Already disposed, skipping.");
			return;
		}
		hf8HE3LNUiq = true;
		try
		{
			if (CW0HK10nVrj != null)
			{
				LogHelper.Log($"CLEANUP: Unsubscribing events from {((SlabDetailingModel)CW0HK10nVrj).SlabList?.Count ?? 0} slabs...");
				((ObservableObject)CW0HK10nVrj).PropertyChanged -= XAVHqsdff0y;
				foreach (SlabDetailingSlab slab in ((SlabDetailingModel)CW0HK10nVrj).SlabList)
				{
					slab.PropertyChanged -= NjOHqCaHStK;
					foreach (SlabRebarSetItem rebarSet in slab.RebarSets)
					{
						rebarSet.PropertyChanged -= CfCHqiOOA7T;
					}
					int value = slab.SlabElementIds?.Count ?? 0;
					slab.SlabElementIds?.Clear();
					slab.BasePoint = null;
					LogHelper.Log($"CLEANUP: Cleared {value} element refs from slab {slab.LevelName}");
				}
				((SlabDetailingModel)CW0HK10nVrj).SlabList?.Clear();
				((SlabDetailingModel)CW0HK10nVrj).SelectedSlab = null;
				LogHelper.Log("CLEANUP: Model SlabList cleared.");
			}
			int value2 = wBuHEcfwYMd?.Count ?? 0;
			wBuHEcfwYMd?.Clear();
			wBuHEcfwYMd = null;
			LogHelper.Log($"CLEANUP: Cleared {value2} newly created rebar references.");
			PlanetCanvas = null;
			LogHelper.Log("CLEANUP: Canvas reference cleared.");
			FqpHKu1FGtU = null;
			LogHelper.Log("CLEANUP: Document reference cleared.");
			CW0HK10nVrj = null;
			LogHelper.Log("CLEANUP: Model reference cleared. Cleanup complete.");
		}
		catch (Exception ex2)
		{
			LogHelper.Log("CLEANUP ERROR: " + ex2.Message + "\n" + ex2.StackTrace);
		}
	}

	private void iWqHqUJfIL4()
	{
		f5pHgVHO6f9();
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab != null)
		{
			txRHKyuhxHg = null;
			peuHOSl3pet();
			yxhHqLEHMMe(((SlabDetailingModel)CW0HK10nVrj).SelectedSlab);
			LiYHqlLjA7M();
			UpdateCanvas();
		}
	}

	private void yxhHqLEHMMe(SlabDetailingSlab slabDetailingSlab_3)
	{
		slabDetailingSlab_3.PropertyChanged -= NjOHqCaHStK;
		slabDetailingSlab_3.PropertyChanged += NjOHqCaHStK;
		foreach (SlabRebarSetItem rebarSet in slabDetailingSlab_3.RebarSets)
		{
			rebarSet.PropertyChanged -= CfCHqiOOA7T;
			rebarSet.PropertyChanged += CfCHqiOOA7T;
		}
	}

	private void NjOHqCaHStK(object sender, PropertyChangedEventArgs e)
	{
		LiYHqlLjA7M();
		if (e.PropertyName == "IgnoreSmallHoles" || e.PropertyName == "SmallHoleThreshold")
		{
			txRHKyuhxHg = null;
		}
		peuHOSl3pet();
		UpdateCanvas();
	}

	private void CfCHqiOOA7T(object sender, PropertyChangedEventArgs e)
	{
		SlabRebarSetItem wiuZwXQHg0o = sender as SlabRebarSetItem;
		if (wiuZwXQHg0o != null && (e.PropertyName == "Diameter" || e.PropertyName == "Spacing") && wiuZwXQHg0o.Direction == "X")
		{
			SlabRebarSetItem slabRebarSetItem = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab?.RebarSets.FirstOrDefault((SlabRebarSetItem r) => r.Layer == wiuZwXQHg0o.Layer && r.Direction == "Y");
			if (slabRebarSetItem != null)
			{
				if (e.PropertyName == "Diameter" && slabRebarSetItem.Diameter != wiuZwXQHg0o.Diameter)
				{
					slabRebarSetItem.Diameter = wiuZwXQHg0o.Diameter;
				}
				if (e.PropertyName == "Spacing" && Math.Abs(slabRebarSetItem.Spacing - wiuZwXQHg0o.Spacing) > 0.1)
				{
					slabRebarSetItem.Spacing = wiuZwXQHg0o.Spacing;
				}
			}
		}
		UpdateCanvas();
	}

	private void xt0HqefyuLh()
	{
		List<string> list = (from RebarBarType x in new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(RebarBarType))
			orderby x.Name
			select x.Name).ToList();
		BarTypes.Clear();
		foreach (string item in list)
		{
			BarTypes.Add(item);
		}
	}

	private void LiYHqlLjA7M()
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null)
		{
			return;
		}
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		double num = Math.Min(selectedSlab.Length, selectedSlab.Width);
		double result = 4.0;
		if (!string.IsNullOrEmpty(selectedSlab.HatLengthFactor) && selectedSlab.HatLengthFactor.Contains("/"))
		{
			double.TryParse(selectedSlab.HatLengthFactor.Split('/').Last(), out result);
		}
		if (result == 0.0)
		{
			result = 4.0;
		}
		double offsetLength = num / result;
		foreach (SlabRebarSetItem rebarSet in selectedSlab.RebarSets)
		{
			rebarSet.SpanLength = ((rebarSet.Direction == "X") ? selectedSlab.Length : selectedSlab.Width);
			if (rebarSet.Layer == SlabRebarLayer.TopAdd)
			{
				rebarSet.OffsetLength = offsetLength;
			}
		}
	}

	private void LHgHqMTh6O3()
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null)
		{
			return;
		}
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		double num = Math.Min(selectedSlab.Length, selectedSlab.Width);
		string diameter = "D10";
		if (selectedSlab.Thickness < 100.0 && num < 3000.0)
		{
			diameter = "D8";
		}
		else if (!(selectedSlab.Thickness < 120.0) || num > 5000.0)
		{
			diameter = "D12";
		}
		double spacing = 150.0;
		if (num >= 3000.0)
		{
			if (!(num <= 6000.0))
			{
				spacing = 120.0;
			}
		}
		else
		{
			spacing = 200.0;
		}
		foreach (SlabRebarSetItem rebarSet in selectedSlab.RebarSets)
		{
			rebarSet.Diameter = diameter;
			rebarSet.Spacing = spacing;
		}
	}

	public List<SlabRebarSummaryRow> YxIHq9FwcMP()
	{
		List<SlabRebarSummaryRow> list = new List<SlabRebarSummaryRow>();
		if (CW0HK10nVrj == null || ((SlabDetailingModel)CW0HK10nVrj).SlabList == null)
		{
			return list;
		}
		foreach (SlabDetailingSlab slab in ((SlabDetailingModel)CW0HK10nVrj).SlabList)
		{
			SlabRebarSummaryRow slabRebarSummaryRow2 = new SlabRebarSummaryRow
			{
				Slab = slab,
				LevelName = slab.DisplayName,
				Cover = slab.Cover,
				HatFactor = slab.HatLengthFactor,
				DistributionRebar = ((!slab.IsCreateTopAddDistribution) ? "-" : $"D{slab.TopAddDistributionDiameter}a{slab.TopAddDistributionSpacing}"),
				SpacerRebar = ((!slab.IsCreateSpacer) ? "-" : $"D{slab.SpacerDiameter}a{slab.SpacerSpacingX}x{slab.SpacerSpacingY}")
			};
			SlabRebarSetItem slabRebarSetItem = slab.RebarSets.FirstOrDefault((SlabRebarSetItem r) => r.Layer == SlabRebarLayer.Bottom && r.Direction == "X");
			SlabRebarSetItem slabRebarSetItem2 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem r) => r.Layer == SlabRebarLayer.Bottom && r.Direction == "Y");
			slabRebarSummaryRow2.BottomRebarX = ((slab.IsCreateBottom && slabRebarSetItem != null) ? $"{slabRebarSetItem.Diameter}a{slabRebarSetItem.Spacing}" : "-");
			slabRebarSummaryRow2.BottomRebarY = ((slab.IsCreateBottom && slabRebarSetItem2 != null) ? $"{slabRebarSetItem2.Diameter}a{slabRebarSetItem2.Spacing}" : "-");
			SlabRebarSetItem slabRebarSetItem3 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem r) => r.Layer == SlabRebarLayer.Top && r.Direction == "X");
			SlabRebarSetItem slabRebarSetItem4 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem r) => r.Layer == SlabRebarLayer.Top && r.Direction == "Y");
			slabRebarSummaryRow2.TopRebarX = ((slab.IsCreateTop && slabRebarSetItem3 != null) ? $"{slabRebarSetItem3.Diameter}a{slabRebarSetItem3.Spacing}" : "-");
			slabRebarSummaryRow2.TopRebarY = ((slab.IsCreateTop && slabRebarSetItem4 != null) ? $"{slabRebarSetItem4.Diameter}a{slabRebarSetItem4.Spacing}" : "-");
			SlabRebarSetItem slabRebarSetItem5 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem r) => r.Layer == SlabRebarLayer.TopAdd && r.Direction == "X");
			SlabRebarSetItem slabRebarSetItem6 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem r) => r.Layer == SlabRebarLayer.TopAdd && r.Direction == "Y");
			slabRebarSummaryRow2.TopAddRebarX = ((slab.IsCreateTopAdd && slabRebarSetItem5 != null) ? $"{slabRebarSetItem5.Diameter}a{slabRebarSetItem5.Spacing}" : "-");
			slabRebarSummaryRow2.TopAddRebarY = ((slab.IsCreateTopAdd && slabRebarSetItem6 != null) ? $"{slabRebarSetItem6.Diameter}a{slabRebarSetItem6.Spacing}" : "-");
			list.Add(slabRebarSummaryRow2);
		}
		return list;
	}

	private List<(double, double)> TEgHqxDXhEG(List<(double, double)> list_9)
	{
		if (list_9.Count >= 3)
		{
			List<(double, double)> list = list_9.Distinct().ToList();
			if (list.Count >= 3)
			{
				(double, double) CKoZwIiLgHL = list.OrderBy(((double X, double Y) p) => p.Y).ThenBy(((double X, double Y) p) => p.X).First();
				List<(double, double)> list2 = list.Where(((double X, double Y) p) =>
				{
					(double, double) tuple = p;
					(double, double) tuple2 = CKoZwIiLgHL;
					return tuple.Item1 != tuple2.Item1 || tuple.Item2 != tuple2.Item2;
				}).OrderBy(((double X, double Y) p) => Math.Atan2(p.Y - CKoZwIiLgHL.Item2, p.X - CKoZwIiLgHL.Item1)).ThenBy(((double X, double Y) p) => (p.X - CKoZwIiLgHL.Item1) * (p.X - CKoZwIiLgHL.Item1) + (p.Y - CKoZwIiLgHL.Item2) * (p.Y - CKoZwIiLgHL.Item2))
					.ToList();
				List<(double, double)> list3 = new List<(double, double)> { CKoZwIiLgHL };
				foreach (var item in list2)
				{
					while (list3.Count > 1 && KqiHqjoXIPG(list3[list3.Count - 2], list3[list3.Count - 1], item) <= 0.0)
					{
						list3.RemoveAt(list3.Count - 1);
					}
					list3.Add(item);
				}
				return aF9HqmksZTI(list3);
			}
			return list;
		}
		return list_9.ToList();
	}

	private List<(double, double)> aF9HqmksZTI(List<(double, double)> list_9)
	{
		if (list_9.Count >= 3)
		{
			List<(double, double)> list = new List<(double, double)>();
			int count = list_9.Count;
			for (int i = 0; i < count; i++)
			{
				(double, double) valueTuple_ = list_9[(i - 1 + count) % count];
				(double, double) tuple = list_9[i];
				(double, double) valueTuple_2 = list_9[(i + 1) % count];
				if (!(Math.Abs(KqiHqjoXIPG(valueTuple_, tuple, valueTuple_2)) <= 0.1))
				{
					list.Add(tuple);
				}
			}
			if (list.Count >= 3)
			{
				return list;
			}
			return list_9;
		}
		return list_9;
	}

	private double KqiHqjoXIPG((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2)
	{
		return (valueTuple_1.Item1 - valueTuple_0.Item1) * (valueTuple_2.Item2 - valueTuple_0.Item2) - (valueTuple_1.Item2 - valueTuple_0.Item2) * (valueTuple_2.Item1 - valueTuple_0.Item1);
	}

	private double OPhHqNooiqX((double, double) valueTuple_0, (double, double) valueTuple_1)
	{
		double num = valueTuple_0.Item1 * valueTuple_1.Item1 + valueTuple_0.Item2 * valueTuple_1.Item2;
		double num2 = Math.Sqrt(valueTuple_0.Item1 * valueTuple_0.Item1 + valueTuple_0.Item2 * valueTuple_0.Item2);
		double num3 = Math.Sqrt(valueTuple_1.Item1 * valueTuple_1.Item1 + valueTuple_1.Item2 * valueTuple_1.Item2);
		if (!(num2 >= 1E-06) || !(num3 >= 1E-06))
		{
			return 90.0;
		}
		double val = num / (num2 * num3);
		val = Math.Max(-1.0, Math.Min(1.0, val));
		return Math.Acos(val) * 180.0 / Math.PI;
	}

	private double OWJHqceoqIm(double double_14, double double_15, double double_16, double double_17, double double_18, double double_19)
	{
		double num = double_18 - double_16;
		double num2 = double_19 - double_17;
		double num3 = num * num + num2 * num2;
		if (num3 >= 0.001)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((double_14 - double_16) * num + (double_15 - double_17) * num2) / num3));
			double num5 = double_16 + num4 * num;
			double num6 = double_17 + num4 * num2;
			return Math.Sqrt((double_14 - num5) * (double_14 - num5) + (double_15 - num6) * (double_15 - num6));
		}
		return Math.Sqrt((double_14 - double_16) * (double_14 - double_16) + (double_15 - double_17) * (double_15 - double_17));
	}

	private bool qrsHqTTCkbQ(double double_14, double double_15, List<(double, double)> list_9)
	{
		return SlabGeometryHelper.mLLnF6i8R1h(double_14, double_15, list_9);
	}

	private void mxrHq3Xgyef(SlabDetailingSlab slabDetailingSlab_3)
	{
		oLJHEzq63DX.Clear();
		if (slabDetailingSlab_3.BeamGeometries == null || slabDetailingSlab_3.BeamGeometries.Count <= 0)
		{
			HakHEA8ppeC = Array.Empty<ooASM5Zh91VkD0DYVSZ0>();
		}
		else
		{
			HakHEA8ppeC = new ooASM5Zh91VkD0DYVSZ0[slabDetailingSlab_3.BeamGeometries.Count];
			for (int i = 0; i < slabDetailingSlab_3.BeamGeometries.Count; i++)
			{
				List<(double X, double Y)> list = slabDetailingSlab_3.BeamGeometries[i];
				double num = double.MaxValue;
				double num2 = double.MaxValue;
				double num3 = double.MinValue;
				double num4 = double.MinValue;
				foreach (var item in list)
				{
					if (!(item.X >= num))
					{
						(num, _) = item;
					}
					if (!(item.X <= num3))
					{
						(num3, _) = item;
					}
					if (!(item.Y >= num2))
					{
						num2 = item.Y;
					}
					if (item.Y > num4)
					{
						num4 = item.Y;
					}
				}
				HakHEA8ppeC[i] = new ooASM5Zh91VkD0DYVSZ0
				{
					F85ZhxbOhI5 = num,
					uGqZhmxPngy = num2,
					swsZhjBUoBc = num3,
					rK3ZhN6SNmF = num4
				};
			}
		}
		if (slabDetailingSlab_3.ColumnGeometries == null || slabDetailingSlab_3.ColumnGeometries.Count <= 0)
		{
			hFVHEFbiqJj = Array.Empty<ooASM5Zh91VkD0DYVSZ0>();
		}
		else
		{
			hFVHEFbiqJj = new ooASM5Zh91VkD0DYVSZ0[slabDetailingSlab_3.ColumnGeometries.Count];
			for (int j = 0; j < slabDetailingSlab_3.ColumnGeometries.Count; j++)
			{
				List<(double X, double Y)> list2 = slabDetailingSlab_3.ColumnGeometries[j];
				double num5 = double.MaxValue;
				double num6 = double.MaxValue;
				double num7 = double.MinValue;
				double num8 = double.MinValue;
				foreach (var item2 in list2)
				{
					if (!(item2.X >= num5))
					{
						(num5, _) = item2;
					}
					if (!(item2.X <= num7))
					{
						(num7, _) = item2;
					}
					if (!(item2.Y >= num6))
					{
						num6 = item2.Y;
					}
					if (item2.Y > num8)
					{
						num8 = item2.Y;
					}
				}
				hFVHEFbiqJj[j] = new ooASM5Zh91VkD0DYVSZ0
				{
					F85ZhxbOhI5 = num5,
					uGqZhmxPngy = num6,
					swsZhjBUoBc = num7,
					rK3ZhN6SNmF = num8
				};
			}
		}
		if (slabDetailingSlab_3.WallGeometries == null || slabDetailingSlab_3.WallGeometries.Count <= 0)
		{
			wxXHEYZM5Yo = Array.Empty<ooASM5Zh91VkD0DYVSZ0>();
		}
		else
		{
			wxXHEYZM5Yo = new ooASM5Zh91VkD0DYVSZ0[slabDetailingSlab_3.WallGeometries.Count];
			for (int k = 0; k < slabDetailingSlab_3.WallGeometries.Count; k++)
			{
				List<(double X, double Y)> list3 = slabDetailingSlab_3.WallGeometries[k];
				double num9 = double.MaxValue;
				double num10 = double.MaxValue;
				double num11 = double.MinValue;
				double num12 = double.MinValue;
				foreach (var item3 in list3)
				{
					if (!(item3.X >= num9))
					{
						(num9, _) = item3;
					}
					if (!(item3.X <= num11))
					{
						(num11, _) = item3;
					}
					if (!(item3.Y >= num10))
					{
						num10 = item3.Y;
					}
					if (item3.Y > num12)
					{
						num12 = item3.Y;
					}
				}
				wxXHEYZM5Yo[k] = new ooASM5Zh91VkD0DYVSZ0
				{
					F85ZhxbOhI5 = num9,
					uGqZhmxPngy = num10,
					swsZhjBUoBc = num11,
					rK3ZhN6SNmF = num12
				};
			}
		}
		if (slabDetailingSlab_3.Panels == null || slabDetailingSlab_3.Panels.Count <= 0)
		{
			wQFHEda1F6e = Array.Empty<ooASM5Zh91VkD0DYVSZ0>();
		}
		else
		{
			wQFHEda1F6e = new ooASM5Zh91VkD0DYVSZ0[slabDetailingSlab_3.Panels.Count];
			for (int l = 0; l < slabDetailingSlab_3.Panels.Count; l++)
			{
				SlabPanel slabPanel2 = slabDetailingSlab_3.Panels[l];
				double num13 = double.MaxValue;
				double num14 = double.MaxValue;
				double num15 = double.MinValue;
				double num16 = double.MinValue;
				foreach (var boundaryVertex in slabPanel2.BoundaryVertices)
				{
					if (!(boundaryVertex.X >= num13))
					{
						(num13, _) = boundaryVertex;
					}
					if (!(boundaryVertex.X <= num15))
					{
						(num15, _) = boundaryVertex;
					}
					if (!(boundaryVertex.Y >= num14))
					{
						num14 = boundaryVertex.Y;
					}
					if (boundaryVertex.Y > num16)
					{
						num16 = boundaryVertex.Y;
					}
				}
				wQFHEda1F6e[l] = new ooASM5Zh91VkD0DYVSZ0
				{
					F85ZhxbOhI5 = num13,
					uGqZhmxPngy = num14,
					swsZhjBUoBc = num15,
					rK3ZhN6SNmF = num16
				};
			}
		}
		slhHEp2enKs.Clear();
		w47HEt8koMa.Clear();
		if (slabDetailingSlab_3.BeamGeometries != null)
		{
			slhHEp2enKs.AddRange(slabDetailingSlab_3.BeamGeometries);
		}
		if (slabDetailingSlab_3.ColumnGeometries != null)
		{
			slhHEp2enKs.AddRange(slabDetailingSlab_3.ColumnGeometries);
		}
		if (slabDetailingSlab_3.WallGeometries != null)
		{
			slhHEp2enKs.AddRange(slabDetailingSlab_3.WallGeometries);
		}
		w47HEt8koMa.AddRange(HakHEA8ppeC);
		w47HEt8koMa.AddRange(hFVHEFbiqJj);
		w47HEt8koMa.AddRange(wxXHEYZM5Yo);
	}

	private double JTSHqZXPbQW(SlabDetailingSlab slabDetailingSlab_3, double double_14, bool bool_28, double double_15, double double_16, bool bool_29)
	{
		List<List<(double, double)>> list = slhHEp2enKs;
		if (list.Count != 0)
		{
			List<ooASM5Zh91VkD0DYVSZ0> list2 = w47HEt8koMa;
			double val = 350.0;
			double num = (bool_29 ? (double_14 - 20.0) : (double_14 + 20.0));
			double double_17 = ((!bool_28) ? double_15 : num);
			double double_18 = ((!bool_28) ? num : double_15);
			if (!EjvHq2l3Oxn(double_17, double_18, slabDetailingSlab_3).HasValue)
			{
				for (int i = 0; i < list.Count; i++)
				{
					List<(double, double)> list3 = list[i];
					double num2;
					double num3;
					double num4;
					double num5;
					if (i >= list2.Count)
					{
						num2 = double.MaxValue;
						num3 = double.MinValue;
						num4 = double.MaxValue;
						num5 = double.MinValue;
						foreach (var item in list3)
						{
							if (!(item.Item1 >= num2))
							{
								(num2, _) = item;
							}
							if (!(item.Item1 <= num3))
							{
								(num3, _) = item;
							}
							if (!(item.Item2 >= num4))
							{
								num4 = item.Item2;
							}
							if (item.Item2 > num5)
							{
								num5 = item.Item2;
							}
						}
					}
					else
					{
						ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = list2[i];
						num2 = ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
						num3 = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc;
						num4 = ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
						num5 = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF;
					}
					if (bool_28)
					{
						if (!(double_15 >= num4 - 350.0) || !(double_15 <= num5 + 350.0))
						{
							continue;
						}
					}
					else if (double_15 < num2 - 350.0 || double_15 > num3 + 350.0)
					{
						continue;
					}
					List<double> list4 = p1SHqDNeKS0(list3, double_15, bool_28);
					if (list4.Count < 2)
					{
						continue;
					}
					list4.Sort();
					double num6 = Math.Min(num3 - num2, num5 - num4);
					double num7;
					if (!bool_29)
					{
						List<double> list5 = list4.Where((double v) => v > double_14 + 1.0).ToList();
						if (list5.Count == 0)
						{
							continue;
						}
						num7 = list5.Min();
					}
					else
					{
						List<double> list6 = list4.Where((double v) => v < double_14 - 1.0).ToList();
						if (list6.Count == 0)
						{
							continue;
						}
						num7 = list6.Max();
					}
					double num8 = Math.Abs(double_14 - num7);
					if (num8 > Math.Max(val, num6 + 1.0))
					{
						continue;
					}
					double num9 = (double_14 + num7) / 2.0;
					if (!qrsHqTTCkbQ(bool_28 ? num9 : double_15, bool_28 ? double_15 : num9, list3) || num8 > num6 + 1.0)
					{
						continue;
					}
					(double, double)? tuple3 = N82HOO4V2yG(slabDetailingSlab_3, double_14, bool_28, double_15);
					if (tuple3.HasValue)
					{
						double val2 = ((!bool_29) ? (tuple3.Value.Item2 - double_14) : (double_14 - tuple3.Value.Item1));
						num8 = Math.Min(num8, Math.Max(0.0, val2));
						if (num8 <= 1.0)
						{
							continue;
						}
					}
					return num8;
				}
				return 0.0;
			}
			return 0.0;
		}
		return 0.0;
	}

	private double MkKHqPc9Ixr(SlabDetailingSlab slabDetailingSlab_3, double double_14, bool bool_28, double double_15, double double_16, bool bool_29)
	{
		List<List<(double, double)>> list = slhHEp2enKs;
		if (list.Count != 0)
		{
			double num = (double_15 + double_16) / 2.0;
			List<ooASM5Zh91VkD0DYVSZ0> list2 = w47HEt8koMa;
			for (int i = 0; i < list.Count; i++)
			{
				List<(double, double)> list3 = list[i];
				double num2;
				double num3;
				double num4;
				double num5;
				if (i >= list2.Count)
				{
					num2 = double.MaxValue;
					num3 = double.MinValue;
					num4 = double.MaxValue;
					num5 = double.MinValue;
					foreach (var item in list3)
					{
						if (!(item.Item1 >= num2))
						{
							(num2, _) = item;
						}
						if (!(item.Item1 <= num3))
						{
							(num3, _) = item;
						}
						if (!(item.Item2 >= num4))
						{
							num4 = item.Item2;
						}
						if (item.Item2 > num5)
						{
							num5 = item.Item2;
						}
					}
				}
				else
				{
					ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = list2[i];
					num2 = ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
					num3 = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc;
					num4 = ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
					num5 = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF;
				}
				if (!bool_28)
				{
					if (!(num >= num2 - 350.0) || num > num3 + 350.0 || double_14 < num4 - 350.0 || double_14 > num5 + 350.0)
					{
						continue;
					}
				}
				else if (num < num4 - 350.0 || num > num5 + 350.0 || double_14 < num2 - 350.0 || double_14 > num3 + 350.0)
				{
					continue;
				}
				List<double> list4 = p1SHqDNeKS0(list3, num, bool_28);
				if (list4.Count >= 2 && double_14 >= list4.Min() - 350.0 && double_14 <= list4.Max() + 350.0)
				{
					double num6 = (bool_29 ? list4.Min() : list4.Max());
					(double, double)? tuple3 = N82HOO4V2yG(slabDetailingSlab_3, double_14, bool_28, num);
					if (tuple3.HasValue)
					{
						num6 = ((!bool_29) ? Math.Min(num6, tuple3.Value.Item2) : Math.Max(num6, tuple3.Value.Item1));
					}
					return num6;
				}
			}
			return double_14;
		}
		return double_14;
	}

	private double AmKHqRRNsg1(SlabDetailingSlab slabDetailingSlab_3, double double_14, bool bool_28, double double_15, bool bool_29)
	{
		double num = MkKHqPc9Ixr(slabDetailingSlab_3, double_14, bool_28, double_15, double_15, bool_29);
		if (!slabDetailingSlab_3.ExtendTopAddToCantileverBoundary)
		{
			return num;
		}
		(double, double)? tuple = N82HOO4V2yG(slabDetailingSlab_3, double_14, bool_28, double_15);
		if (tuple.HasValue)
		{
			double num2 = ((!bool_29) ? tuple.Value.Item2 : tuple.Value.Item1);
			double num3 = ((!bool_29) ? (num2 - num) : (num - num2));
			if (!(num3 > 50.0))
			{
				return num;
			}
			double num4 = Math.Min(num3 / 2.0, Math.Max(25.0, slabDetailingSlab_3.EffectiveCoverAnchor + 10.0));
			double num5 = (bool_29 ? (num - num4) : (num + num4));
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, bool_28 ? num5 : double_15, bool_28 ? double_15 : num5);
			if (slabPanel2 != null && !slabPanel2.IsCantileverRegion)
			{
				return num;
			}
			return num2;
		}
		return num;
	}

	private bool La4HqJV1BrY(SlabDetailingSlab slabDetailingSlab_3, string string_2, double double_14, double double_15, bool bool_28, bool bool_29, out double double_16)
	{
		double_16 = double_14;
		if (!slabDetailingSlab_3.ExtendTopAddToCantileverBoundary || string.IsNullOrEmpty(string_2) || !string_2.StartsWith("Beam:", StringComparison.Ordinal))
		{
			return false;
		}
		if (int.TryParse(string_2.Substring("Beam:".Length), out var result) && slabDetailingSlab_3.BeamGeometries != null && result >= 0 && result < slabDetailingSlab_3.BeamGeometries.Count)
		{
			List<(double, double)> list = slabDetailingSlab_3.BeamGeometries[result];
			if (list != null && list.Count >= 3)
			{
				List<double> list2 = p1SHqDNeKS0(list, double_15, bool_28);
				if (list2.Count >= 2)
				{
					double num = ((!bool_29) ? list2.Max() : list2.Min());
					(double, double)? tuple = N82HOO4V2yG(slabDetailingSlab_3, double_14, bool_28, double_15);
					if (!tuple.HasValue)
					{
						return false;
					}
					double num2 = (bool_29 ? tuple.Value.Item1 : tuple.Value.Item2);
					double num3 = ((!bool_29) ? (num2 - num) : (num - num2));
					if (!(num3 <= 50.0))
					{
						double num4 = Math.Min(num3 / 2.0, Math.Max(25.0, slabDetailingSlab_3.EffectiveCoverAnchor + 10.0));
						double num5 = (bool_29 ? (num - num4) : (num + num4));
						double XI9ZwOQUfho = (bool_28 ? num5 : double_15);
						double rjJZwqxLZNa = ((!bool_28) ? num5 : double_15);
						if (slabDetailingSlab_3.Panels.Any((SlabPanel panel) => !panel.IsCantileverRegion && panel.BoundaryVertices != null && panel.BoundaryVertices.Count >= 3 && qrsHqTTCkbQ(XI9ZwOQUfho, rjJZwqxLZNa, panel.BoundaryVertices) && !panel.HoleVertices.Any((List<(double X, double Y)> hole) => qrsHqTTCkbQ(XI9ZwOQUfho, rjJZwqxLZNa, hole))))
						{
							return false;
						}
						double_16 = ((!bool_29) ? (num2 - slabDetailingSlab_3.EffectiveCoverAnchor) : (num2 + slabDetailingSlab_3.EffectiveCoverAnchor));
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private List<double> p1SHqDNeKS0(List<(double, double)> list_9, double double_14, bool bool_28)
	{
		List<double> list = new List<double>();
		for (int i = 0; i < list_9.Count; i++)
		{
			(double, double) tuple = list_9[i];
			(double, double) tuple2 = list_9[(i + 1) % list_9.Count];
			if (!bool_28)
			{
				if (tuple.Item1 > double_14 != tuple2.Item1 > double_14)
				{
					double item = tuple.Item2 + (double_14 - tuple.Item1) * (tuple2.Item2 - tuple.Item2) / (tuple2.Item1 - tuple.Item1);
					list.Add(item);
				}
			}
			else if (tuple.Item2 > double_14 != tuple2.Item2 > double_14)
			{
				double item2 = tuple.Item1 + (double_14 - tuple.Item2) * (tuple2.Item1 - tuple.Item1) / (tuple2.Item2 - tuple.Item2);
				list.Add(item2);
			}
		}
		return list.OrderBy((double v) => v).ToList();
	}

	private bool m4jHqb556L8(List<(double, double)> list_9, double double_14)
	{
		return SlabGeometryHelper.duMnFrMNSX2(list_9) <= double_14;
	}

	private bool JCiHqvDwFJj(double double_14, double double_15, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3.SlabCoverageRegions == null || slabDetailingSlab_3.SlabCoverageRegions.Count <= 0)
		{
			if (svYHaP8LTi9(slabDetailingSlab_3.HoleVertices))
			{
				return false;
			}
			if (slabDetailingSlab_3.Panels != null && slabDetailingSlab_3.Panels.Count > 0)
			{
				for (int i = 0; i < slabDetailingSlab_3.Panels.Count; i++)
				{
					SlabPanel slabPanel2 = slabDetailingSlab_3.Panels[i];
					if (wQFHEda1F6e != null && i < wQFHEda1F6e.Length)
					{
						ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = wQFHEda1F6e[i];
						if (double_14 < ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5 || double_14 > ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc || double_15 < ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy || double_15 > ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF)
						{
							continue;
						}
					}
					if (!qrsHqTTCkbQ(double_14, double_15, slabPanel2.BoundaryVertices))
					{
						continue;
					}
					bool flag = false;
					if (slabPanel2.HoleVertices != null)
					{
						foreach (List<(double, double)> holeVertex in slabPanel2.HoleVertices)
						{
							if ((!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(holeVertex, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_14, double_15, holeVertex))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						return true;
					}
				}
			}
			if (slabDetailingSlab_3.BoundaryLoops != null)
			{
				foreach (List<(double, double)> boundaryLoop in slabDetailingSlab_3.BoundaryLoops)
				{
					if (!qrsHqTTCkbQ(double_14, double_15, boundaryLoop))
					{
						continue;
					}
					if (slabDetailingSlab_3.HoleVertices != null)
					{
						foreach (List<(double, double)> holeVertex2 in slabDetailingSlab_3.HoleVertices)
						{
							if ((!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(holeVertex2, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_14, double_15, holeVertex2))
							{
								return false;
							}
						}
					}
					return true;
				}
			}
			if (slabDetailingSlab_3.BoundaryLoops != null)
			{
				foreach (List<(double, double)> boundaryLoop2 in slabDetailingSlab_3.BoundaryLoops)
				{
					double num = 2.0;
					if (!qrsHqTTCkbQ(double_14 + num, double_15, boundaryLoop2) && !qrsHqTTCkbQ(double_14 - num, double_15, boundaryLoop2) && !qrsHqTTCkbQ(double_14, double_15 + num, boundaryLoop2) && !qrsHqTTCkbQ(double_14, double_15 - num, boundaryLoop2))
					{
						continue;
					}
					if (slabDetailingSlab_3.HoleVertices != null)
					{
						foreach (List<(double, double)> holeVertex3 in slabDetailingSlab_3.HoleVertices)
						{
							if ((!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(holeVertex3, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_14, double_15, holeVertex3))
							{
								return false;
							}
						}
					}
					return true;
				}
			}
			return false;
		}
		return hQsHOuTBVch(slabDetailingSlab_3, double_14, double_15);
		bool svYHaP8LTi9(IEnumerable<List<(double, double)>> ienumerable_0)
		{
			if (ienumerable_0 == null)
			{
				return false;
			}
			foreach (List<(double, double)> item in ienumerable_0)
			{
				if (item != null && item.Count >= 3 && (!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(item, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_14, double_15, item))
				{
					return true;
				}
			}
			return false;
		}
	}

	private List<(double, double)> S2fHqBs80YE(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3, bool bool_29 = false)
	{
		(bool, bool, long, long, long) key = (bool_28, bool_29, (long)Math.Round(double_14 * 10.0), (long)Math.Round(double_15 * 10.0), (long)Math.Round(double_16 * 10.0));
		if (!oLJHEzq63DX.TryGetValue(key, out var value))
		{
			List<double> list = new List<double>();
			list.Add(double_15);
			list.Add(double_16);
			list.AddRange(kSyHO5tB5Ik(slabDetailingSlab_3, double_14, bool_28));
			if (slabDetailingSlab_3.BeamGeometries != null)
			{
				for (int i = 0; i < slabDetailingSlab_3.BeamGeometries.Count; i++)
				{
					List<(double, double)> list2 = slabDetailingSlab_3.BeamGeometries[i];
					if (list2 == null || list2.Count < 3 || !LKoHqwDBtCs(i, bool_28, slabDetailingSlab_3))
					{
						continue;
					}
					if (HakHEA8ppeC != null && i < HakHEA8ppeC.Length)
					{
						ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = HakHEA8ppeC[i];
						if ((bool_28 && (double_14 < ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy || double_14 > ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF)) || (!bool_28 && (double_14 < ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5 || double_14 > ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc)))
						{
							continue;
						}
					}
					list.AddRange(from num22 in p1SHqDNeKS0(list2, double_14, bool_28)
						where !(num22 < double_15) && num22 <= double_16
						select num22);
				}
			}
			List<double> list3 = new List<double>();
			foreach (double item2 in list.OrderBy((double result) => result))
			{
				if (list3.Count == 0 || Math.Abs(item2 - list3.Last()) > 0.5)
				{
					list3.Add(item2);
				}
			}
			if ((slabDetailingSlab_3.LevelName == "TẦNG 2" && Math.Abs(double_14 - 3000.0) < 10.0) & bool_28)
			{
				LogHelper.Log($"[DEBUG GetValidSegments] Y={double_14:F0}, sorted={string.Join(", ", list3.Select((double v) => v.ToString("F1")))}");
			}
			List<(double, double)> list4 = new List<(double, double)>();
			for (int num = 0; num < list3.Count - 1; num++)
			{
				double num2 = list3[num];
				double num3 = list3[num + 1];
				if (!(num3 - num2 >= 1.0))
				{
					continue;
				}
				double num4 = (num2 + num3) / 2.0;
				bool flag;
				if (flag = ((!bool_28) ? JCiHqvDwFJj(double_14, num4, slabDetailingSlab_3) : JCiHqvDwFJj(num4, double_14, slabDetailingSlab_3)))
				{
					double double_17 = ((!bool_28) ? double_14 : num4);
					double double_18 = ((!bool_28) ? num4 : double_14);
					if (WSFHqQo2lDC(double_17, double_18, bool_28, slabDetailingSlab_3))
					{
						flag = false;
					}
				}
				if (!flag && slabDetailingSlab_3.IgnoreSmallHoles && num3 - num2 <= slabDetailingSlab_3.SmallHoleThreshold && !XiOHq6U2cbc(num2, num3, double_14, bool_28, slabDetailingSlab_3) && GfYHqrWJCRs(num2, num3, double_14, bool_28, slabDetailingSlab_3) && slabDetailingSlab_3.Panels != null)
				{
					foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
					{
						double num5 = ((!bool_28) ? panel.BoundaryVertices.Min(((double X, double Y) v) => v.Y) : panel.BoundaryVertices.Min(((double X, double Y) v) => v.X));
						double num6 = ((!bool_28) ? panel.BoundaryVertices.Max(((double X, double Y) v) => v.Y) : panel.BoundaryVertices.Max(((double X, double Y) v) => v.X));
						double num7 = ((!bool_28) ? panel.BoundaryVertices.Min(((double X, double Y) v) => v.X) : panel.BoundaryVertices.Min(((double X, double Y) v) => v.Y));
						double num8 = ((!bool_28) ? panel.BoundaryVertices.Max(((double X, double Y) v) => v.X) : panel.BoundaryVertices.Max(((double X, double Y) v) => v.Y));
						if (!(double_14 >= num7 - 300.0) || !(double_14 <= num8 + 300.0) || !(num2 >= num5 - 300.0) || num3 > num6 + 300.0)
						{
							continue;
						}
						bool flag2 = false;
						for (int num9 = 0; num9 < list3.Count - 1; num9++)
						{
							double num10 = list3[num9];
							double num11 = list3[num9 + 1];
							if (num11 - num10 >= 1.0)
							{
								double num12 = (num10 + num11) / 2.0;
								double double_19 = ((!bool_28) ? double_14 : num12);
								double double_20 = ((!bool_28) ? num12 : double_14);
								if (qrsHqTTCkbQ(double_19, double_20, panel.BoundaryVertices))
								{
									flag2 = true;
									break;
								}
							}
						}
						if (flag2)
						{
							LogHelper.Log($"[NOTCH FILLED] Panel={panel.Mark}, Coord={double_14:F0}, forX={bool_28}, Seg=[{num2:F0}, {num3:F0}] filled because it is small ({num3 - num2:F0} <= {slabDetailingSlab_3.SmallHoleThreshold:F0})");
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
				double num13 = Math.Max(1000.0, ((SlabDetailingModel)CW0HK10nVrj).InternalBeamWidth + 100.0);
				bool flag3 = false;
				if (bool_29 && list4.Count > 0)
				{
					double item = list4.Last().Item2;
					double num14 = num2;
					double num15 = num14 - item;
					double num16 = (item + num14) / 2.0;
					double double_21 = ((!bool_28) ? double_14 : num16);
					double double_22 = ((!bool_28) ? num16 : double_14);
					bool flag4 = WSFHqQo2lDC(double_21, double_22, bool_28, slabDetailingSlab_3);
					if (!xlIHqhNRnXC(item, num14, double_14, bool_28, slabDetailingSlab_3) && !flag4)
					{
						if (XCUHqyroLPH(double_21, double_22, bool_28, slabDetailingSlab_3))
						{
							flag3 = true;
						}
						if (!flag3 && num15 < num13)
						{
							flag3 = true;
						}
					}
				}
				if ((bool_29 && list4.Count > 0) & flag3)
				{
					bool flag5 = false;
					(double, double) tuple = list4.Last();
					double num17 = (tuple.Item1 + tuple.Item2) / 2.0;
					double num18 = (num2 + num3) / 2.0;
					double double_23 = ((!bool_28) ? double_14 : num17);
					double double_24 = ((!bool_28) ? num17 : double_14);
					double double_25 = ((!bool_28) ? double_14 : num18);
					double double_26 = ((!bool_28) ? num18 : double_14);
					SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_23, double_24);
					SlabPanel slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_25, double_26);
					if (slabPanel2 != null && slabPanel3 != null && slabPanel2 != slabPanel3)
					{
						double num19 = Math.Abs(slabPanel2.ElevationTop - slabPanel3.ElevationTop);
						double num20 = Math.Abs(slabPanel2.ElevationBottom - slabPanel3.ElevationBottom);
						double num21 = ((slabDetailingSlab_3.SplitThreshold <= 0.0) ? 100.0 : slabDetailingSlab_3.SplitThreshold);
						if (!(num19 <= num21) || num20 > num21)
						{
							flag5 = true;
						}
					}
					if (flag5)
					{
						flag3 = false;
					}
				}
				if (!((bool_29 && list4.Count > 0) & flag3))
				{
					list4.Add((num2, num3));
					continue;
				}
				(double, double) tuple2 = list4.Last();
				list4[list4.Count - 1] = (tuple2.Item1, num3);
			}
			list4.RemoveAll(((double Start, double End) s) => s.End - s.Start < 50.0);
			LnQHqIokwZF(double_14, bool_28, slabDetailingSlab_3, list4);
			YiIHq0bE0Tn(double_14, bool_28, slabDetailingSlab_3, list4);
			list4.RemoveAll(((double Start, double End) s) => s.End - s.Start < 50.0);
			jjbHOgeOpf3(slabDetailingSlab_3, double_14, bool_28, list4);
			list4.RemoveAll(((double Start, double End) s) => yCMHqGtbvwa(double_14, s.Start, s.End, bool_28, slabDetailingSlab_3));
			if ((slabDetailingSlab_3.LevelName == "TẦNG 2" && Math.Abs(double_14 - 3000.0) < 10.0) & bool_28)
			{
				LogHelper.Log($"[DEBUG GetValidSegments] Y={double_14:F0}, returned={string.Join(", ", list4.Select(((double Start, double End) s) => $"({s.Start:F1}, {s.End:F1})"))}");
			}
			oLJHEzq63DX[key] = list4;
			return list4;
		}
		return value;
	}

	private bool yCMHqGtbvwa(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (double_16 - double_15 > 1.0)
		{
			if (!zH3HaJbokc7(slabDetailingSlab_3.BeamGeometries, HakHEA8ppeC))
			{
				if (!zH3HaJbokc7(slabDetailingSlab_3.WallGeometries, wxXHEYZM5Yo))
				{
					if (zH3HaJbokc7(slabDetailingSlab_3.ColumnGeometries, hFVHEFbiqJj))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return true;
		}
		return true;
		bool pJtHaRxswyp(List<(double, double)> list_9, ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ0_4)
		{
			if (list_9 == null || list_9.Count < 3)
			{
				return false;
			}
			if (!bool_28)
			{
				if (!(double_14 >= ooASM5Zh91VkD0DYVSZ0_4.F85ZhxbOhI5 - 1.0) || !(double_14 <= ooASM5Zh91VkD0DYVSZ0_4.swsZhjBUoBc + 1.0))
				{
					return false;
				}
				if (!(double_16 >= ooASM5Zh91VkD0DYVSZ0_4.uGqZhmxPngy - 1.0) || double_15 > ooASM5Zh91VkD0DYVSZ0_4.rK3ZhN6SNmF + 1.0)
				{
					return false;
				}
			}
			else
			{
				if (!(double_14 >= ooASM5Zh91VkD0DYVSZ0_4.uGqZhmxPngy - 1.0) || !(double_14 <= ooASM5Zh91VkD0DYVSZ0_4.rK3ZhN6SNmF + 1.0))
				{
					return false;
				}
				if (!(double_16 >= ooASM5Zh91VkD0DYVSZ0_4.F85ZhxbOhI5 - 1.0) || !(double_15 <= ooASM5Zh91VkD0DYVSZ0_4.swsZhjBUoBc + 1.0))
				{
					return false;
				}
			}
			List<double> list = p1SHqDNeKS0(list_9, double_14, bool_28);
			for (int i = 0; i + 1 < list.Count; i++)
			{
				double num = list[i];
				double num2 = list[i + 1];
				double num3 = (num + num2) / 2.0;
				double double_17 = ((!bool_28) ? double_14 : num3);
				double double_18 = ((!bool_28) ? num3 : double_14);
				if (qrsHqTTCkbQ(double_17, double_18, list_9) && double_15 >= num - 1.0 && double_16 <= num2 + 1.0)
				{
					return true;
				}
			}
			return false;
		}
		bool zH3HaJbokc7(List<List<(double, double)>> list_9, ooASM5Zh91VkD0DYVSZ0[] ooASM5Zh91VkD0DYVSZ0_4)
		{
			if (list_9 == null || ooASM5Zh91VkD0DYVSZ0_4 == null)
			{
				return false;
			}
			int num = Math.Min(list_9.Count, ooASM5Zh91VkD0DYVSZ0_4.Length);
			for (int i = 0; i < num; i++)
			{
				if (pJtHaRxswyp(list_9[i], ooASM5Zh91VkD0DYVSZ0_4[i]))
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool xlIHqhNRnXC(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3.HoleVertices == null || !slabDetailingSlab_3.HoleVertices.Any((List<(double X, double Y)> hole) =>
		{
			if (hole == null || hole.Count < 3)
			{
				return false;
			}
			if (slabDetailingSlab_3.IgnoreSmallHoles && m4jHqb556L8(hole, slabDetailingSlab_3.SmallHoleThreshold))
			{
				return false;
			}
			double[] array = new double[3] { 0.2, 0.5, 0.8 };
			foreach (double num in array)
			{
				double num2 = double_14 + (double_15 - double_14) * num;
				double double_17 = ((!bool_28) ? double_16 : num2);
				double double_18 = ((!bool_28) ? num2 : double_16);
				if (SlabGeometryHelper.mLLnF6i8R1h(double_17, double_18, hole))
				{
					return true;
				}
			}
			return false;
		}))
		{
			if (slabDetailingSlab_3.Panels != null)
			{
				foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
				{
					if (panel.HoleVertices != null && panel.HoleVertices.Any((List<(double X, double Y)> hole) =>
					{
						if (hole == null || hole.Count < 3)
						{
							return false;
						}
						if (slabDetailingSlab_3.IgnoreSmallHoles && m4jHqb556L8(hole, slabDetailingSlab_3.SmallHoleThreshold))
						{
							return false;
						}
						double[] array = new double[3] { 0.2, 0.5, 0.8 };
						foreach (double num in array)
						{
							double num2 = double_14 + (double_15 - double_14) * num;
							double double_17 = ((!bool_28) ? double_16 : num2);
							double double_18 = ((!bool_28) ? num2 : double_16);
							if (SlabGeometryHelper.mLLnF6i8R1h(double_17, double_18, hole))
							{
								return true;
							}
						}
						return false;
					}))
					{
						return true;
					}
				}
			}
			return false;
		}
		return true;
	}

	private bool LKoHqwDBtCs(int int_7, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3.BeamGeometries == null || int_7 < 0 || int_7 >= slabDetailingSlab_3.BeamGeometries.Count)
		{
			return false;
		}
		ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1;
		if (HakHEA8ppeC == null || int_7 >= HakHEA8ppeC.Length)
		{
			List<(double, double)> source = slabDetailingSlab_3.BeamGeometries[int_7];
			ooASM5Zh91VkD0DYVSZ1 = new ooASM5Zh91VkD0DYVSZ0
			{
				F85ZhxbOhI5 = source.Min(((double X, double Y) point) => point.X),
				swsZhjBUoBc = source.Max(((double X, double Y) point) => point.X),
				uGqZhmxPngy = source.Min(((double X, double Y) point) => point.Y),
				rK3ZhN6SNmF = source.Max(((double X, double Y) point) => point.Y)
			};
		}
		else
		{
			ooASM5Zh91VkD0DYVSZ1 = HakHEA8ppeC[int_7];
		}
		double num = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
		double num2 = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
		if (bool_28)
		{
			return num >= num2;
		}
		return num2 >= num;
	}

	private bool WSFHqQo2lDC(double double_14, double double_15, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3.BeamGeometries == null)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < slabDetailingSlab_3.BeamGeometries.Count)
			{
				List<(double, double)> list = slabDetailingSlab_3.BeamGeometries[num];
				if (list != null && list.Count >= 3 && LKoHqwDBtCs(num, bool_28, slabDetailingSlab_3))
				{
					if (HakHEA8ppeC != null && num < HakHEA8ppeC.Length)
					{
						ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = HakHEA8ppeC[num];
						if (double_14 < ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5 || double_14 > ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc || double_15 < ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy || double_15 > ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF)
						{
							goto IL_002b;
						}
					}
					if (qrsHqTTCkbQ(double_14, double_15, list))
					{
						break;
					}
				}
				goto IL_002b;
			}
			return false;
			IL_002b:
			num++;
		}
		return true;
	}

	private bool XiOHq6U2cbc(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		double[] array = new double[3] { 0.25, 0.5, 0.75 };
		foreach (double num in array)
		{
			double num2 = double_14 + (double_15 - double_14) * num;
			double double_17 = ((!bool_28) ? double_16 : num2);
			double double_18 = (bool_28 ? double_16 : num2);
			if (XCUHqyroLPH(double_17, double_18, bool_28, slabDetailingSlab_3))
			{
				return true;
			}
		}
		return false;
	}

	private bool GfYHqrWJCRs(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (!WisHqXQqDjW(double_14 - 10.0, double_16, bool_28, slabDetailingSlab_3))
		{
			return false;
		}
		return WisHqXQqDjW(double_15 + 10.0, double_16, bool_28, slabDetailingSlab_3);
	}

	private bool WisHqXQqDjW(double double_14, double double_15, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		double double_16 = (bool_28 ? double_14 : double_15);
		double double_17 = ((!bool_28) ? double_14 : double_15);
		if (!JCiHqvDwFJj(double_16, double_17, slabDetailingSlab_3))
		{
			return XCUHqyroLPH(double_16, double_17, bool_28, slabDetailingSlab_3);
		}
		return true;
	}

	private void YiIHq0bE0Tn(double double_14, bool bool_28, SlabDetailingSlab slabDetailingSlab_3, List<(double, double)> list_9)
	{
		if (list_9.Count == 0 || slabDetailingSlab_3.Panels == null || slabDetailingSlab_3.Panels.Count < 2)
		{
			return;
		}
		double num = ((slabDetailingSlab_3.SplitThreshold <= 0.0) ? 100.0 : slabDetailingSlab_3.SplitThreshold);
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
		{
			if (!(panel.ElevationTop >= num2))
			{
				num2 = panel.ElevationTop;
			}
			if (panel.ElevationTop > num3)
			{
				num3 = panel.ElevationTop;
			}
		}
		if (!(num3 - num2 > num))
		{
			return;
		}
		List<(double, double)> list = new List<(double, double)>();
		foreach (var item in list_9)
		{
			double num4 = item.Item1;
			double num5 = double.NaN;
			var (num6, _) = item;
			var (num7, _) = item;
			for (; num7 <= item.Item2 + 0.1; num7 += 50.0)
			{
				double double_15 = ((!bool_28) ? double_14 : num7);
				double double_16 = ((!bool_28) ? num7 : double_14);
				double? num8 = EjvHq2l3Oxn(double_15, double_16, slabDetailingSlab_3);
				if (!num8.HasValue)
				{
					continue;
				}
				if (!double.IsNaN(num5) && Math.Abs(num8.Value - num5) > num)
				{
					double num9 = (num6 + num7) / 2.0;
					if (!(num9 - num4 <= 1.0))
					{
						list.Add((num4, num9));
					}
					num4 = num9;
					if (LogHelper.IsEnabled)
					{
						LogHelper.Log($"[ELEV SPLIT] forX={bool_28} coord={double_14:F0} cat tai {num9:F0} (cote {num5:F0} -> {num8.Value:F0}, lech > {num:F0}mm).");
					}
				}
				num5 = num8.Value;
				num6 = num7;
			}
			if (item.Item2 - num4 > 1.0)
			{
				list.Add((num4, item.Item2));
			}
		}
		list_9.Clear();
		list_9.AddRange(list);
	}

	private double? EjvHq2l3Oxn(double double_14, double double_15, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3.Panels != null)
		{
			double? result = null;
			List<SlabPanel> list = slabDetailingSlab_3.Panels.Where((SlabPanel panel) => panel.BoundaryVertices != null && panel.BoundaryVertices.Count >= 3 && qrsHqTTCkbQ(double_14, double_15, panel.BoundaryVertices)).ToList();
			if (list.Any((SlabPanel panel) => !panel.IsCantileverRegion))
			{
				list = list.Where((SlabPanel panel) => !panel.IsCantileverRegion).ToList();
			}
			{
				foreach (SlabPanel item in list)
				{
					if (!result.HasValue || item.ElevationTop > result.Value)
					{
						result = item.ElevationTop;
					}
				}
				return result;
			}
		}
		return null;
	}

	private double ArdHqfPo2dB(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3, double double_17)
	{
		int num = Math.Sign(double_15 - double_14);
		if (num != 0)
		{
			double num2 = ((slabDetailingSlab_3.SplitThreshold <= 0.0) ? 100.0 : slabDetailingSlab_3.SplitThreshold);
			double num3 = double_14;
			double num4 = double_14;
			double? num5;
			while (true)
			{
				if (!((num <= 0) ? (num4 >= double_15) : (num4 <= double_15)))
				{
					return double_15;
				}
				double double_18 = (bool_28 ? num4 : double_16);
				double double_19 = (bool_28 ? double_16 : num4);
				num5 = EjvHq2l3Oxn(double_18, double_19, slabDetailingSlab_3);
				if (num5.HasValue)
				{
					if (Math.Abs(num5.Value - double_17) > num2)
					{
						break;
					}
					num3 = num4;
				}
				num4 += 25.0 * (double)num;
			}
			LogHelper.Log($"[ZONE JOIN] Dung keo dai tai {num3:F0}: gap panel cao do {num5.Value:F0} (moc {double_17:F0}, lech > {num2:F0}mm).");
			return num3;
		}
		return double_15;
	}

	private void LnQHqIokwZF(double double_14, bool bool_28, SlabDetailingSlab slabDetailingSlab_3, List<(double, double)> list_9)
	{
		if (slabDetailingSlab_3.ZoneJoins == null || slabDetailingSlab_3.ZoneJoins.Count == 0 || list_9.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (SlabZoneJoinRange zoneJoin in slabDetailingSlab_3.ZoneJoins)
		{
			if (zoneJoin.ForX != bool_28 || double_14 < zoneJoin.TargetCoordMin - 1.0 || !(double_14 <= zoneJoin.TargetCoordMax + 1.0))
			{
				continue;
			}
			for (int i = 0; i < list_9.Count; i++)
			{
				double num = Math.Min(list_9[i].Item2, zoneJoin.TargetEnd) - Math.Max(list_9[i].Item1, zoneJoin.TargetStart);
				if (!(num > 0.0))
				{
					continue;
				}
				double num2 = list_9[i].Item2 - list_9[i].Item1;
				if (num2 <= 0.0 || num < num2 * 0.5)
				{
					continue;
				}
				double num3 = (list_9[i].Item1 + list_9[i].Item2) / 2.0;
				double? num4 = EjvHq2l3Oxn((!bool_28) ? double_14 : num3, (!bool_28) ? num3 : double_14, slabDetailingSlab_3);
				double num5 = Math.Min(list_9[i].Item1, zoneJoin.SourceStart);
				double num6 = Math.Max(list_9[i].Item2, zoneJoin.SourceEnd);
				if (num4.HasValue)
				{
					if (!(num5 >= list_9[i].Item1))
					{
						num5 = ArdHqfPo2dB(list_9[i].Item1, num5, double_14, bool_28, slabDetailingSlab_3, num4.Value);
					}
					if (num6 > list_9[i].Item2)
					{
						num6 = ArdHqfPo2dB(list_9[i].Item2, num6, double_14, bool_28, slabDetailingSlab_3, num4.Value);
					}
				}
				if (!(Math.Abs(num5 - list_9[i].Item1) <= 0.01) || !(Math.Abs(num6 - list_9[i].Item2) <= 0.01))
				{
					if (LogHelper.IsEnabled)
					{
						LogHelper.Log($"[ZONE JOIN] Ap dung tai coord={double_14:F0}: [{list_9[i].Item1:F0},{list_9[i].Item2:F0}] -> [{num5:F0},{num6:F0}]");
					}
					list_9[i] = (num5, num6);
					flag = true;
				}
				else if (LogHelper.IsEnabled)
				{
					LogHelper.Log($"[ZONE JOIN] Khop doan tai coord={double_14:F0} nhung KHONG doi: [{list_9[i].Item1:F0},{list_9[i].Item2:F0}], nguon=[{zoneJoin.SourceStart:F0},{zoneJoin.SourceEnd:F0}]");
				}
			}
		}
		if (!flag)
		{
			return;
		}
		list_9.Sort(((double Start, double End) a, (double Start, double End) b) => a.Start.CompareTo(b.Start));
		for (int num7 = list_9.Count - 1; num7 > 0; num7--)
		{
			if (!(list_9[num7].Item1 > list_9[num7 - 1].Item2 + 1.0))
			{
				list_9[num7 - 1] = (list_9[num7 - 1].Item1, Math.Max(list_9[num7 - 1].Item2, list_9[num7].Item2));
				list_9.RemoveAt(num7);
			}
		}
	}

	private bool XCUHqyroLPH(double double_14, double double_15, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		double num = 10.0;
		double double_16 = (bool_28 ? (double_14 - num) : double_14);
		double double_17 = ((!bool_28) ? (double_15 - num) : double_15);
		double double_18 = (bool_28 ? (double_14 + num) : double_14);
		double double_19 = ((!bool_28) ? (double_15 + num) : double_15);
		if (slabDetailingSlab_3.BeamGeometries != null)
		{
			foreach (List<(double, double)> beamGeometry in slabDetailingSlab_3.BeamGeometries)
			{
				if (SlabGeometryHelper.mLLnF6i8R1h(double_14, double_15, beamGeometry) || SlabGeometryHelper.mLLnF6i8R1h(double_16, double_17, beamGeometry) || SlabGeometryHelper.mLLnF6i8R1h(double_18, double_19, beamGeometry))
				{
					return true;
				}
			}
		}
		if (slabDetailingSlab_3.WallGeometries != null)
		{
			foreach (List<(double, double)> wallGeometry in slabDetailingSlab_3.WallGeometries)
			{
				if (SlabGeometryHelper.mLLnF6i8R1h(double_14, double_15, wallGeometry) || SlabGeometryHelper.mLLnF6i8R1h(double_16, double_17, wallGeometry) || SlabGeometryHelper.mLLnF6i8R1h(double_18, double_19, wallGeometry))
				{
					return true;
				}
			}
		}
		if (slabDetailingSlab_3.ColumnGeometries != null)
		{
			foreach (List<(double, double)> columnGeometry in slabDetailingSlab_3.ColumnGeometries)
			{
				if (SlabGeometryHelper.mLLnF6i8R1h(double_14, double_15, columnGeometry) || SlabGeometryHelper.mLLnF6i8R1h(double_16, double_17, columnGeometry) || SlabGeometryHelper.mLLnF6i8R1h(double_18, double_19, columnGeometry))
				{
					return true;
				}
			}
		}
		return false;
	}

	private List<(double, double, double)> qjYHqSCUmOg(double double_14, (double, double) valueTuple_0, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		List<(double, double, double)> list = new List<(double, double, double)>();
		double referenceElevationTop = slabDetailingSlab_3.ReferenceElevationTop;
		LogHelper.Log($"SplitSegments: fixed={double_14:F0}, seg=[{valueTuple_0.Item1:F0}-{valueTuple_0.Item2:F0}], forX={bool_28}");
		double num = 50.0;
		double num2 = valueTuple_0.Item1;
		double num3 = double.NaN;
		var (num4, _) = valueTuple_0;
		for (; !(num4 > valueTuple_0.Item2 + num); num4 += num)
		{
			double GtkZQxs403d = ((!bool_28) ? double_14 : num4);
			double ywKZQmJeDwi = ((!bool_28) ? num4 : double_14);
			double num5 = slabDetailingSlab_3.Panels.FirstOrDefault((SlabPanel p) =>
			{
				if (!qrsHqTTCkbQ(GtkZQxs403d, ywKZQmJeDwi, p.BoundaryVertices))
				{
					return false;
				}
				return p.HoleVertices == null || !p.HoleVertices.Any((List<(double X, double Y)> h) => (!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(h, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(GtkZQxs403d, ywKZQmJeDwi, h));
			})?.ElevationTop ?? referenceElevationTop;
			if (!double.IsNaN(num3))
			{
				if (!(Math.Abs(num5 - num3) <= 1.0))
				{
					double num6 = num4 - num / 2.0;
					if (!(num6 <= num2 + 50.0))
					{
						list.Add((num2, num6, num3));
						LogHelper.Log($"  -> Split at {num6:F0}: Elev {num3:F0} -> {num5:F0}");
					}
					num2 = num6;
					num3 = num5;
				}
			}
			else
			{
				num3 = num5;
			}
			if (!(num4 < valueTuple_0.Item2))
			{
				break;
			}
		}
		if (valueTuple_0.Item2 > num2 + 10.0)
		{
			list.Add((num2, valueTuple_0.Item2, num3));
		}
		return list;
	}

	private List<double> uGUHqWvXcLx(double double_14, double double_15, double double_16, double double_17 = 20.0)
	{
		List<double> list = new List<double>();
		double num = double_15 - double_14;
		double num2 = num - 2.0 * double_17;
		if (num2 > 0.0)
		{
			int num3 = (int)Math.Floor(num2 / double_16);
			if (num3 != 0)
			{
				double num4 = (num - (double)num3 * double_16) / 2.0;
				for (int i = 0; i <= num3; i++)
				{
					list.Add(double_14 + num4 + (double)i * double_16);
				}
			}
			else
			{
				list.Add((double_14 + double_15) / 2.0);
			}
		}
		else
		{
			list.Add((double_14 + double_15) / 2.0);
		}
		return list;
	}

	private bool wi4Hq8PY6sB(double double_14, double double_15, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3.BeamGeometries != null && HakHEA8ppeC != null)
		{
			for (int i = 0; i < slabDetailingSlab_3.BeamGeometries.Count && i < HakHEA8ppeC.Length; i++)
			{
				ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = HakHEA8ppeC[i];
				double num = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
				double num2 = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
				if (num >= num2 && double_14 >= ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5 - 100.0 && !(double_14 > ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc + 100.0) && double_15 >= ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy - 10.0 && double_15 <= ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF + 10.0)
				{
					return true;
				}
			}
		}
		if (slabDetailingSlab_3.WallGeometries != null && wxXHEYZM5Yo != null)
		{
			for (int j = 0; j < slabDetailingSlab_3.WallGeometries.Count && j < wxXHEYZM5Yo.Length; j++)
			{
				ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ2 = wxXHEYZM5Yo[j];
				double num3 = ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy;
				double num4 = ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5;
				if (num3 >= num4 && double_14 >= ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5 - 100.0 && double_14 <= ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc + 100.0 && double_15 >= ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy - 10.0 && double_15 <= ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF + 10.0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool wFZHq5Bot8V(double double_14, double double_15, SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3.BeamGeometries != null && HakHEA8ppeC != null)
		{
			for (int i = 0; i < slabDetailingSlab_3.BeamGeometries.Count && i < HakHEA8ppeC.Length; i++)
			{
				ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = HakHEA8ppeC[i];
				double num = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
				double num2 = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
				if (!(num < num2) && double_15 >= ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy - 100.0 && double_15 <= ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF + 100.0 && double_14 >= ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5 - 10.0 && double_14 <= ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc + 10.0)
				{
					return true;
				}
			}
		}
		if (slabDetailingSlab_3.WallGeometries != null && wxXHEYZM5Yo != null)
		{
			for (int j = 0; j < slabDetailingSlab_3.WallGeometries.Count && j < wxXHEYZM5Yo.Length; j++)
			{
				ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ2 = wxXHEYZM5Yo[j];
				double num3 = ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5;
				double num4 = ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy;
				if (num3 >= num4 && double_15 >= ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy - 100.0 && !(double_15 > ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF + 100.0) && double_14 >= ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5 - 10.0 && double_14 <= ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc + 10.0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool yonHqucexXd(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3)
	{
		double val = Math.Min(double_15, double_16);
		double val2 = Math.Max(double_15, double_16);
		if (!bool_28)
		{
			if (!wFZHq5Bot8V(double_14, double_15, slabDetailingSlab_3) || !wFZHq5Bot8V(double_14, double_16, slabDetailingSlab_3))
			{
				return false;
			}
		}
		else if (!wi4Hq8PY6sB(double_15, double_14, slabDetailingSlab_3) || !wi4Hq8PY6sB(double_16, double_14, slabDetailingSlab_3))
		{
			return false;
		}
		if (slabDetailingSlab_3.BeamGeometries != null && HakHEA8ppeC != null)
		{
			for (int i = 0; i < slabDetailingSlab_3.BeamGeometries.Count && i < HakHEA8ppeC.Length; i++)
			{
				ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = HakHEA8ppeC[i];
				if (!bool_28)
				{
					double num = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
					double num2 = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
					if (num >= num2 && double_14 >= ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5 - 80.0 && double_14 <= ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc + 80.0)
					{
						double num3 = Math.Max(val, ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy);
						if (!(Math.Min(val2, ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF) - num3 <= 100.0))
						{
							return true;
						}
					}
					continue;
				}
				double num4 = ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5;
				double num5 = ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy;
				if (num4 >= num5 && double_14 >= ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy - 80.0 && double_14 <= ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF + 80.0)
				{
					double num6 = Math.Max(val, ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5);
					if (Math.Min(val2, ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc) - num6 > 100.0)
					{
						return true;
					}
				}
			}
		}
		if (slabDetailingSlab_3.WallGeometries != null && wxXHEYZM5Yo != null)
		{
			for (int j = 0; j < slabDetailingSlab_3.WallGeometries.Count && j < wxXHEYZM5Yo.Length; j++)
			{
				ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ2 = wxXHEYZM5Yo[j];
				if (!bool_28)
				{
					double num7 = ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy;
					double num8 = ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5;
					if (num7 >= num8 && double_14 >= ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5 - 80.0 && double_14 <= ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc + 80.0)
					{
						double num9 = Math.Max(val, ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy);
						if (!(Math.Min(val2, ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF) - num9 <= 100.0))
						{
							return true;
						}
					}
					continue;
				}
				double num10 = ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc - ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5;
				double num11 = ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF - ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy;
				if (num10 >= num11 && double_14 >= ooASM5Zh91VkD0DYVSZ2.uGqZhmxPngy - 80.0 && double_14 <= ooASM5Zh91VkD0DYVSZ2.rK3ZhN6SNmF + 80.0)
				{
					double num12 = Math.Max(val, ooASM5Zh91VkD0DYVSZ2.F85ZhxbOhI5);
					if (Math.Min(val2, ooASM5Zh91VkD0DYVSZ2.swsZhjBUoBc) - num12 > 100.0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void XfKHq1F18ud()
	{
		if (PendingFullSpanSource != null)
		{
			PendingFullSpanSource = null;
			UpdateCanvas();
		}
	}

	public void ENtHq7vQxpA()
	{
		if (EvGH4sHlhjr.Count == 0)
		{
			return;
		}
		if (EvGH4sHlhjr.Pop() != SlabEditUndoKind.RebarDelete)
		{
			if (U3lH4VnWsFb.Count != 0)
			{
				hf5qYUZhfV28RHpKXjjp VfSZQTki3rw = U3lH4VnWsFb.Pop();
				List<SlabEdgeLink> list = VfSZQTki3rw.Panel.FullSpanTargets ?? (VfSZQTki3rw.Panel.FullSpanTargets = new List<SlabEdgeLink>());
				list.RemoveAll((SlabEdgeLink item) => qKoHqF92pFl(item, VfSZQTki3rw.SourceZoneKey, VfSZQTki3rw.SourceSide, VfSZQTki3rw.SourceAtStart));
				if (VfSZQTki3rw.Previous != null)
				{
					list.Add(vw7HqAGiVfb(VfSZQTki3rw.Previous));
				}
				ScaHgkht4aX(VfSZQTki3rw.Slab);
				if (VfSZQTki3rw.Slab == ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab)
				{
					UpdateCanvas();
				}
				OnPropertyChanged("CanUndoFullSpan");
			}
		}
		else
		{
			YgmHgnuLVcU();
			OnPropertyChanged("CanUndoFullSpan");
		}
	}

	public void jOmHqOxv4fK()
	{
		if (PendingJoinSource != null)
		{
			PendingJoinSource = null;
			UpdateCanvas();
		}
	}

	public void mV8HqqT73tr()
	{
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (selectedSlab != null)
		{
			PendingJoinSource = null;
			if (selectedSlab.ZoneJoins == null || selectedSlab.ZoneJoins.Count == 0)
			{
				MessageBox.Show("Chua co lenh noi vung rai nao.", "Noi vung rai");
				return;
			}
			int count = selectedSlab.ZoneJoins.Count;
			selectedSlab.ZoneJoins.Clear();
			LogHelper.Log($"[ZONE JOIN] Da xoa {count} lenh noi vung rai.");
			PhKHgo5OMtW();
			UpdateCanvas();
		}
	}

	public void jqRHqg33qK7(double double_14, double double_15)
	{
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (selectedSlab == null || !(X7tHEMmwJpQ > 0.0))
		{
			return;
		}
		double num = (double_14 - guIHE9RdmsM) / X7tHEMmwJpQ;
		double num2 = ipqHEmyA5AE - (double_15 - z3wHExVlVNn) / X7tHEMmwJpQ + MsYHEjHRVoH;
		double num3 = Math.Max(30.0 / X7tHEMmwJpQ, 60.0);
		LogHelper.Log($"[ZONE JOIN] Click canvas=({double_14:F0},{double_15:F0}) -> model=({num:F0},{num2:F0}) scale={X7tHEMmwJpQ:F4} tol={num3:F0} dangCho={((PendingJoinSource != null) ? "DICH" : "NGUON")}");
		Cx8y4pZho8S9ttPqeDNc cx8y4pZho8S9ttPqeDNc = XWAHqa3UrCk(num, num2, num3, selectedSlab);
		if (cx8y4pZho8S9ttPqeDNc != null)
		{
			if (PendingJoinSource == null)
			{
				PendingJoinSource = cx8y4pZho8S9ttPqeDNc;
				LogHelper.Log($"[ZONE JOIN] Chon NGUON: forX={cx8y4pZho8S9ttPqeDNc.ForX}, coord={cx8y4pZho8S9ttPqeDNc.CoordMin:F0}..{cx8y4pZho8S9ttPqeDNc.CoordMax:F0}, trai={cx8y4pZho8S9ttPqeDNc.Start:F0}..{cx8y4pZho8S9ttPqeDNc.End:F0}");
				UpdateCanvas();
				return;
			}
			Cx8y4pZho8S9ttPqeDNc pendingJoinSource = PendingJoinSource;
			PendingJoinSource = null;
			if (pendingJoinSource.ForX == cx8y4pZho8S9ttPqeDNc.ForX)
			{
				if (Math.Abs(pendingJoinSource.CoordMin - cx8y4pZho8S9ttPqeDNc.CoordMin) >= 1.0 || !(Math.Abs(pendingJoinSource.CoordMax - cx8y4pZho8S9ttPqeDNc.CoordMax) < 1.0))
				{
					SlabZoneJoinRange slabZoneJoinRange = new SlabZoneJoinRange
					{
						ForX = cx8y4pZho8S9ttPqeDNc.ForX,
						TargetCoordMin = cx8y4pZho8S9ttPqeDNc.CoordMin,
						TargetCoordMax = cx8y4pZho8S9ttPqeDNc.CoordMax,
						TargetStart = cx8y4pZho8S9ttPqeDNc.Start,
						TargetEnd = cx8y4pZho8S9ttPqeDNc.End,
						SourceStart = pendingJoinSource.Start,
						SourceEnd = pendingJoinSource.End
					};
					if (selectedSlab.ZoneJoins == null)
					{
						selectedSlab.ZoneJoins = new List<SlabZoneJoinRange>();
					}
					selectedSlab.ZoneJoins.Add(slabZoneJoinRange);
					LogHelper.Log("[ZONE JOIN] Them lenh noi: " + slabZoneJoinRange.H8gn8RV1aQr());
					PhKHgo5OMtW();
					UpdateCanvas();
				}
				else
				{
					MessageBox.Show("Hai thanh thuoc cung mot vung rai, khong can noi.", "Noi vung rai");
					UpdateCanvas();
				}
			}
			else
			{
				MessageBox.Show("Hai thanh phai cung phuong (cung X hoac cung Y).", "Noi vung rai");
				UpdateCanvas();
			}
		}
		else
		{
			LogHelper.Log($"[ZONE JOIN] Pick truot tai ({num:F0},{num2:F0}), tol={num3:F0}, duoi={ShowBottomPreview} tren={ShowTopLayerPreview} mu={ShowTopPreview} dirX={IsShowDirX} dirY={IsShowDirY}");
			MessageBox.Show("Khong tim thay thanh thep nao gan diem click.\n\nChe do noi vung lam viec tren thanh thep LOP DUOI / LOP TREN.\nHay bat 'Ve' cho lop tuong ung va tich 'Hien phuong X' / 'Hien phuong Y'.", "Noi vung rai");
		}
	}

	private Cx8y4pZho8S9ttPqeDNc XWAHqa3UrCk(double double_14, double double_15, double double_16, SlabDetailingSlab slabDetailingSlab_3)
	{
		List<(double, double)> list = slabDetailingSlab_3.BoundaryLoops.SelectMany((List<(double X, double Y)> l) => l).ToList();
		list.AddRange(slabDetailingSlab_3.Panels.SelectMany((SlabPanel p) => p.BoundaryVertices));
		if (list.Count == 0)
		{
			return null;
		}
		double num = list.Min(((double X, double Y) v) => v.X);
		double num2 = list.Max(((double X, double Y) v) => v.X);
		double num3 = list.Min(((double X, double Y) v) => v.Y);
		double num4 = list.Max(((double X, double Y) v) => v.Y);
		SlabRebarLayer YVdZQ3jXAKI = (ShowTopLayerPreview ? SlabRebarLayer.Top : SlabRebarLayer.Bottom);
		Cx8y4pZho8S9ttPqeDNc result = null;
		double num5 = double.MaxValue;
		bool[] array = new bool[2] { true, false };
		foreach (bool CC9ZQRAGA9m in array)
		{
			if ((CC9ZQRAGA9m && !IsShowDirX) || (!CC9ZQRAGA9m && !IsShowDirY))
			{
				continue;
			}
			SlabRebarSetItem slabRebarSetItem = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == YVdZQ3jXAKI && s.Direction == (CC9ZQRAGA9m ? "X" : "Y")) ?? slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Direction == ((!CC9ZQRAGA9m) ? "Y" : "X"));
			if (slabRebarSetItem == null)
			{
				continue;
			}
			double double_17 = ((slabRebarSetItem.Spacing <= 1.0) ? 200.0 : slabRebarSetItem.Spacing);
			List<double> list2 = (CC9ZQRAGA9m ? uGUHqWvXcLx(num3, num4, double_17) : uGUHqWvXcLx(num, num2, double_17));
			List<(double, double, double, double)> list3 = ((!CC9ZQRAGA9m) ? pKrHOknrm1x(list2, num3, num4, slabDetailingSlab_3) : auYHOo6mOH4(list2, num, num2, slabDetailingSlab_3));
			double EqWZQbtW4Ls = ((!CC9ZQRAGA9m) ? double_14 : double_15);
			double q0dZQvZfHep = (CC9ZQRAGA9m ? double_14 : double_15);
			if (LogHelper.IsEnabled)
			{
				LogHelper.Log($"[ZONE JOIN]   quet forX={CC9ZQRAGA9m}: {list3.Count} vung, {list2.Count} thanh, clickAlong={q0dZQvZfHep:F0} clickCoord={EqWZQbtW4Ls:F0}");
				foreach (var item in list3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 4);
					defaultInterpolatedStringHandler.AppendLiteral("[ZONE JOIN]     vung along=[");
					double value;
					if (CC9ZQRAGA9m)
					{
						(value, _, _, _) = item;
					}
					else
					{
						value = item.Item3;
					}
					defaultInterpolatedStringHandler.AppendFormatted(value, "F0");
					defaultInterpolatedStringHandler.AppendLiteral(",");
					defaultInterpolatedStringHandler.AppendFormatted((!CC9ZQRAGA9m) ? item.Item4 : item.Item2, "F0");
					defaultInterpolatedStringHandler.AppendLiteral("] ");
					defaultInterpolatedStringHandler.AppendLiteral("coord=[");
					double value2;
					if (!CC9ZQRAGA9m)
					{
						(value2, _, _, _) = item;
					}
					else
					{
						value2 = item.Item3;
					}
					defaultInterpolatedStringHandler.AppendFormatted(value2, "F0");
					defaultInterpolatedStringHandler.AppendLiteral(",");
					defaultInterpolatedStringHandler.AppendFormatted((!CC9ZQRAGA9m) ? item.Item2 : item.Item4, "F0");
					defaultInterpolatedStringHandler.AppendLiteral("]");
					LogHelper.Log(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			foreach (var item2 in list3)
			{
				double num7;
				if (!CC9ZQRAGA9m)
				{
					(num7, _, _, _) = item2;
				}
				else
				{
					num7 = item2.Item3;
				}
				double PN9ZQwpbJVs = num7;
				double S5XZQQpvt7B = ((!CC9ZQRAGA9m) ? item2.Item2 : item2.Item4);
				double num8;
				if (CC9ZQRAGA9m)
				{
					(num8, _, _, _) = item2;
				}
				else
				{
					num8 = item2.Item3;
				}
				double num9 = num8;
				double num10 = (CC9ZQRAGA9m ? item2.Item2 : item2.Item4);
				if (q0dZQvZfHep < num9 - double_16 || q0dZQvZfHep > num10 + double_16 || EqWZQbtW4Ls < PN9ZQwpbJVs - double_16 || EqWZQbtW4Ls > S5XZQQpvt7B + double_16)
				{
					continue;
				}
				double num11 = (PN9ZQwpbJVs + S5XZQQpvt7B) / 2.0;
				double num12 = Math.Abs(EqWZQbtW4Ls - num11);
				if (num12 >= num5)
				{
					continue;
				}
				List<double> list4 = (from c in list2
					where !(c < PN9ZQwpbJVs - 1.0) && c <= S5XZQQpvt7B + 1.0
					orderby Math.Abs(c - EqWZQbtW4Ls)
					select c).ToList();
				if (list4.Count != 0)
				{
					double num13 = list4[0];
					List<(double, double)> list5 = (CC9ZQRAGA9m ? S2fHqBs80YE(num13, num, num2, bool_28: true, slabDetailingSlab_3, bool_29: true) : S2fHqBs80YE(num13, num3, num4, bool_28: false, slabDetailingSlab_3, bool_29: true));
					double swGZQ6paasE = Math.Max(double_16, 400.0);
					(double, double) tuple5 = list5.FirstOrDefault(((double Start, double End) s) => !(q0dZQvZfHep < s.Start - swGZQ6paasE) && q0dZQvZfHep <= s.End + swGZQ6paasE);
					if (tuple5.Item2 - tuple5.Item1 > 0.0)
					{
						result = new Cx8y4pZho8S9ttPqeDNc
						{
							ForX = CC9ZQRAGA9m,
							CoordMin = PN9ZQwpbJVs,
							CoordMax = S5XZQQpvt7B,
							Start = tuple5.Item1,
							End = tuple5.Item2,
							DrawStart = num9,
							DrawEnd = num10,
							DrawCoord = num11
						};
						num5 = num12;
					}
					else if (LogHelper.IsEnabled)
					{
						LogHelper.Log($"[ZONE JOIN]     -> vung khop bang nhung khong co doan tho nao chua clickAlong={q0dZQvZfHep:F0} (thanh moc y/x={num13:F0}, {list5.Count} doan tho)");
					}
				}
			}
		}
		return result;
	}

	public void gqSHqK4oZT0(double double_14, double double_15)
	{
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (selectedSlab == null || X7tHEMmwJpQ <= 0.0)
		{
			return;
		}
		double double_16 = (double_14 - guIHE9RdmsM) / X7tHEMmwJpQ;
		double double_17 = ipqHEmyA5AE - (double_15 - z3wHExVlVNn) / X7tHEMmwJpQ + MsYHEjHRVoH;
		double num = 60.0 / X7tHEMmwJpQ;
		double num2 = double.MaxValue;
		(double, double) tuple = (0.0, 0.0);
		(double, double) tuple2 = (0.0, 0.0);
		bool flag = false;
		List<List<(double, double)>> list = new List<List<(double, double)>>();
		if (selectedSlab.BoundaryVertices != null && selectedSlab.BoundaryVertices.Count > 1)
		{
			list.Add(selectedSlab.BoundaryVertices);
		}
		foreach (SlabPanel panel in selectedSlab.Panels)
		{
			if (panel.BoundaryVertices != null && panel.BoundaryVertices.Count > 1)
			{
				list.Add(panel.BoundaryVertices);
			}
		}
		foreach (List<(double, double)> item in list)
		{
			for (int i = 0; i < item.Count; i++)
			{
				(double, double) tuple3 = item[i];
				(double, double) tuple4 = item[(i + 1) % item.Count];
				if (Math.Sqrt((tuple4.Item1 - tuple3.Item1) * (tuple4.Item1 - tuple3.Item1) + (tuple4.Item2 - tuple3.Item2) * (tuple4.Item2 - tuple3.Item2)) >= 50.0)
				{
					double num3 = OWJHqceoqIm(double_16, double_17, tuple3.Item1, tuple3.Item2, tuple4.Item1, tuple4.Item2);
					if (num3 < num && num3 < num2)
					{
						num2 = num3;
						tuple = tuple3;
						tuple2 = tuple4;
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			double num4 = Math.Atan2(tuple2.Item2 - tuple.Item2, tuple2.Item1 - tuple.Item1);
			double num5 = Math.PI / 2.0;
			while (num4 > Math.PI / 4.0)
			{
				num4 -= num5;
			}
			for (; num4 <= -Math.PI / 4.0; num4 += num5)
			{
			}
			double num6 = selectedSlab.AxisAngle + num4;
			if (Math.Abs(num6) < 1E-06)
			{
				num6 = 0.0;
			}
			LogHelper.Log($"[TRUC-PX] Canh ({tuple.Item1:F0},{tuple.Item2:F0})->({tuple2.Item1:F0},{tuple2.Item2:F0}): goc he cu={num4 * 180.0 / Math.PI:F2} do, truc PX moi={num6 * 180.0 / Math.PI:F2} do.");
			selectedSlab.Wlsn8Wl6STY(num6);
			IsPickingAxisEdge = false;
			IjMHOWBbfDQ();
			ScaHgkht4aX(selectedSlab);
			UpdateCanvas();
			OnPropertyChanged("Model");
		}
		else
		{
			LogHelper.Log("[TRUC-PX] Khong tim thay canh nao gan diem click.");
		}
	}

	public void FVeHqEK6RyX(double double_14, double double_15, List<SlabPanel> list_9 = null)
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null || !(X7tHEMmwJpQ > 0.0))
		{
			return;
		}
		double double_16 = (double_14 - guIHE9RdmsM) / X7tHEMmwJpQ;
		double double_17 = ipqHEmyA5AE - (double_15 - z3wHExVlVNn) / X7tHEMmwJpQ + MsYHEjHRVoH;
		double num = 60.0 / X7tHEMmwJpQ;
		SlabPanel M7WZQ0hrgNV = null;
		int num2 = -1;
		double num3 = double.MaxValue;
		foreach (SlabPanel item in (list_9 != null && list_9.Count > 0) ? list_9 : ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab.Panels.ToList())
		{
			List<(double, double)> boundaryVertices = item.BoundaryVertices;
			for (int i = 0; i < boundaryVertices.Count; i++)
			{
				(double, double) tuple = boundaryVertices[i];
				(double, double) tuple2 = boundaryVertices[(i + 1) % boundaryVertices.Count];
				double num4 = OWJHqceoqIm(double_16, double_17, tuple.Item1, tuple.Item2, tuple2.Item1, tuple2.Item2);
				if (!(num4 >= num) && num4 < num3)
				{
					num3 = num4;
					M7WZQ0hrgNV = item;
					num2 = i;
				}
			}
		}
		if (M7WZQ0hrgNV == null || num2 < 0)
		{
			MessageBox.Show(Strings.Common_Msg_NoEdgeNearClickFull, "Pick Edge");
			return;
		}
		bool ojiZQ2chUj5 = M7WZQ0hrgNV.AlignedEdges.Contains(num2);
		Action<int> action = (int idx) =>
		{
			if (ojiZQ2chUj5)
			{
				if (M7WZQ0hrgNV.AlignedEdges.Contains(idx))
				{
					M7WZQ0hrgNV.AlignedEdges.Remove(idx);
				}
			}
			else if (!M7WZQ0hrgNV.AlignedEdges.Contains(idx))
			{
				M7WZQ0hrgNV.AlignedEdges.Add(idx);
			}
		};
		action(num2);
		ijvHg9n49gG(M7WZQ0hrgNV, num2, action);
		UpdateCanvas();
	}

	public void pkRHq40gESy(double double_14, double double_15, List<SlabPanel> list_9 = null)
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null || !(X7tHEMmwJpQ > 0.0))
		{
			return;
		}
		double double_16 = (double_14 - guIHE9RdmsM) / X7tHEMmwJpQ;
		double double_17 = ipqHEmyA5AE - (double_15 - z3wHExVlVNn) / X7tHEMmwJpQ + MsYHEjHRVoH;
		if (PendingFullSpanSource != null)
		{
			double double_18 = 60.0 / X7tHEMmwJpQ;
			I3w8NUZhw0Uu8mt4kXMr i3w8NUZhw0Uu8mt4kXMr = B6OHqoLJfav(double_16, double_17, double_18, bool_28: true);
			if (i3w8NUZhw0Uu8mt4kXMr == null)
			{
				MessageBox.Show("Không tìm thấy cạnh panel hoặc cạnh dầm gần điểm click.", "Neo tới cạnh");
				return;
			}
			nPEdr7ZhccSndCuXHW7F pendingFullSpanSource = PendingFullSpanSource;
			PendingFullSpanSource = null;
			YudHqklfHqG(pendingFullSpanSource, i3w8NUZhw0Uu8mt4kXMr, "Neo tới cạnh");
			return;
		}
		nPEdr7ZhccSndCuXHW7F nPEdr7ZhccSndCuXHW7F2 = yOAHqY9ABFR(double_16, double_17, Math.Max(14.0 / X7tHEMmwJpQ, 35.0));
		if (nPEdr7ZhccSndCuXHW7F2 != null)
		{
			PendingFullSpanSource = nPEdr7ZhccSndCuXHW7F2;
			LogHelper.Log($"[FULL SPAN] Chon dau nguon {nPEdr7ZhccSndCuXHW7F2.Panel.Mark}:{nPEdr7ZhccSndCuXHW7F2.SourceSide} {((!nPEdr7ZhccSndCuXHW7F2.SourceAtStart) ? "End" : "Start")}={nPEdr7ZhccSndCuXHW7F2.SourceCoordinate:F0}.");
			UpdateCanvas();
		}
		else
		{
			MessageBox.Show("Không tìm thấy đầu thanh thép mũ đại diện gần điểm click.\n\nHãy click sát một trong hai đầu thanh đang hiển thị.", "Neo Suốt Nhịp");
		}
	}

	private I3w8NUZhw0Uu8mt4kXMr B6OHqoLJfav(double double_14, double double_15, double double_16, bool bool_28)
	{
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		I3w8NUZhw0Uu8mt4kXMr io0ZQ89EENR = null;
		double FkbZQWByGYU = double.MaxValue;
		if (bool_28 && ShowBeams && selectedSlab.BeamGeometries != null)
		{
			for (int i = 0; i < selectedSlab.BeamGeometries.Count; i++)
			{
				UR7HaDefDT8(selectedSlab.BeamGeometries[i], "Beam", i, null);
			}
		}
		for (int j = 0; j < selectedSlab.Panels.Count; j++)
		{
			UR7HaDefDT8(selectedSlab.Panels[j].BoundaryVertices, "Panel", j, selectedSlab.Panels[j]);
		}
		return io0ZQ89EENR;
		void UR7HaDefDT8(List<(double, double)> list_9, string string_2, int int_7, SlabPanel slabPanel_0)
		{
			if (list_9 != null && list_9.Count >= 2)
			{
				for (int k = 0; k < list_9.Count; k++)
				{
					(double, double) start = list_9[k];
					(double, double) end = list_9[(k + 1) % list_9.Count];
					double num = OWJHqceoqIm(double_14, double_15, start.Item1, start.Item2, end.Item1, end.Item2);
					if (num < double_16 && !(num >= FkbZQWByGYU - 0.1))
					{
						FkbZQWByGYU = num;
						io0ZQ89EENR = new I3w8NUZhw0Uu8mt4kXMr
						{
							Kind = string_2,
							GeometryIndex = int_7,
							Panel = slabPanel_0,
							EdgeIndex = k,
							Start = start,
							End = end
						};
					}
				}
			}
		}
	}

	private void YudHqklfHqG(nPEdr7ZhccSndCuXHW7F nPEdr7ZhccSndCuXHW7F_1, I3w8NUZhw0Uu8mt4kXMr i3w8NUZhw0Uu8mt4kXMr_0, string string_2)
	{
		double num = i3w8NUZhw0Uu8mt4kXMr_0.End.X - i3w8NUZhw0Uu8mt4kXMr_0.Start.X;
		double num2 = i3w8NUZhw0Uu8mt4kXMr_0.End.Y - i3w8NUZhw0Uu8mt4kXMr_0.Start.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		double num6;
		SlabEdgeLink slabEdgeLink;
		SlabEdgeLink slabEdgeLink2;
		object obj;
		if (((num3 <= 1.0) ? 1.0 : ((nPEdr7ZhccSndCuXHW7F_1.ForX ? Math.Abs(num) : Math.Abs(num2)) / num3)) <= 0.15)
		{
			double num4 = (nPEdr7ZhccSndCuXHW7F_1.ForX ? ((i3w8NUZhw0Uu8mt4kXMr_0.Start.X + i3w8NUZhw0Uu8mt4kXMr_0.End.X) / 2.0) : ((i3w8NUZhw0Uu8mt4kXMr_0.Start.Y + i3w8NUZhw0Uu8mt4kXMr_0.End.Y) / 2.0));
			double num5 = Math.Sign(nPEdr7ZhccSndCuXHW7F_1.SourceCoordinate - num4);
			num6 = num4 + num5 * ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab.EffectiveCoverAnchor;
			bool flag = (nPEdr7ZhccSndCuXHW7F_1.SourceAtStart ? (num6 >= nPEdr7ZhccSndCuXHW7F_1.OtherCoordinate - 50.0) : (num6 <= nPEdr7ZhccSndCuXHW7F_1.OtherCoordinate + 50.0));
			if ((num5 == 0.0) | flag)
			{
				MessageBox.Show("Cạnh đích không hợp lệ vì làm đầu được chọn vượt qua đầu còn lại của thanh.", string_2);
				UpdateCanvas();
				return;
			}
			List<SlabEdgeLink> list = nPEdr7ZhccSndCuXHW7F_1.Panel.FullSpanTargets ?? (nPEdr7ZhccSndCuXHW7F_1.Panel.FullSpanTargets = new List<SlabEdgeLink>());
			slabEdgeLink = list.FirstOrDefault((SlabEdgeLink item) => qKoHqF92pFl(item, nPEdr7ZhccSndCuXHW7F_1.SourceZoneKey, nPEdr7ZhccSndCuXHW7F_1.SourceSide, nPEdr7ZhccSndCuXHW7F_1.SourceAtStart));
			bool num7 = slabEdgeLink != null && string.Equals(slabEdgeLink.TargetKind ?? "Panel", i3w8NUZhw0Uu8mt4kXMr_0.Kind, StringComparison.OrdinalIgnoreCase) && slabEdgeLink.TargetGeometryIndex == i3w8NUZhw0Uu8mt4kXMr_0.GeometryIndex && slabEdgeLink.TargetEdgeIndex == i3w8NUZhw0Uu8mt4kXMr_0.EdgeIndex;
			U3lH4VnWsFb.Push(new hf5qYUZhfV28RHpKXjjp
			{
				Slab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab,
				Panel = nPEdr7ZhccSndCuXHW7F_1.Panel,
				SourceSide = nPEdr7ZhccSndCuXHW7F_1.SourceSide,
				SourceZoneKey = nPEdr7ZhccSndCuXHW7F_1.SourceZoneKey,
				SourceAtStart = nPEdr7ZhccSndCuXHW7F_1.SourceAtStart,
				Previous = ((slabEdgeLink != null) ? vw7HqAGiVfb(slabEdgeLink) : null)
			});
			EvGH4sHlhjr.Push(SlabEditUndoKind.FullSpan);
			OnPropertyChanged("CanUndoFullSpan");
			if (num7)
			{
				list.Remove(slabEdgeLink);
				LogHelper.Log($"[FULL SPAN] Xoa {nPEdr7ZhccSndCuXHW7F_1.Panel.Mark}:{nPEdr7ZhccSndCuXHW7F_1.SourceSide} -> {i3w8NUZhw0Uu8mt4kXMr_0.Kind}:{i3w8NUZhw0Uu8mt4kXMr_0.GeometryIndex}:{i3w8NUZhw0Uu8mt4kXMr_0.EdgeIndex}.");
				goto IL_031d;
			}
			if (slabEdgeLink == null)
			{
				slabEdgeLink = new SlabEdgeLink();
				list.Add(slabEdgeLink);
			}
			slabEdgeLink.SourceSide = nPEdr7ZhccSndCuXHW7F_1.SourceSide;
			slabEdgeLink.SourceZoneKey = nPEdr7ZhccSndCuXHW7F_1.SourceZoneKey;
			slabEdgeLink.SourceEdgeIndex = kY1Hqd4VeTu(nPEdr7ZhccSndCuXHW7F_1.Panel, nPEdr7ZhccSndCuXHW7F_1.SourceSide);
			slabEdgeLink.SourceAtStart = nPEdr7ZhccSndCuXHW7F_1.SourceAtStart;
			slabEdgeLink.SourceCoordinate = nPEdr7ZhccSndCuXHW7F_1.SourceCoordinate;
			slabEdgeLink.SourceSegmentStart = nPEdr7ZhccSndCuXHW7F_1.SegmentStart;
			slabEdgeLink.SourceSegmentEnd = nPEdr7ZhccSndCuXHW7F_1.SegmentEnd;
			slabEdgeLink.SourceFixedCoordinate = nPEdr7ZhccSndCuXHW7F_1.DrawCoord;
			slabEdgeLink.TargetKind = i3w8NUZhw0Uu8mt4kXMr_0.Kind;
			slabEdgeLink.TargetGeometryIndex = i3w8NUZhw0Uu8mt4kXMr_0.GeometryIndex;
			slabEdgeLink2 = slabEdgeLink;
			SlabPanel panel = i3w8NUZhw0Uu8mt4kXMr_0.Panel;
			if (panel == null)
			{
				obj = null;
			}
			else
			{
				obj = panel.Mark;
				if (obj != null)
				{
					goto IL_0218;
				}
			}
			obj = "";
			goto IL_0218;
		}
		MessageBox.Show("Cạnh đích phải vuông góc với phương thanh thép đã chọn.", string_2);
		UpdateCanvas();
		return;
		IL_031d:
		PhKHgo5OMtW();
		UpdateCanvas();
		return;
		IL_0218:
		slabEdgeLink2.TargetPanelMark = (string)obj;
		slabEdgeLink.TargetEdgeIndex = i3w8NUZhw0Uu8mt4kXMr_0.EdgeIndex;
		nPEdr7ZhccSndCuXHW7F_1.Panel.FullSpanEdges?.Remove(slabEdgeLink.SourceEdgeIndex);
		LogHelper.Log($"[FULL SPAN] Gan {nPEdr7ZhccSndCuXHW7F_1.Panel.Mark}:{nPEdr7ZhccSndCuXHW7F_1.SourceSide} -> {i3w8NUZhw0Uu8mt4kXMr_0.Kind}:{i3w8NUZhw0Uu8mt4kXMr_0.GeometryIndex}:{i3w8NUZhw0Uu8mt4kXMr_0.EdgeIndex}, dich cover={num6:F0}.");
		goto IL_031d;
	}

	private static SlabEdgeLink vw7HqAGiVfb(SlabEdgeLink slabEdgeLink_0)
	{
		if (slabEdgeLink_0 == null)
		{
			return null;
		}
		return new SlabEdgeLink
		{
			SourceEdgeIndex = slabEdgeLink_0.SourceEdgeIndex,
			SourceSide = slabEdgeLink_0.SourceSide,
			SourceZoneKey = slabEdgeLink_0.SourceZoneKey,
			SourceAtStart = slabEdgeLink_0.SourceAtStart,
			SourceCoordinate = slabEdgeLink_0.SourceCoordinate,
			SourceSegmentStart = slabEdgeLink_0.SourceSegmentStart,
			SourceSegmentEnd = slabEdgeLink_0.SourceSegmentEnd,
			SourceFixedCoordinate = slabEdgeLink_0.SourceFixedCoordinate,
			TargetKind = slabEdgeLink_0.TargetKind,
			TargetGeometryIndex = slabEdgeLink_0.TargetGeometryIndex,
			TargetPanelMark = slabEdgeLink_0.TargetPanelMark,
			TargetEdgeIndex = slabEdgeLink_0.TargetEdgeIndex
		};
	}

	private static bool qKoHqF92pFl(SlabEdgeLink slabEdgeLink_0, string string_2, string string_3, bool bool_28)
	{
		if (slabEdgeLink_0 == null || slabEdgeLink_0.SourceAtStart != bool_28)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(string_2) || !string.IsNullOrEmpty(slabEdgeLink_0.SourceZoneKey))
		{
			return string.Equals(slabEdgeLink_0.SourceZoneKey, string_2, StringComparison.Ordinal);
		}
		return slabEdgeLink_0.SourceSide == string_3;
	}

	private nPEdr7ZhccSndCuXHW7F yOAHqY9ABFR(double double_14, double double_15, double double_16)
	{
		SlabDetailingSlab slab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (slab?.TopRebarZones == null || slab.TopRebarZones.Count == 0)
		{
			return null;
		}
		double num = slab.BoundaryVertices.Min(((double X, double Y) point) => point.X);
		double num2 = slab.BoundaryVertices.Max(((double X, double Y) point) => point.X);
		double num3 = slab.BoundaryVertices.Min(((double X, double Y) point) => point.Y);
		double num4 = slab.BoundaryVertices.Max(((double X, double Y) point) => point.Y);
		nPEdr7ZhccSndCuXHW7F pw9ZQgJho9x = null;
		double CmsZQq0wKhR = double.MaxValue;
		foreach (SlabTopRebarZone topRebarZone in slab.TopRebarZones)
		{
			bool flag;
			if (topRebarZone.IsBridgedSkip || (topRebarZone.Direction != "X" && topRebarZone.Direction != "Y") || ((flag = topRebarZone.Direction == "X") && !IsShowDirX) || (!flag && !IsShowDirY))
			{
				continue;
			}
			double num5 = topRebarZone.BridgedStartCoord ?? topRebarZone.StartCoord;
			double num6 = topRebarZone.BridgedEndCoord ?? topRebarZone.EndCoord;
			double num7 = (topRebarZone.MinAlongRebar + topRebarZone.MaxAlongRebar) / 2.0;
			foreach (var item in S2fHqBs80YE(num7, num5, num6, flag, slab, topRebarZone.IsBridging))
			{
				double num8 = Math.Max(item.Item1, num5);
				double num9 = Math.Min(item.Item2, num6);
				if (num9 - num8 < 50.0)
				{
					continue;
				}
				double double_17 = num8;
				double double_18 = num9;
				double num10 = JTSHqZXPbQW(slab, num8, flag, num7, num7, bool_29: true);
				double num11 = JTSHqZXPbQW(slab, num9, flag, num7, num7, bool_29: false);
				if (num10 <= 0.0)
				{
					if (Math.Abs(num8 - ((!flag) ? num3 : num)) < 300.0)
					{
						num8 = (flag ? num : num3) + slab.EffectiveCoverAnchor;
					}
				}
				else
				{
					num8 = AmKHqRRNsg1(slab, num8, flag, num7, bool_29: true) + slab.EffectiveCoverAnchor;
				}
				if (!(num11 > 0.0))
				{
					if (!(Math.Abs(num9 - (flag ? num2 : num4)) >= 300.0))
					{
						num9 = (flag ? num2 : num4) - slab.EffectiveCoverAnchor;
					}
				}
				else
				{
					num9 = AmKHqRRNsg1(slab, num9, flag, num7, bool_29: false) - slab.EffectiveCoverAnchor;
				}
				GiGHabr7qRg(num8, bool_28: true, num9, double_17, double_18, num8, num9, num7, topRebarZone, flag);
				GiGHabr7qRg(num9, bool_28: false, num8, double_17, double_18, num8, num9, num7, topRebarZone, flag);
			}
		}
		return pw9ZQgJho9x;
		void GiGHabr7qRg(double num14, bool bool_28, double otherCoordinate, double segmentStart, double segmentEnd, double drawStart, double drawEnd, double num13, SlabTopRebarZone slabTopRebarZone_0, bool bool_29)
		{
			double num12 = ((!bool_29) ? num13 : num14);
			double num15 = ((!bool_29) ? num14 : num13);
			double num16 = Math.Sqrt(Math.Pow(double_14 - num12, 2.0) + Math.Pow(double_15 - num15, 2.0));
			if (num16 <= double_16 && num16 < CmsZQq0wKhR)
			{
				string S6dZQKp6FkK = (bool_28 ? slabTopRebarZone_0.SourceStartPanelMark : slabTopRebarZone_0.SourceEndPanelMark);
				string text = ((!bool_28) ? slabTopRebarZone_0.SourceEndSide : slabTopRebarZone_0.SourceStartSide);
				SlabPanel slabPanel2 = slab.Panels.FirstOrDefault((SlabPanel item) => item.Mark == S6dZQKp6FkK);
				if (slabPanel2 != null && !string.IsNullOrEmpty(text))
				{
					CmsZQq0wKhR = num16;
					pw9ZQgJho9x = new nPEdr7ZhccSndCuXHW7F
					{
						Panel = slabPanel2,
						SourceSide = text,
						SourceZoneKey = slabTopRebarZone_0.StableKey,
						ForX = bool_29,
						SourceAtStart = bool_28,
						SourceCoordinate = num14,
						OtherCoordinate = otherCoordinate,
						SegmentStart = segmentStart,
						SegmentEnd = segmentEnd,
						DrawStart = drawStart,
						DrawEnd = drawEnd,
						DrawCoord = num13
					};
				}
			}
		}
	}

	private int kY1Hqd4VeTu(SlabPanel slabPanel_0, string string_2)
	{
		if (slabPanel_0?.BoundaryVertices == null || slabPanel_0.BoundaryVertices.Count < 2)
		{
			return -1;
		}
		double num = slabPanel_0.BoundaryVertices.Min(((double X, double Y) point) => point.X);
		double num2 = slabPanel_0.BoundaryVertices.Max(((double X, double Y) point) => point.X);
		double num3 = slabPanel_0.BoundaryVertices.Min(((double X, double Y) point) => point.Y);
		double num4 = slabPanel_0.BoundaryVertices.Max(((double X, double Y) point) => point.Y);
		int result = -1;
		double num5 = double.MaxValue;
		for (int num6 = 0; num6 < slabPanel_0.BoundaryVertices.Count; num6++)
		{
			(double X, double Y) tuple = slabPanel_0.BoundaryVertices[num6];
			(double, double) tuple2 = slabPanel_0.BoundaryVertices[(num6 + 1) % slabPanel_0.BoundaryVertices.Count];
			double num7 = (tuple.X + tuple2.Item1) / 2.0;
			double num8 = (tuple.Y + tuple2.Item2) / 2.0;
			double num9 = string_2 switch
			{
				"Left" => Math.Abs(num7 - num), 
				"Bottom" => Math.Abs(num8 - num3), 
				"Right" => Math.Abs(num7 - num2), 
				_ => Math.Abs(num8 - num4), 
			};
			if (!(num9 >= num5))
			{
				num5 = num9;
				result = num6;
			}
		}
		return result;
	}

	public void iWtHqpgpYUZ(double double_14, double double_15)
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null || !(X7tHEMmwJpQ > 0.0))
		{
			return;
		}
		double double_16 = (double_14 - guIHE9RdmsM) / X7tHEMmwJpQ;
		double double_17 = ipqHEmyA5AE - (double_15 - z3wHExVlVNn) / X7tHEMmwJpQ + MsYHEjHRVoH;
		foreach (SlabPanel panel in ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab.Panels)
		{
			if (!panel.IsCantileverRegion && SlabGeometryHelper.mLLnF6i8R1h(double_16, double_17, panel.BoundaryVertices))
			{
				if (!SelectedPanelsForMerging.Contains(panel))
				{
					SelectedPanelsForMerging.Add(panel);
				}
				else
				{
					SelectedPanelsForMerging.Remove(panel);
				}
				UpdateCanvas();
				break;
			}
		}
	}

	public void RCaHqtdmmeQ(double double_14, double double_15)
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null || !(X7tHEMmwJpQ > 0.0))
		{
			return;
		}
		double double_16 = (double_14 - guIHE9RdmsM) / X7tHEMmwJpQ;
		double double_17 = ipqHEmyA5AE - (double_15 - z3wHExVlVNn) / X7tHEMmwJpQ + MsYHEjHRVoH;
		double num = Math.Max(14.0 / X7tHEMmwJpQ, 35.0);
		q03sfFZhuG29ZnGMyfGf ObDZQ4uqZLd = null;
		double num2 = double.MaxValue;
		foreach (q03sfFZhuG29ZnGMyfGf item in S2tHgsINNBK())
		{
			double num3 = (item.ForX ? OWJHqceoqIm(double_16, double_17, item.DrawStart, item.DrawCoord, item.DrawEnd, item.DrawCoord) : OWJHqceoqIm(double_16, double_17, item.DrawCoord, item.DrawStart, item.DrawCoord, item.DrawEnd));
			if (!(num3 > num) && !(num3 >= num2))
			{
				ObDZQ4uqZLd = item;
				num2 = num3;
			}
		}
		if (ObDZQ4uqZLd == null)
		{
			MessageBox.Show("Không tìm thấy thanh thép đại diện gần điểm click. Hãy chọn đúng chế độ xem lớp thép cần bỏ và click sát thân thanh.", "Chọn thanh bỏ", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		int num4 = rhNH4HP7cyv.FindIndex((q03sfFZhuG29ZnGMyfGf item) => item.SelectionKey == ObDZQ4uqZLd.SelectionKey);
		if (num4 < 0)
		{
			rhNH4HP7cyv.Add(ObDZQ4uqZLd);
		}
		else
		{
			rhNH4HP7cyv.RemoveAt(num4);
		}
		OnPropertyChanged("CanConfirmRebarDelete");
		OnPropertyChanged("PendingRebarDeleteCount");
		UpdateCanvas();
	}

	public void pBhHqzZ7pun()
	{
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (selectedSlab == null || rhNH4HP7cyv.Count == 0)
		{
			return;
		}
		List<SlabRebarZoneRange> list = selectedSlab.RebarZoneExclusions ?? (selectedSlab.RebarZoneExclusions = new List<SlabRebarZoneRange>());
		List<SlabRebarZoneRange> list3 = new List<SlabRebarZoneRange>();
		foreach (q03sfFZhuG29ZnGMyfGf LHNZQkSaHoh in from q03sfFZhuG29ZnGMyfGf2 in rhNH4HP7cyv
			group q03sfFZhuG29ZnGMyfGf2 by q03sfFZhuG29ZnGMyfGf2.SelectionKey into @group
			select @group.First())
		{
			if (!list.Any((SlabRebarZoneRange vgXWIonWSHara4uQtH5A_) => bwpHgeprGPw(vgXWIonWSHara4uQtH5A_, LHNZQkSaHoh.Exclusion)))
			{
				SlabRebarZoneRange item = CbvHglrXnBN(LHNZQkSaHoh.Exclusion);
				list.Add(item);
				list3.Add(item);
			}
		}
		rhNH4HP7cyv.Clear();
		if (list3.Count > 0)
		{
			emuH4ngIlBb.Push(new bgbaASZhKHkEbhGZPvwy
			{
				Slab = selectedSlab,
				AddedItems = list3.Select(CbvHglrXnBN).ToList()
			});
			EvGH4sHlhjr.Push(SlabEditUndoKind.RebarDelete);
		}
		OnPropertyChanged("CanConfirmRebarDelete");
		OnPropertyChanged("PendingRebarDeleteCount");
		OnPropertyChanged("CanUndoFullSpan");
		UpdateCanvas();
	}

	public void f5pHgVHO6f9()
	{
		if (rhNH4HP7cyv.Count != 0)
		{
			rhNH4HP7cyv.Clear();
			OnPropertyChanged("CanConfirmRebarDelete");
			OnPropertyChanged("PendingRebarDeleteCount");
			UpdateCanvas();
		}
	}

	private void YgmHgnuLVcU()
	{
		if (emuH4ngIlBb.Count == 0)
		{
			return;
		}
		bgbaASZhKHkEbhGZPvwy bgbaASZhKHkEbhGZPvwy2 = emuH4ngIlBb.Pop();
		List<SlabRebarZoneRange> rebarZoneExclusions = bgbaASZhKHkEbhGZPvwy2.Slab.RebarZoneExclusions;
		if (rebarZoneExclusions != null)
		{
			foreach (SlabRebarZoneRange kQqZQFfxxLX in bgbaASZhKHkEbhGZPvwy2.AddedItems)
			{
				rebarZoneExclusions.RemoveAll((SlabRebarZoneRange existing) => bwpHgeprGPw(existing, kQqZQFfxxLX));
			}
		}
		if (bgbaASZhKHkEbhGZPvwy2.Slab == ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab)
		{
			UpdateCanvas();
		}
	}

	private List<q03sfFZhuG29ZnGMyfGf> S2tHgsINNBK()
	{
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		List<q03sfFZhuG29ZnGMyfGf> list = new List<q03sfFZhuG29ZnGMyfGf>();
		if (selectedSlab != null)
		{
			SlabRebarLayer iuOZQpqWxNC = (ShowTopPreview ? SlabRebarLayer.TopAdd : (ShowTopLayerPreview ? SlabRebarLayer.Top : SlabRebarLayer.Bottom));
			if (iuOZQpqWxNC != SlabRebarLayer.TopAdd)
			{
				List<(double, double)> list2 = selectedSlab.BoundaryLoops.SelectMany((List<(double X, double Y)> loop) => loop).ToList();
				list2.AddRange(selectedSlab.Panels.SelectMany((SlabPanel panel) => panel.BoundaryVertices));
				if (list2.Count != 0)
				{
					double double_ = list2.Min(((double X, double Y) point) => point.X);
					double double_2 = list2.Max(((double X, double Y) point) => point.X);
					double double_3 = list2.Min(((double X, double Y) point) => point.Y);
					double double_4 = list2.Max(((double X, double Y) point) => point.Y);
					if (IsShowDirX)
					{
						SlabRebarSetItem slabRebarSetItem = selectedSlab.RebarSets.FirstOrDefault((SlabRebarSetItem item) => item.Layer == iuOZQpqWxNC && item.Direction == "X");
						if (slabRebarSetItem != null)
						{
							double double_5 = ((slabRebarSetItem.Spacing <= 1.0) ? 200.0 : slabRebarSetItem.Spacing);
							foreach (var item in auYHOo6mOH4(uGUHqWvXcLx(double_3, double_4, double_5), double_, double_2, selectedSlab))
							{
								Mm4HgH4kONN(list, selectedSlab, iuOZQpqWxNC, bool_28: true, item.Item1, item.Item2, item.Item3, item.Item4);
							}
						}
					}
					if (IsShowDirY)
					{
						SlabRebarSetItem slabRebarSetItem2 = selectedSlab.RebarSets.FirstOrDefault((SlabRebarSetItem item) => item.Layer == iuOZQpqWxNC && item.Direction == "Y");
						if (slabRebarSetItem2 != null)
						{
							double double_6 = ((slabRebarSetItem2.Spacing <= 1.0) ? 200.0 : slabRebarSetItem2.Spacing);
							foreach (var item2 in pKrHOknrm1x(uGUHqWvXcLx(double_, double_2, double_6), double_3, double_4, selectedSlab))
							{
								Mm4HgH4kONN(list, selectedSlab, iuOZQpqWxNC, bool_28: false, item2.Item3, item2.Item4, item2.Item1, item2.Item2);
							}
						}
					}
					return list;
				}
				return list;
			}
			double num = selectedSlab.BoundaryVertices.Min(((double X, double Y) point) => point.X);
			double num2 = selectedSlab.BoundaryVertices.Max(((double X, double Y) point) => point.X);
			double num3 = selectedSlab.BoundaryVertices.Min(((double X, double Y) point) => point.Y);
			double num4 = selectedSlab.BoundaryVertices.Max(((double X, double Y) point) => point.Y);
			{
				foreach (SlabTopRebarZone topRebarZone in selectedSlab.TopRebarZones)
				{
					bool flag;
					if (topRebarZone.IsBridgedSkip || (topRebarZone.Direction != "X" && topRebarZone.Direction != "Y") || KsxHgUEkLER(selectedSlab, topRebarZone) || ((flag = topRebarZone.Direction == "X") && !IsShowDirX) || (!flag && !IsShowDirY))
					{
						continue;
					}
					double num5 = topRebarZone.BridgedStartCoord ?? topRebarZone.StartCoord;
					double num6 = topRebarZone.BridgedEndCoord ?? topRebarZone.EndCoord;
					double num7 = (topRebarZone.MinAlongRebar + topRebarZone.MaxAlongRebar) / 2.0;
					foreach (var item3 in S2fHqBs80YE(num7, num5, num6, flag, selectedSlab, topRebarZone.IsBridging))
					{
						double num8 = Math.Max(item3.Item1, num5);
						double num9 = Math.Min(item3.Item2, num6);
						if (num9 - num8 < 50.0)
						{
							continue;
						}
						double num10 = JTSHqZXPbQW(selectedSlab, num8, flag, num7, num7, bool_29: true);
						double num11 = JTSHqZXPbQW(selectedSlab, num9, flag, num7, num7, bool_29: false);
						if (num10 <= 0.0)
						{
							if (Math.Abs(num8 - ((!flag) ? num3 : num)) < 300.0)
							{
								num8 = ((!flag) ? num3 : num) + selectedSlab.EffectiveCoverAnchor;
							}
						}
						else
						{
							num8 = AmKHqRRNsg1(selectedSlab, num8, flag, num7, bool_29: true) + selectedSlab.EffectiveCoverAnchor;
						}
						if (!(num11 > 0.0))
						{
							if (!(Math.Abs(num9 - ((!flag) ? num4 : num2)) >= 300.0))
							{
								num9 = ((!flag) ? num4 : num2) - selectedSlab.EffectiveCoverAnchor;
							}
						}
						else
						{
							num9 = AmKHqRRNsg1(selectedSlab, num9, flag, num7, bool_29: false) - selectedSlab.EffectiveCoverAnchor;
						}
						SlabRebarZoneRange slabRebarZoneRange2 = new SlabRebarZoneRange
						{
							Layer = iuOZQpqWxNC,
							Direction = topRebarZone.Direction,
							ZoneKey = topRebarZone.StableKey,
							StartCoord = topRebarZone.StartCoord,
							EndCoord = topRebarZone.EndCoord,
							MinAlongRebar = topRebarZone.MinAlongRebar,
							MaxAlongRebar = topRebarZone.MaxAlongRebar
						};
						list.Add(new q03sfFZhuG29ZnGMyfGf
						{
							Exclusion = slabRebarZoneRange2,
							SelectionKey = IIkHgMXDfoJ(slabRebarZoneRange2),
							ForX = flag,
							DrawStart = num8,
							DrawEnd = num9,
							DrawCoord = num7
						});
					}
				}
				return list;
			}
		}
		return list;
	}

	private static void Mm4HgH4kONN(List<q03sfFZhuG29ZnGMyfGf> list_9, SlabDetailingSlab slabDetailingSlab_3, SlabRebarLayer slabRebarLayer_0, bool bool_28, double double_14, double double_15, double double_16, double double_17)
	{
		SlabRebarZoneRange slabRebarZoneRange2 = new SlabRebarZoneRange
		{
			Layer = slabRebarLayer_0,
			Direction = ((!bool_28) ? "Y" : "X"),
			StartCoord = double_14,
			EndCoord = double_15,
			MinAlongRebar = double_16,
			MaxAlongRebar = double_17
		};
		if (!WHgHgid0h3Y(slabDetailingSlab_3, slabRebarZoneRange2))
		{
			list_9.Add(new q03sfFZhuG29ZnGMyfGf
			{
				Exclusion = slabRebarZoneRange2,
				SelectionKey = IIkHgMXDfoJ(slabRebarZoneRange2),
				ForX = bool_28,
				DrawStart = double_14,
				DrawEnd = double_15,
				DrawCoord = (double_16 + double_17) / 2.0
			});
		}
	}

	private static bool KsxHgUEkLER(SlabDetailingSlab slabDetailingSlab_3, SlabTopRebarZone slabTopRebarZone_0)
	{
		return slabDetailingSlab_3.RebarZoneExclusions?.Any((SlabRebarZoneRange item) =>
		{
			if (item.Layer != SlabRebarLayer.TopAdd)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(item.ZoneKey) && item.ZoneKey == slabTopRebarZone_0.StableKey)
			{
				return true;
			}
			return item.Direction == slabTopRebarZone_0.Direction && Math.Abs(item.StartCoord - slabTopRebarZone_0.StartCoord) < 50.0 && Math.Abs(item.EndCoord - slabTopRebarZone_0.EndCoord) < 50.0 && Math.Abs(item.MinAlongRebar - slabTopRebarZone_0.MinAlongRebar) < 50.0 && Math.Abs(item.MaxAlongRebar - slabTopRebarZone_0.MaxAlongRebar) < 50.0;
		}) ?? false;
	}

	private static bool mTCHgLQYSwc(SlabDetailingSlab slabDetailingSlab_3, SlabRebarLayer slabRebarLayer_0, bool bool_28, double double_14, double double_15, double double_16)
	{
		List<SlabRebarZoneRange> rebarZoneExclusions = slabDetailingSlab_3.RebarZoneExclusions;
		if (rebarZoneExclusions == null)
		{
			return false;
		}
		string gYqZ6sTt8bp = (bool_28 ? "X" : "Y");
		return rebarZoneExclusions.Any((SlabRebarZoneRange item) => item.Layer == slabRebarLayer_0 && item.Direction == gYqZ6sTt8bp && double_14 >= item.MinAlongRebar - 50.0 && double_14 <= item.MaxAlongRebar + 50.0 && Math.Abs(item.StartCoord - double_15) < 75.0 && Math.Abs(item.EndCoord - double_16) < 75.0);
	}

	private static bool Ly5HgCuH0iA(SlabDetailingSlab slabDetailingSlab_3, SlabRebarLayer slabRebarLayer_0, bool bool_28, double double_14, double double_15, double double_16, double double_17)
	{
		return WHgHgid0h3Y(slabDetailingSlab_3, new SlabRebarZoneRange
		{
			Layer = slabRebarLayer_0,
			Direction = (bool_28 ? "X" : "Y"),
			StartCoord = double_14,
			EndCoord = double_15,
			MinAlongRebar = double_16,
			MaxAlongRebar = double_17
		});
	}

	private static bool WHgHgid0h3Y(SlabDetailingSlab slabDetailingSlab_3, SlabRebarZoneRange slabRebarZoneRange_0)
	{
		return slabDetailingSlab_3.RebarZoneExclusions?.Any((SlabRebarZoneRange item) => bwpHgeprGPw(item, slabRebarZoneRange_0)) ?? false;
	}

	private static bool bwpHgeprGPw(SlabRebarZoneRange slabRebarZoneRange_0, SlabRebarZoneRange slabRebarZoneRange_1)
	{
		if (slabRebarZoneRange_0 == null || slabRebarZoneRange_1 == null || slabRebarZoneRange_0.Layer != slabRebarZoneRange_1.Layer || slabRebarZoneRange_0.Direction != slabRebarZoneRange_1.Direction)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(slabRebarZoneRange_0.ZoneKey) || !string.IsNullOrEmpty(slabRebarZoneRange_1.ZoneKey))
		{
			return slabRebarZoneRange_0.ZoneKey == slabRebarZoneRange_1.ZoneKey;
		}
		if (!(Math.Abs(slabRebarZoneRange_0.StartCoord - slabRebarZoneRange_1.StartCoord) < 50.0) || !(Math.Abs(slabRebarZoneRange_0.EndCoord - slabRebarZoneRange_1.EndCoord) < 50.0) || !(Math.Abs(slabRebarZoneRange_0.MinAlongRebar - slabRebarZoneRange_1.MinAlongRebar) < 50.0))
		{
			return false;
		}
		return Math.Abs(slabRebarZoneRange_0.MaxAlongRebar - slabRebarZoneRange_1.MaxAlongRebar) < 50.0;
	}

	private static SlabRebarZoneRange CbvHglrXnBN(SlabRebarZoneRange slabRebarZoneRange_0)
	{
		return new SlabRebarZoneRange
		{
			Layer = slabRebarZoneRange_0.Layer,
			Direction = slabRebarZoneRange_0.Direction,
			ZoneKey = slabRebarZoneRange_0.ZoneKey,
			StartCoord = slabRebarZoneRange_0.StartCoord,
			EndCoord = slabRebarZoneRange_0.EndCoord,
			MinAlongRebar = slabRebarZoneRange_0.MinAlongRebar,
			MaxAlongRebar = slabRebarZoneRange_0.MaxAlongRebar
		};
	}

	private static string IIkHgMXDfoJ(SlabRebarZoneRange slabRebarZoneRange_0)
	{
		if (!string.IsNullOrEmpty(slabRebarZoneRange_0.ZoneKey))
		{
			return $"{slabRebarZoneRange_0.Layer}|{slabRebarZoneRange_0.ZoneKey}";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2:F1}|{3:F1}|{4:F1}|{5:F1}", slabRebarZoneRange_0.Layer, slabRebarZoneRange_0.Direction, slabRebarZoneRange_0.StartCoord, slabRebarZoneRange_0.EndCoord, slabRebarZoneRange_0.MinAlongRebar, slabRebarZoneRange_0.MaxAlongRebar);
	}

	private void ijvHg9n49gG(SlabPanel slabPanel_0, int int_7, Action<int> action_0)
	{
		List<(double, double)> DM9Z6eJ0WcG = slabPanel_0.BoundaryVertices;
		int FDvZ6lwrRnL = DM9Z6eJ0WcG.Count;
		if (FDvZ6lwrRnL < 3)
		{
			return;
		}
		int num = int_7;
		while (true)
		{
			int num2 = (num + 1) % FDvZ6lwrRnL;
			if (num2 == int_7)
			{
				break;
			}
			(double, double) valueTuple_ = rBcHavUFvUy(num);
			(double, double) valueTuple_2 = rBcHavUFvUy(num2);
			if (OPhHqNooiqX(valueTuple_, valueTuple_2) > 20.0)
			{
				break;
			}
			action_0(num2);
			num = num2;
		}
		num = int_7;
		while (true)
		{
			int num3 = (num - 1 + FDvZ6lwrRnL) % FDvZ6lwrRnL;
			if (num3 == int_7)
			{
				break;
			}
			(double, double) valueTuple_3 = rBcHavUFvUy(num3);
			(double, double) valueTuple_4 = rBcHavUFvUy(num);
			if (OPhHqNooiqX(valueTuple_3, valueTuple_4) > 20.0)
			{
				break;
			}
			action_0(num3);
			num = num3;
		}
		(double, double) rBcHavUFvUy(int num4)
		{
			(double, double) tuple = DM9Z6eJ0WcG[num4];
			(double, double) tuple2 = DM9Z6eJ0WcG[(num4 + 1) % FDvZ6lwrRnL];
			return (tuple2.Item1 - tuple.Item1, tuple2.Item2 - tuple.Item2);
		}
	}

	public void DWJHgx08uf4(List<SlabPanel> list_9)
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null)
		{
			return;
		}
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		List<SlabPanel> list = ((list_9 != null && list_9.Count > 0) ? list_9 : SelectedPanelsForMerging.ToList());
		if (list.Count >= 2)
		{
			List<(double, double)> source = list.SelectMany((SlabPanel p) => p.BoundaryVertices).ToList();
			List<(double, double)> list2 = PolygonRectangleDecomposer.XcZnpIePf7k(list.Select((SlabPanel p) => p.BoundaryVertices).ToList());
			bool flag = false;
			if (list2.Count > 0)
			{
				foreach (SlabPanel item6 in list)
				{
					List<(double, double)> boundaryVertices = item6.BoundaryVertices;
					if (boundaryVertices != null && boundaryVertices.Count != 0)
					{
						double num = boundaryVertices.Average(((double X, double Y) v) => v.X);
						double num2 = boundaryVertices.Average(((double X, double Y) v) => v.Y);
						if (!SlabGeometryHelper.mLLnF6i8R1h(num, num2, list2))
						{
							flag = true;
							LogHelper.Log($"Merge Warning: Panel {item6.Mark} centroid ({num:F1},{num2:F1}) outside union polygon. Triggering Bounding Box fallback.");
							break;
						}
					}
				}
			}
			if ((list2.Count == 0) | flag)
			{
				double item = source.Min(((double X, double Y) v) => v.X);
				double item2 = source.Max(((double X, double Y) v) => v.X);
				double item3 = source.Min(((double X, double Y) v) => v.Y);
				double item4 = source.Max(((double X, double Y) v) => v.Y);
				list2 = new List<(double, double)>
				{
					(item, item3),
					(item2, item3),
					(item2, item4),
					(item, item4)
				};
			}
			List<(double, double)> boundaryVertices2 = list2;
			double num3 = list2.Min(((double X, double Y) v) => v.X);
			double num4 = list2.Max(((double X, double Y) v) => v.X);
			double num5 = list2.Min(((double X, double Y) v) => v.Y);
			double num6 = list2.Max(((double X, double Y) v) => v.Y);
			SlabPanel slabPanel2 = list.First();
			double elevationTop = list.Max((SlabPanel p) => p.ElevationTop);
			double elevationBottom = list.Max((SlabPanel p) => p.ElevationBottom);
			double baseElevation = list.Max((SlabPanel p) => p.BaseElevation);
			double num7 = list.Max((SlabPanel p) => p.Thickness);
			SlabPanel item5 = new SlabPanel
			{
				Mark = slabPanel2.Mark,
				Length = num4 - num3,
				Width = num6 - num5,
				BoundaryVertices = boundaryVertices2,
				ElevationTop = elevationTop,
				ElevationBottom = elevationBottom,
				Thickness = ((num7 <= 0.0) ? slabPanel2.Thickness : num7),
				BaseElevation = baseElevation,
				IsSunken = list.Any((SlabPanel p) => p.IsSunken),
				SkipTop = false,
				SkipBot = slabPanel2.SkipBot,
				IsFullHat = slabPanel2.IsFullHat
			};
			foreach (SlabPanel item7 in list)
			{
				selectedSlab.Panels.Remove(item7);
			}
			selectedSlab.Panels.Add(item5);
			SelectedPanelsForMerging.Clear();
			wnFHgZF8lSh(selectedSlab);
			OnPropertyChanged("Model");
			PhKHgo5OMtW();
			UpdateCanvas();
		}
		else
		{
			MessageBox.Show("Vui long chon it nhat 2 o san de gop.");
		}
	}

	public void IppHgm6clAk(List<SlabPanel> list_9)
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null || list_9 == null)
		{
			return;
		}
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		if (list_9.Count != 0)
		{
			if (MessageBox.Show($"Ban co muon xoa {list_9.Count} panel?", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			foreach (SlabPanel item in list_9)
			{
				selectedSlab.Panels.Remove(item);
			}
			SelectedPanelsForMerging.Clear();
			wnFHgZF8lSh(selectedSlab);
			OnPropertyChanged("Model");
			UpdateCanvas();
		}
		else
		{
			MessageBox.Show("Vui long chon cac o san de xoa.");
		}
	}

	public void FgnHgjRd8Q0(bool bool_28 = false)
	{
		if (((SlabDetailingModel)CW0HK10nVrj).SelectedSlab == null)
		{
			return;
		}
		SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
		bool flag = false;
		int num = 0;
		do
		{
			flag = false;
			num++;
			SlabPanel slabPanel2 = null;
			SlabPanel slabPanel3 = null;
			for (int i = 0; i < selectedSlab.Panels.Count; i++)
			{
				for (int j = i + 1; j < selectedSlab.Panels.Count; j++)
				{
					SlabPanel slabPanel4 = selectedSlab.Panels[i];
					SlabPanel slabPanel5 = selectedSlab.Panels[j];
					if (!slabPanel4.IsCantileverRegion && !slabPanel5.IsCantileverRegion && dV7HgTg7f8y(slabPanel4, slabPanel5, selectedSlab.BeamGeometries))
					{
						slabPanel2 = slabPanel4;
						slabPanel3 = slabPanel5;
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag && slabPanel2 != null && slabPanel3 != null)
			{
				FlUHg3voQxr(selectedSlab, slabPanel2, slabPanel3);
			}
		}
		while (flag && num < 50);
		if (num <= 1)
		{
			if (!bool_28)
			{
				MessageBox.Show("Khong tim thay panel san nho nao thoa man dieu kien gop.", "Auto Merge", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			return;
		}
		UpdateCanvas();
		if (!bool_28)
		{
			MessageBox.Show("Da tu dong gop cac panel san nho khong co dam ngan cach.", "Auto Merge", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	public void bY0HgNL65dJ()
	{
		if (CW0HK10nVrj != null && ((SlabDetailingModel)CW0HK10nVrj).SlabList != null && ((SlabDetailingModel)CW0HK10nVrj).SlabList.Count != 0 && ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab != null)
		{
			int num = ((SlabDetailingModel)CW0HK10nVrj).SlabList.IndexOf(((SlabDetailingModel)CW0HK10nVrj).SelectedSlab);
			if (num > 0)
			{
				((SlabDetailingModel)CW0HK10nVrj).SelectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SlabList[num - 1];
			}
			else
			{
				MessageBox.Show("Da la o san dau tien trong danh sach.");
			}
		}
	}

	public void fCmHgcwKPl8()
	{
		if (CW0HK10nVrj != null && ((SlabDetailingModel)CW0HK10nVrj).SlabList != null && ((SlabDetailingModel)CW0HK10nVrj).SlabList.Count != 0 && ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab != null)
		{
			int num = ((SlabDetailingModel)CW0HK10nVrj).SlabList.IndexOf(((SlabDetailingModel)CW0HK10nVrj).SelectedSlab);
			if (num < ((SlabDetailingModel)CW0HK10nVrj).SlabList.Count - 1)
			{
				((SlabDetailingModel)CW0HK10nVrj).SelectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SlabList[num + 1];
			}
		}
	}

	private bool dV7HgTg7f8y(SlabPanel slabPanel_0, SlabPanel slabPanel_1, List<List<(double, double)>> list_9)
	{
		double elevationTop = slabPanel_0.ElevationTop;
		double elevationTop2 = slabPanel_1.ElevationTop;
		double elevationBottom = slabPanel_0.ElevationBottom;
		double elevationBottom2 = slabPanel_1.ElevationBottom;
		if (!(Math.Abs(elevationTop - elevationTop2) <= 1.0) || !(Math.Abs(elevationBottom - elevationBottom2) <= 1.0))
		{
			return false;
		}
		for (int i = 0; i < slabPanel_0.BoundaryVertices.Count; i++)
		{
			(double, double) valueTuple_ = slabPanel_0.BoundaryVertices[i];
			(double, double) valueTuple_2 = slabPanel_0.BoundaryVertices[(i + 1) % slabPanel_0.BoundaryVertices.Count];
			for (int j = 0; j < slabPanel_1.BoundaryVertices.Count; j++)
			{
				(double, double) valueTuple_3 = slabPanel_1.BoundaryVertices[j];
				(double, double) valueTuple_4 = slabPanel_1.BoundaryVertices[(j + 1) % slabPanel_1.BoundaryVertices.Count];
				if (d7bHgP896Qo(valueTuple_, valueTuple_2, valueTuple_3, valueTuple_4, out var valueTuple_5, out var valueTuple_6))
				{
					double double_ = (valueTuple_5.Item1 + valueTuple_6.Item1) / 2.0;
					double double_2 = (valueTuple_5.Item2 + valueTuple_6.Item2) / 2.0;
					if (!YTbHgRi5AEw(double_, double_2, list_9))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void FlUHg3voQxr(SlabDetailingSlab slabDetailingSlab_3, SlabPanel slabPanel_0, SlabPanel slabPanel_1)
	{
		List<(double, double)> list = new List<(double, double)>();
		list.AddRange(slabPanel_0.BoundaryVertices);
		list.AddRange(slabPanel_1.BoundaryVertices);
		double num = list.Min(((double X, double Y) v) => v.X);
		double num2 = list.Max(((double X, double Y) v) => v.X);
		double num3 = list.Min(((double X, double Y) v) => v.Y);
		double num4 = list.Max(((double X, double Y) v) => v.Y);
		List<(double, double)> boundaryVertices = new List<(double, double)>
		{
			(num, num3),
			(num2, num3),
			(num2, num4),
			(num, num4)
		};
		SlabPanel item = new SlabPanel
		{
			Mark = slabPanel_0.Mark,
			Length = num2 - num,
			Width = num4 - num3,
			BoundaryVertices = boundaryVertices,
			ElevationTop = Math.Max(slabPanel_0.ElevationTop, slabPanel_1.ElevationTop),
			ElevationBottom = Math.Max(slabPanel_0.ElevationBottom, slabPanel_1.ElevationBottom),
			Thickness = Math.Max(slabPanel_0.Thickness, slabPanel_1.Thickness),
			BaseElevation = Math.Max(slabPanel_0.BaseElevation, slabPanel_1.BaseElevation),
			IsSunken = (slabPanel_0.IsSunken || slabPanel_1.IsSunken),
			SkipTop = false,
			SkipBot = (slabPanel_0.SkipBot && slabPanel_1.SkipBot),
			IsFullHat = (slabPanel_0.IsFullHat || slabPanel_1.IsFullHat)
		};
		slabDetailingSlab_3.Panels.Remove(slabPanel_0);
		slabDetailingSlab_3.Panels.Remove(slabPanel_1);
		slabDetailingSlab_3.Panels.Add(item);
		wnFHgZF8lSh(slabDetailingSlab_3);
	}

	private static void wnFHgZF8lSh(SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3?.Panels == null)
		{
			return;
		}
		int num = 1;
		int num2 = 1;
		foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
		{
			panel.Mark = ((!panel.IsCantileverRegion) ? $"P{num++}" : $"C{num2++}");
		}
	}

	private bool d7bHgP896Qo((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2, (double, double) valueTuple_3, out (double, double) valueTuple_4, out (double, double) valueTuple_5)
	{
		valueTuple_4 = (0.0, 0.0);
		valueTuple_5 = (0.0, 0.0);
		double num = valueTuple_1.Item1 - valueTuple_0.Item1;
		double num2 = valueTuple_1.Item2 - valueTuple_0.Item2;
		double num3 = valueTuple_3.Item1 - valueTuple_2.Item1;
		double num4 = valueTuple_3.Item2 - valueTuple_2.Item2;
		if (Math.Abs(num * num4 - num2 * num3) <= 1.0)
		{
			if (Math.Abs((valueTuple_1.Item1 - valueTuple_0.Item1) * (valueTuple_2.Item2 - valueTuple_0.Item2) - (valueTuple_1.Item2 - valueTuple_0.Item2) * (valueTuple_2.Item1 - valueTuple_0.Item1)) <= 1.0)
			{
				bool flag;
				double num5;
				if (!(flag = Math.Abs(num) < Math.Abs(num2)))
				{
					(num5, _) = valueTuple_0;
				}
				else
				{
					num5 = valueTuple_0.Item2;
				}
				double val = num5;
				double num6;
				if (!flag)
				{
					(num6, _) = valueTuple_1;
				}
				else
				{
					num6 = valueTuple_1.Item2;
				}
				double val2 = num6;
				double num7;
				if (!flag)
				{
					(num7, _) = valueTuple_2;
				}
				else
				{
					num7 = valueTuple_2.Item2;
				}
				double val3 = num7;
				double num8;
				if (!flag)
				{
					(num8, _) = valueTuple_3;
				}
				else
				{
					num8 = valueTuple_3.Item2;
				}
				double val4 = num8;
				double val5 = Math.Min(val, val2);
				double val6 = Math.Max(val, val2);
				double val7 = Math.Min(val3, val4);
				double val8 = Math.Max(val3, val4);
				double num9 = Math.Max(val5, val7);
				double num10 = Math.Min(val6, val8);
				if (num10 - num9 >= 10.0)
				{
					if (!flag)
					{
						valueTuple_4 = (num9, valueTuple_0.Item2);
						valueTuple_5 = (num10, valueTuple_0.Item2);
					}
					else
					{
						valueTuple_4 = (valueTuple_0.Item1, num9);
						valueTuple_5 = (valueTuple_0.Item1, num10);
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool YTbHgRi5AEw(double double_14, double double_15, List<List<(double, double)>> list_9)
	{
		foreach (List<(double, double)> item in list_9)
		{
			if (qrsHqTTCkbQ(double_14, double_15, item))
			{
				return true;
			}
		}
		return false;
	}

	public void CreateReinforcement()
	{
		LogHelper.Log("CreateReinforcement Started.");
		JYCHOzujrkn();
		if (((SlabDetailingModel)CW0HK10nVrj).SlabList.Count != 0)
		{
			SlabDetailingSlab selectedSlab = ((SlabDetailingModel)CW0HK10nVrj).SelectedSlab;
			if (selectedSlab != null)
			{
				foreach (SlabDetailingSlab slab in ((SlabDetailingModel)CW0HK10nVrj).SlabList)
				{
					slab.IsCreateBottom = selectedSlab.IsCreateBottom;
					slab.IsCreateTop = selectedSlab.IsCreateTop;
					slab.IsCreateTopAdd = selectedSlab.IsCreateTopAdd;
					slab.IsCreateTopAddDistribution = selectedSlab.IsCreateTopAddDistribution;
					slab.IsCreateSpacer = selectedSlab.IsCreateSpacer;
					slab.IsCreateBottomHook = selectedSlab.IsCreateBottomHook;
					slab.UseVaryingConstraints = selectedSlab.UseVaryingConstraints;
					slab.BottomHookType = selectedSlab.BottomHookType;
					slab.IsCreateTopHook = selectedSlab.IsCreateTopHook;
					slab.TopHookType = selectedSlab.TopHookType;
					SlabRebarSetItem slabRebarSetItem = selectedSlab.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "X");
					SlabRebarSetItem slabRebarSetItem2 = selectedSlab.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "Y");
					SlabRebarSetItem slabRebarSetItem3 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "X");
					SlabRebarSetItem slabRebarSetItem4 = slab.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "Y");
					if (slabRebarSetItem != null && slabRebarSetItem3 != null)
					{
						slabRebarSetItem3.HookLength = slabRebarSetItem.HookLength;
					}
					if (slabRebarSetItem2 != null && slabRebarSetItem4 != null)
					{
						slabRebarSetItem4.HookLength = slabRebarSetItem2.HookLength;
					}
				}
			}
			int num = 0;
			List<ElementId> list = new List<ElementId>();
			wBuHEcfwYMd.Clear();
			bgpHET02G0q.Clear();
			Last2DItemCount = 0;
			LastBendingDetailCount = 0;
			LastSpreadRegionCount = 0;
			LastRebarTagCount = 0;
			Last2DDimensionCount = 0;
			Last2DSingleSkippedCount = 0;
			Last2DWarning = string.Empty;
			try
			{
				if (IsCreate2DPresentation && FqpHKu1FGtU.ActiveView is ViewPlan)
				{
					FloorRebarCreator.NSKeVH1Wcx0(FqpHKu1FGtU, bool_0: false);
				}
				using (Transaction transaction = new Transaction(FqpHKu1FGtU, "HT-Structural: Bố trí thép sàn"))
				{
					transaction.Start();
					foreach (SlabDetailingSlab slab2 in ((SlabDetailingModel)CW0HK10nVrj).SlabList)
					{
						if (slab2.SlabElementIds.Count == 0)
						{
							continue;
						}
						gJnH4iQhK5n = slab2;
						int count = wBuHEcfwYMd.Count;
						try
						{
							Element element = FqpHKu1FGtU.GetElement(slab2.SlabElementIds[0]);
							mxrHq3Xgyef(slab2);
							if (slab2.IsCreateTop || slab2.IsCreateTopAdd)
							{
								ScaHgkht4aX(slab2);
							}
							if (slab2.IsCreateBottom && !TOuHgJ1YxLL(slab2, element))
							{
								lnyHg6xD4CH(slab2, element);
							}
							if (slab2.IsCreateTop && !Y7dHgbMNLdF(slab2, element))
							{
								b8gHgQcb01a(slab2, element);
							}
							if (slab2.IsCreateTopAdd)
							{
								sJQHai7Tkuw(slab2, element);
							}
							if (slab2.IsCreateSpacer)
							{
								hNAHgr0lLFF(slab2, element);
							}
							List<Rebar> list2 = wBuHEcfwYMd.Skip(count).ToList();
							if (list2.Count <= 0)
							{
								continue;
							}
							ccUHghPKDWY(slab2, list2);
							if (IsCreate2DPresentation)
							{
								list.AddRange(list2.Select((Rebar x) => x.Id));
							}
							num += list2.Count;
						}
						catch (Exception ex)
						{
							LogHelper.dJPnYzDI6v1("Error on level " + slab2.LevelName, ex);
						}
					}
					LogHelper.Log($"STEP: Clearing {wBuHEcfwYMd?.Count ?? 0} rebar references BEFORE commit...");
					wBuHEcfwYMd?.Clear();
					transaction.Commit();
					LogHelper.Log($"STEP: Transaction committed. Total: {num}");
				}
				if (!IsCreate2DPresentation || list.Count <= 0)
				{
					return;
				}
				if (FqpHKu1FGtU.ActiveView is ViewPlan)
				{
					try
					{
						using Transaction transaction2 = new Transaction(FqpHKu1FGtU, "HT-Structural: Trình bày thép sàn 2D");
						transaction2.Start();
						SlabPresentationResult slabPresentationResult2 = SlabRebarPresentationHelper.Create(FqpHKu1FGtU, FqpHKu1FGtU.ActiveView, list, CurrentInfoSettings, LN1HqnMiB5n(bool_28: true), SelectedDrawingMode, bgpHET02G0q);
						transaction2.Commit();
						Last2DItemCount = slabPresentationResult2.DetailItemCount;
						LastBendingDetailCount = slabPresentationResult2.BendingDetailCount;
						LastSpreadRegionCount = slabPresentationResult2.SpreadRegionCount;
						LastRebarTagCount = slabPresentationResult2.TagCount;
						Last2DDimensionCount = slabPresentationResult2.DimensionCount;
						Last2DSingleSkippedCount = slabPresentationResult2.SkippedSingleRebarCount;
						Last2DWarning = slabPresentationResult2.Warning;
						LogHelper.Log($"Slab 2D presentation committed. DetailItems={Last2DItemCount}, BendingDetails={LastBendingDetailCount}, SpreadRegions={LastSpreadRegionCount}, Tags={LastRebarTagCount}, Dimensions={Last2DDimensionCount}, Skipped={slabPresentationResult2.SkippedRebarCount}, SingleSkipped={Last2DSingleSkippedCount}");
						return;
					}
					catch (Exception ex2)
					{
						Last2DWarning = "Đã tạo Rebar nhưng phần trình bày 2D gặp lỗi: " + ex2.Message;
						LogHelper.dJPnYzDI6v1("Slab 2D presentation error", ex2);
						return;
					}
				}
				Last2DWarning = "Đã tạo Rebar nhưng chưa trình bày 2D vì view hiện hành không phải mặt bằng.";
				return;
			}
			catch (Exception ex3)
			{
				LogHelper.dJPnYzDI6v1("CreateReinforcement Fatal Error", ex3);
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				LastRebarCount = num;
				LogHelper.Log("STEP: CreateReinforcement method exiting (rebar refs kept for stability).");
				LogHelper.fNHndsZyglE();
			}
		}
		MessageBox.Show("Khong tim thay o san nao trong danh sach.");
	}

	private bool TOuHgJ1YxLL(SlabDetailingSlab slabDetailingSlab_3, Element element_1)
	{
		if (slabDetailingSlab_3 == null || !slabDetailingSlab_3.UseVaryingConstraints)
		{
			return false;
		}
		if (ACJHgGu0FvK(slabDetailingSlab_3, element_1, out var string_))
		{
			Floor floor_ = element_1 as Floor;
			SlabRebarSetItem slabRebarSetItem = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "X");
			SlabRebarSetItem slabRebarSetItem2 = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "Y");
			if (slabRebarSetItem != null || slabRebarSetItem2 != null)
			{
				List<Rebar> list = new List<Rebar>();
				int num = 0;
				int num2 = 0;
				bool flag = false;
				using (SubTransaction subTransaction = new SubTransaction(FqpHKu1FGtU))
				{
					try
					{
						subTransaction.Start();
						flag = true;
						if (slabRebarSetItem != null)
						{
							VaryingRebarSetResult varyingRebarSetResult = biBHgDqMOjR(slabDetailingSlab_3, floor_, slabRebarSetItem, bool_28: true, slabRebarSetItem2, CurrentInfoSettings.TagBottomX);
							list.AddRange(varyingRebarSetResult.Rebars);
							num += varyingRebarSetResult.VaryingSetCount;
							num2 += varyingRebarSetResult.UniformSetCount;
						}
						if (slabRebarSetItem2 != null)
						{
							VaryingRebarSetResult varyingRebarSetResult2 = biBHgDqMOjR(slabDetailingSlab_3, floor_, slabRebarSetItem2, bool_28: false, slabRebarSetItem, CurrentInfoSettings.TagBottomY);
							list.AddRange(varyingRebarSetResult2.Rebars);
							num += varyingRebarSetResult2.VaryingSetCount;
							num2 += varyingRebarSetResult2.UniformSetCount;
						}
						subTransaction.Commit();
						flag = false;
					}
					catch (Exception ex)
					{
						if (flag)
						{
							try
							{
								subTransaction.RollBack();
							}
							catch
							{
							}
						}
						LogHelper.Log($"[AUTO-SLAB-VARYING] fallback level={slabDetailingSlab_3.LevelName}; reason=tao varying that bai: {ex.Message}");
						return false;
					}
				}
				wBuHEcfwYMd.AddRange(list);
				LogHelper.Log($"[AUTO-SLAB-VARYING] success level={slabDetailingSlab_3.LevelName}; sets={list.Count}; varyingSets={num}; uniformSets={num2}");
				return true;
			}
			return false;
		}
		LogHelper.Log("[AUTO-SLAB-VARYING] fallback level=" + slabDetailingSlab_3.LevelName + "; reason=" + string_);
		return false;
	}

	private VaryingRebarSetResult biBHgDqMOjR(SlabDetailingSlab slabDetailingSlab_3, Floor floor_0, SlabRebarSetItem slabRebarSetItem_0, bool bool_28, SlabRebarSetItem slabRebarSetItem_1, string string_2)
	{
		RebarBarType barType = vw8Hgq8c1mQ(slabRebarSetItem_0.Diameter);
		double double_ = ((slabRebarSetItem_0.Spacing <= 1.0) ? 200.0 : slabRebarSetItem_0.Spacing);
		double layerOffset = 0.0;
		if (((!bool_28) ? (!slabDetailingSlab_3.IsInvertBottom) : slabDetailingSlab_3.IsInvertBottom) && slabRebarSetItem_1 != null)
		{
			layerOffset = vw8Hgq8c1mQ(slabRebarSetItem_1.Diameter).XyyndMBU1Rg();
		}
		XYZ vec = ((!bool_28) ? XYZ.BasisY : XYZ.BasisX);
		XYZ barDirection = slabDetailingSlab_3.t96n85AHCRi().OfVector(vec).Normalize();
		VaryingRebarSetRequest request = new VaryingRebarSetRequest
		{
			Floor = floor_0,
			BarType = barType,
			BarDirection = barDirection,
			Spacing = double_.UkxndTOb2wG(),
			SideCover = slabDetailingSlab_3.EffectiveCoverAnchor.UkxndTOb2wG(),
			DistributionEdgeOffset = 25.0.UkxndTOb2wG(),
			BottomCover = slabDetailingSlab_3.EffectiveCoverBottom.UkxndTOb2wG(),
			LayerOffset = layerOffset,
			PlaceAtBottom = true,
			RequireVariableLength = false
		};
		VaryingRebarSetResult varyingRebarSetResult = new VaryingRebarSetCreator(FqpHKu1FGtU).Create(request);
		foreach (Rebar rebar in varyingRebarSetResult.Rebars)
		{
			if (!string.IsNullOrEmpty(string_2))
			{
				((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
			}
		}
		LogHelper.Log($"[AUTO-SLAB-VARYING] direction={(bool_28 ? "X" : "Y")}; bars={varyingRebarSetResult.BarCount}; sets={varyingRebarSetResult.SetCount}; varyingSets={varyingRebarSetResult.VaryingSetCount}; api={varyingRebarSetResult.ApiMode}");
		return varyingRebarSetResult;
	}

	private bool Y7dHgbMNLdF(SlabDetailingSlab slabDetailingSlab_3, Element element_1)
	{
		if (slabDetailingSlab_3 == null || !slabDetailingSlab_3.UseVaryingConstraints)
		{
			return false;
		}
		if (WqyHgBUx9hp(slabDetailingSlab_3, element_1, out var string_))
		{
			Floor floor_ = element_1 as Floor;
			SlabRebarSetItem slabRebarSetItem = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Top && set.Direction == "X");
			SlabRebarSetItem slabRebarSetItem2 = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Top && set.Direction == "Y");
			if (slabRebarSetItem == null && slabRebarSetItem2 == null)
			{
				return false;
			}
			List<Rebar> list = new List<Rebar>();
			int num = 0;
			int num2 = 0;
			bool flag = false;
			using (SubTransaction subTransaction = new SubTransaction(FqpHKu1FGtU))
			{
				try
				{
					subTransaction.Start();
					flag = true;
					(double, double) tuple = MM7HgExPZ04(slabDetailingSlab_3);
					if (slabRebarSetItem != null)
					{
						VaryingRebarSetResult varyingRebarSetResult = O6cHgvV3kTw(slabDetailingSlab_3, floor_, slabRebarSetItem, bool_28: true, tuple.Item1, CurrentInfoSettings.TagTopX);
						list.AddRange(varyingRebarSetResult.Rebars);
						num += varyingRebarSetResult.VaryingSetCount;
						num2 += varyingRebarSetResult.UniformSetCount;
					}
					if (slabRebarSetItem2 != null)
					{
						VaryingRebarSetResult varyingRebarSetResult2 = O6cHgvV3kTw(slabDetailingSlab_3, floor_, slabRebarSetItem2, bool_28: false, tuple.Item2, CurrentInfoSettings.TagTopY);
						list.AddRange(varyingRebarSetResult2.Rebars);
						num += varyingRebarSetResult2.VaryingSetCount;
						num2 += varyingRebarSetResult2.UniformSetCount;
					}
					subTransaction.Commit();
					flag = false;
				}
				catch (Exception ex)
				{
					if (flag)
					{
						try
						{
							subTransaction.RollBack();
						}
						catch
						{
						}
					}
					LogHelper.Log($"[AUTO-SLAB-TOP-VARYING] fallback level={slabDetailingSlab_3.LevelName}; reason=tao varying that bai: {ex.Message}");
					return false;
				}
			}
			wBuHEcfwYMd.AddRange(list);
			LogHelper.Log($"[AUTO-SLAB-TOP-VARYING] success level={slabDetailingSlab_3.LevelName}; sets={list.Count}; varyingSets={num}; uniformSets={num2}");
			return true;
		}
		LogHelper.Log("[AUTO-SLAB-TOP-VARYING] fallback level=" + slabDetailingSlab_3.LevelName + "; reason=" + string_);
		return false;
	}

	private VaryingRebarSetResult O6cHgvV3kTw(SlabDetailingSlab slabDetailingSlab_3, Floor floor_0, SlabRebarSetItem slabRebarSetItem_0, bool bool_28, double double_14, string string_2)
	{
		RebarBarType barType = vw8Hgq8c1mQ(slabRebarSetItem_0.Diameter);
		double double_15 = ((slabRebarSetItem_0.Spacing <= 1.0) ? 200.0 : slabRebarSetItem_0.Spacing);
		double num;
		if (slabRebarSetItem_0.HookLength <= 0.01)
		{
			num = ((!(slabDetailingSlab_3.BendLengthB > 0.01)) ? 100.0 : slabDetailingSlab_3.BendLengthB);
		}
		else
		{
			num = slabRebarSetItem_0.HookLength;
		}
		RebarHookType rebarHookType = ((!slabDetailingSlab_3.IsCreateTopHook) ? null : sSCHgg5KZZG(slabDetailingSlab_3.TopHookType));
		XYZ vec = (bool_28 ? XYZ.BasisX : XYZ.BasisY);
		XYZ barDirection = slabDetailingSlab_3.t96n85AHCRi().OfVector(vec).Normalize();
		VaryingRebarSetRequest request = new VaryingRebarSetRequest
		{
			Floor = floor_0,
			BarType = barType,
			BarDirection = barDirection,
			Spacing = double_15.UkxndTOb2wG(),
			SideCover = slabDetailingSlab_3.EffectiveCoverAnchor.UkxndTOb2wG(),
			DistributionEdgeOffset = 25.0.UkxndTOb2wG(),
			TopCover = slabDetailingSlab_3.EffectiveCoverTop.UkxndTOb2wG(),
			LayerOffset = double_14,
			PlaceAtBottom = false,
			HookDirection = -XYZ.BasisZ,
			StartHookLength = num.UkxndTOb2wG(),
			EndHookLength = num.UkxndTOb2wG(),
			StartHookType = rebarHookType,
			EndHookType = rebarHookType,
			StartHookOrientation = HTRebarHookOrientation.Right,
			EndHookOrientation = HTRebarHookOrientation.Right,
			RequireVariableLength = false
		};
		VaryingRebarSetResult varyingRebarSetResult = new VaryingRebarSetCreator(FqpHKu1FGtU).Create(request);
		foreach (Rebar rebar in varyingRebarSetResult.Rebars)
		{
			if (!string.IsNullOrEmpty(string_2))
			{
				((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
			}
		}
		LogHelper.Log($"[AUTO-SLAB-TOP-VARYING] direction={((!bool_28) ? "Y" : "X")}; bend={num:F0}mm; nativeHook={rebarHookType != null}; bars={varyingRebarSetResult.BarCount}; sets={varyingRebarSetResult.SetCount}; varyingSets={varyingRebarSetResult.VaryingSetCount}; api={varyingRebarSetResult.ApiMode}");
		return varyingRebarSetResult;
	}

	private static bool WqyHgBUx9hp(SlabDetailingSlab slabDetailingSlab_3, object object_5, out string string_2)
	{
		if (object_5 is Floor)
		{
			if (slabDetailingSlab_3.SlabElementIds != null && slabDetailingSlab_3.SlabElementIds.Count == 1)
			{
				List<List<(double X, double Y)>> holeVertices = slabDetailingSlab_3.HoleVertices;
				if (holeVertices == null || !holeVertices.Any((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3))
				{
					ObservableCollection<SlabPanel> panels = slabDetailingSlab_3.Panels;
					if (panels == null || !panels.Any((SlabPanel panel) => panel.HoleVertices?.Any((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3) ?? false))
					{
						if ((slabDetailingSlab_3.ZoneJoins?.Count ?? 0) <= 0 && (slabDetailingSlab_3.RebarZoneExclusions?.Count ?? 0) <= 0)
						{
							if (slabDetailingSlab_3.Panels == null || !slabDetailingSlab_3.Panels.Any((SlabPanel panel) => panel.IsSunken || panel.SlopeNormal == null || Math.Abs(panel.SlopeNormal.Normalize().DotProduct(XYZ.BasisZ)) < 0.999))
							{
								if (slabDetailingSlab_3.Panels != null && slabDetailingSlab_3.Panels.Count > 1)
								{
									double num = slabDetailingSlab_3.Panels.Max((SlabPanel panel) => panel.ElevationTop) - slabDetailingSlab_3.Panels.Min((SlabPanel panel) => panel.ElevationTop);
									double num2 = slabDetailingSlab_3.Panels.Max((SlabPanel panel) => panel.ElevationBottom) - slabDetailingSlab_3.Panels.Min((SlabPanel panel) => panel.ElevationBottom);
									if (num > 1.0 || num2 > 1.0)
									{
										string_2 = "cao do panel khong dong nhat";
										return false;
									}
								}
								string_2 = string.Empty;
								return true;
							}
							string_2 = "co san ha cot hoac san doc";
							return false;
						}
						string_2 = "co vung noi hoac loai tru thu cong";
						return false;
					}
				}
				string_2 = "Floor co lo mo";
				return false;
			}
			string_2 = "chi ho tro mot Floor";
			return false;
		}
		string_2 = "host khong phai Floor";
		return false;
	}

	private static bool ACJHgGu0FvK(SlabDetailingSlab slabDetailingSlab_3, object object_5, out string string_2)
	{
		if (!(object_5 is Floor))
		{
			string_2 = "host khong phai Floor";
			return false;
		}
		if (slabDetailingSlab_3.SlabElementIds != null && slabDetailingSlab_3.SlabElementIds.Count == 1)
		{
			if (!slabDetailingSlab_3.IsCreateBottomHook && !slabDetailingSlab_3.RebarSets.Any((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.HookLength > 0.01))
			{
				List<List<(double X, double Y)>> holeVertices = slabDetailingSlab_3.HoleVertices;
				if (holeVertices == null || !holeVertices.Any((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3))
				{
					ObservableCollection<SlabPanel> panels = slabDetailingSlab_3.Panels;
					if (panels == null || !panels.Any((SlabPanel panel) => panel.HoleVertices?.Any((List<(double X, double Y)> loop) => loop != null && loop.Count >= 3) ?? false))
					{
						if ((slabDetailingSlab_3.ZoneJoins?.Count ?? 0) > 0 || (slabDetailingSlab_3.RebarZoneExclusions?.Count ?? 0) > 0)
						{
							string_2 = "co vung noi hoac loai tru thu cong";
							return false;
						}
						if (slabDetailingSlab_3.Panels == null || !slabDetailingSlab_3.Panels.Any((SlabPanel panel) => panel.IsSunken || panel.SlopeNormal == null || Math.Abs(panel.SlopeNormal.Normalize().DotProduct(XYZ.BasisZ)) < 0.999))
						{
							if (slabDetailingSlab_3.Panels != null && slabDetailingSlab_3.Panels.Count > 1)
							{
								double num = slabDetailingSlab_3.Panels.Max((SlabPanel panel) => panel.ElevationTop) - slabDetailingSlab_3.Panels.Min((SlabPanel panel) => panel.ElevationTop);
								double num2 = slabDetailingSlab_3.Panels.Max((SlabPanel panel) => panel.ElevationBottom) - slabDetailingSlab_3.Panels.Min((SlabPanel panel) => panel.ElevationBottom);
								if (num > 1.0 || num2 > 1.0)
								{
									string_2 = "cao do panel khong dong nhat";
									return false;
								}
							}
							string_2 = string.Empty;
							return true;
						}
						string_2 = "co san ha cot hoac san doc";
						return false;
					}
				}
				string_2 = "Floor co lo mo";
				return false;
			}
			string_2 = "thep lop duoi dang co be ke hoac hook";
			return false;
		}
		string_2 = "chi ho tro mot Floor";
		return false;
	}

	public void ccUHghPKDWY(SlabDetailingSlab slabDetailingSlab_3, List<Rebar> list_9 = null)
	{
		LogHelper.Log($"AssignMetadataAndColors Started for {slabDetailingSlab_3.LevelName}. SpecificRebars: {list_9?.Count ?? 0}");
		RebarInfoSettings currentInfoSettings = CurrentInfoSettings;
		if (slabDetailingSlab_3 == null)
		{
			return;
		}
		List<Rebar> list = list_9 ?? ((wBuHEcfwYMd.Count <= 0) ? (from Rebar r in new FilteredElementCollector(FqpHKu1FGtU, FqpHKu1FGtU.ActiveView.Id).OfClass(typeof(Rebar))
			where r.GetHostId() == slabDetailingSlab_3.SlabElementIds[0]
			select r).ToList() : wBuHEcfwYMd);
		LogHelper.Log($"Assigning metadata to {list.Count} rebars.");
		if (list.Count == 0)
		{
			return;
		}
		try
		{
			Element element = FqpHKu1FGtU.GetElement(slabDetailingSlab_3.SlabElementIds[0]);
			Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0104;
				}
			}
			else
			{
				obj = null;
			}
			obj = slabDetailingSlab_3.Mark;
			goto IL_0104;
			IL_0104:
			string text = (string)obj;
			string text2 = slabDetailingSlab_3.LevelName;
			if (string.IsNullOrEmpty(text2) && element.LevelId != ElementId.InvalidElementId && FqpHKu1FGtU.GetElement(element.LevelId) is Level level)
			{
				text2 = level.Name;
			}
			string value = "";
			if (!currentInfoSettings.AssignHostMark)
			{
				if (currentInfoSettings.AssignLevelToPartition)
				{
					value = text2;
				}
			}
			else
			{
				value = text;
			}
			_ = new byte[7][]
			{
				new byte[3] { 255, 0, 0 },
				new byte[3] { 0, 0, 255 },
				new byte[3] { 0, 150, 0 },
				new byte[3] { 255, 100, 0 },
				new byte[3] { 180, 0, 180 },
				new byte[3] { 0, 180, 180 },
				new byte[3] { 139, 69, 19 }
			};
			new Dictionary<string, Autodesk.Revit.DB.Color>();
			foreach (Rebar item in list)
			{
				if (item == null || !item.IsValidObject)
				{
					continue;
				}
				if (!string.IsNullOrEmpty(value))
				{
					Parameter parameter2 = ((Element)item).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(value);
					}
				}
				if (!string.IsNullOrEmpty(currentInfoSettings.LevelParameterName))
				{
					Parameter parameter3 = item.LookupParameter(currentInfoSettings.LevelParameterName);
					if (parameter3 != null && !parameter3.IsReadOnly)
					{
						parameter3.Set(text2);
					}
				}
				Parameter parameter4 = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				object obj2;
				if (parameter4 != null)
				{
					obj2 = parameter4.AsString();
					if (obj2 != null)
					{
						continue;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("Assign Metadata Error: " + ex.ToString());
		}
	}

	public List<string> GjeHgwJcBBJ()
	{
		HashSet<string> hashSet = new HashSet<string>();
		try
		{
			Category category = FqpHKu1FGtU.Settings.Categories.get_Item(BuiltInCategory.OST_Rebar);
			if (category == null)
			{
				return new List<string> { "Comments", "Mark", "Partition", "Schedule Mark" };
			}
			List<ElementId> categories = new List<ElementId> { category.Id };
			foreach (ElementId item in ParameterFilterUtilities.GetFilterableParametersInCommon(FqpHKu1FGtU, categories))
			{
				try
				{
					long value = item.Value;
					if (value < 0L)
					{
						try
						{
							hashSet.Add(LabelUtils.GetLabelFor((BuiltInParameter)value));
						}
						catch
						{
						}
					}
					if (FqpHKu1FGtU.GetElement(item) is ParameterElement parameterElement)
					{
						hashSet.Add(parameterElement.GetDefinition().Name);
					}
				}
				catch
				{
				}
			}
			foreach (Rebar item2 in new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(Rebar)).Take(5))
			{
				foreach (Parameter parameter3 in item2.Parameters)
				{
					hashSet.Add(parameter3.Definition.Name);
				}
			}
			foreach (RebarBarType item3 in new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(RebarBarType)).Take(5))
			{
				foreach (Parameter parameter4 in item3.Parameters)
				{
					hashSet.Add(parameter4.Definition.Name);
				}
			}
		}
		catch
		{
		}
		hashSet.Add("Comments");
		hashSet.Add("Mark");
		hashSet.Add("Partition");
		hashSet.Add("Schedule Mark");
		return (from n in hashSet
			where !string.IsNullOrEmpty(n)
			orderby n
			select n).ToList();
	}

	private void b8gHgQcb01a(SlabDetailingSlab slabDetailingSlab_3, Element element_1)
	{
		LogHelper.Log("CreateTopLayerRebar Started for " + slabDetailingSlab_3.LevelName + ".");
		double double_ = slabDetailingSlab_3.EffectiveCoverTop.UkxndTOb2wG();
		double double_2 = slabDetailingSlab_3.Thickness.UkxndTOb2wG();
		XYZ basePoint = slabDetailingSlab_3.BasePoint;
		RebarHookType rebarHookType = (slabDetailingSlab_3.IsCreateTopHook ? sSCHgg5KZZG(slabDetailingSlab_3.TopHookType) : null);
		LogHelper.Log($"[TOP-HOOK] enabled={slabDetailingSlab_3.IsCreateTopHook}, type='{slabDetailingSlab_3.TopHookType}', nativeHook={rebarHookType != null}");
		double num = slabDetailingSlab_3.BoundaryVertices.Min(((double X, double Y) p) => p.X);
		double num2 = slabDetailingSlab_3.BoundaryVertices.Max(((double X, double Y) p) => p.X);
		double num3 = slabDetailingSlab_3.BoundaryVertices.Min(((double X, double Y) p) => p.Y);
		double num4 = slabDetailingSlab_3.BoundaryVertices.Max(((double X, double Y) p) => p.Y);
		List<(double, double)> list = slabDetailingSlab_3.BoundaryLoops.SelectMany((List<(double X, double Y)> l) => l).ToList();
		list.AddRange(slabDetailingSlab_3.Panels.SelectMany((SlabPanel p) => p.BoundaryVertices));
		if (list.Count == 0)
		{
			return;
		}
		double num5 = list.Min(((double X, double Y) v) => v.X);
		double num6 = list.Max(((double X, double Y) v) => v.X);
		double num7 = list.Min(((double X, double Y) v) => v.Y);
		double num8 = list.Max(((double X, double Y) v) => v.Y);
		List<SlabRebarSetItem> source = slabDetailingSlab_3.RebarSets.Where((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "X").ToList();
		List<SlabRebarSetItem> source2 = slabDetailingSlab_3.RebarSets.Where((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "Y").ToList();
		(double, double) tuple = MM7HgExPZ04(slabDetailingSlab_3);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		SlabRebarSetItem? slabRebarSetItem = source.FirstOrDefault();
		SlabRebarSetItem slabRebarSetItem2 = source2.FirstOrDefault();
		SlabRebarSetItem slabRebarSetItem3 = slabRebarSetItem;
		if (slabRebarSetItem3 != null)
		{
			RebarBarType rebarBarType_ = vw8Hgq8c1mQ(slabRebarSetItem3.Diameter);
			double num9 = slabRebarSetItem3.Spacing;
			if (!(num9 > 1.0))
			{
				num9 = 200.0;
			}
			Dictionary<string, (List<double>, double, double, double, double, double, double, double)> dictionary = new Dictionary<string, (List<double>, double, double, double, double, double, double, double)>();
			foreach (double L3dZ6xgQhuA in uGUHqWvXcLx(num7, num8, num9))
			{
				foreach (var item3 in S2fHqBs80YE(L3dZ6xgQhuA, num5, num6, bool_28: true, slabDetailingSlab_3, bool_29: true))
				{
					double num10 = slabDetailingSlab_3.XWYn8u0PXEB(bool_12: true);
					double num11 = slabDetailingSlab_3.Gkqn81m2wdY(bool_12: true);
					double num12 = item3.Item1 + num10;
					double num13 = item3.Item2 - num11;
					double num14 = JTSHqZXPbQW(slabDetailingSlab_3, item3.Item1, bool_28: true, L3dZ6xgQhuA, L3dZ6xgQhuA, bool_29: true);
					double num15 = JTSHqZXPbQW(slabDetailingSlab_3, item3.Item2, bool_28: true, L3dZ6xgQhuA, L3dZ6xgQhuA, bool_29: false);
					if (!(num14 <= 0.0))
					{
						num12 = item3.Item1 - (num14 - num10);
					}
					if (!(num15 <= 0.0))
					{
						num13 = item3.Item2 + (num15 - num11);
					}
					if (num13 <= num12 || mTCHgLQYSwc(slabDetailingSlab_3, SlabRebarLayer.Top, bool_28: true, L3dZ6xgQhuA, num12, num13))
					{
						continue;
					}
					double num16 = ((slabRebarSetItem3.HookLength <= 0.0) ? slabDetailingSlab_3.BendLengthB : slabRebarSetItem3.HookLength);
					double num17 = ((slabRebarSetItem3.HookLength <= 0.0) ? slabDetailingSlab_3.BendLengthB : slabRebarSetItem3.HookLength);
					if (!(slabRebarSetItem3.HookLength > 0.0))
					{
						if (num14 > 0.0 || Math.Abs(num12 - num) < 100.0)
						{
							num16 = slabDetailingSlab_3.BendLengthA;
						}
						if (!(num15 <= 0.0) || Math.Abs(num13 - num2) < 100.0)
						{
							num17 = slabDetailingSlab_3.BendLengthA;
						}
					}
					double c4FZ6jMAhr7 = (num12 + num13) / 2.0;
					List<SlabPanel> list2 = slabDetailingSlab_3.Panels.Where((SlabPanel p) => SlabGeometryHelper.mLLnF6i8R1h(c4FZ6jMAhr7, L3dZ6xgQhuA, p.BoundaryVertices)).ToList();
					SlabPanel slabPanel2 = list2.OrderByDescending((SlabPanel p) => p.IsSunken).FirstOrDefault();
					if (slabPanel2 == null && list2.Count > 0)
					{
						slabPanel2 = list2[0];
					}
					double num18 = slabPanel2?.ElevationTop.UkxndTOb2wG() ?? basePoint.Z;
					double double_3 = slabPanel2?.ElevationTop ?? 0.0;
					double num19 = ((num14 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item3.Item1, L3dZ6xgQhuA, bool_28: true, double_3, bool_29: true) : 0.0);
					double num20 = ((num15 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item3.Item2, L3dZ6xgQhuA, bool_28: true, double_3, bool_29: true) : 0.0);
					string value = JxVHg8WvdwS(slabDetailingSlab_3, num12, num13, L3dZ6xgQhuA, bool_28: true, bool_29: true);
					string key = $"{num12:F1}_{num13:F1}_{num16:F1}_{num17:F1}_{num18:F4}_{num19:F0}_{num20:F0}_{value}";
					if (!dictionary.ContainsKey(key) || Math.Abs(L3dZ6xgQhuA - dictionary[key].Item1.Last() - num9) >= 1.0)
					{
						if (dictionary.ContainsKey(key))
						{
							(List<double>, double, double, double, double, double, double, double) tuple2 = dictionary[key];
							XYZ xyz_ = new XYZ(basePoint.X, basePoint.Y, tuple2.Item6);
							QBeHae6e7Wo(element_1, xyz_, rebarBarType_, tuple2.Item2, tuple2.Item3, tuple2.Item1, bool_28: true, double_2, double_, num9, slabDetailingSlab_3, tuple2.Item4, tuple2.Item5, item, CurrentInfoSettings.TagTopX, rebarHookType);
							dictionary.Remove(key);
						}
						dictionary[key] = (new List<double> { L3dZ6xgQhuA }, num12, num13, num16, num17, num18, num19, num20);
					}
					else
					{
						dictionary[key].Item1.Add(L3dZ6xgQhuA);
					}
				}
				foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double)> item4 in dictionary.Where((KeyValuePair<string, (List<double> Ys, double Start, double End, double HookStart, double HookEnd, double PanelTopZ, double ElevDiffStart, double ElevDiffEnd)> kvp) => kvp.Value.Ys.Last() < L3dZ6xgQhuA - 0.1).ToList())
				{
					(List<double>, double, double, double, double, double, double, double) value2 = item4.Value;
					XYZ xyz_2 = new XYZ(basePoint.X, basePoint.Y, value2.Item6);
					QBeHae6e7Wo(element_1, xyz_2, rebarBarType_, value2.Item2, value2.Item3, value2.Item1, bool_28: true, double_2, double_, num9, slabDetailingSlab_3, value2.Item4, value2.Item5, item, CurrentInfoSettings.TagTopX, rebarHookType);
					dictionary.Remove(item4.Key);
				}
			}
			foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double)> item5 in dictionary)
			{
				(List<double>, double, double, double, double, double, double, double) value3 = item5.Value;
				XYZ xyz_3 = new XYZ(basePoint.X, basePoint.Y, value3.Item6);
				QBeHae6e7Wo(element_1, xyz_3, rebarBarType_, value3.Item2, value3.Item3, value3.Item1, bool_28: true, double_2, double_, num9, slabDetailingSlab_3, value3.Item4, value3.Item5, item, CurrentInfoSettings.TagTopX, rebarHookType);
			}
		}
		SlabRebarSetItem slabRebarSetItem4 = slabRebarSetItem2;
		if (slabRebarSetItem4 != null)
		{
			RebarBarType rebarBarType_2 = vw8Hgq8c1mQ(slabRebarSetItem4.Diameter);
			double num21 = slabRebarSetItem4.Spacing;
			if (!(num21 > 1.0))
			{
				num21 = 200.0;
			}
			Dictionary<string, (List<double>, double, double, double, double, double, double, double)> dictionary2 = new Dictionary<string, (List<double>, double, double, double, double, double, double, double)>();
			foreach (double x in uGUHqWvXcLx(num5, num6, num21))
			{
				foreach (var item6 in S2fHqBs80YE(x, num7, num8, bool_28: false, slabDetailingSlab_3, bool_29: true))
				{
					double num22 = slabDetailingSlab_3.XWYn8u0PXEB(bool_12: false);
					double num23 = slabDetailingSlab_3.Gkqn81m2wdY(bool_12: false);
					double num24 = item6.Item1 + num22;
					double num25 = item6.Item2 - num23;
					double num26 = JTSHqZXPbQW(slabDetailingSlab_3, item6.Item1, bool_28: false, x, x, bool_29: true);
					double num27 = JTSHqZXPbQW(slabDetailingSlab_3, item6.Item2, bool_28: false, x, x, bool_29: false);
					if (!(num26 <= 0.0))
					{
						num24 = item6.Item1 - (num26 - num22);
					}
					if (!(num27 <= 0.0))
					{
						num25 = item6.Item2 + (num27 - num23);
					}
					if (num25 <= num24 || mTCHgLQYSwc(slabDetailingSlab_3, SlabRebarLayer.Top, bool_28: false, x, num24, num25))
					{
						continue;
					}
					double num28 = ((slabRebarSetItem4.HookLength <= 0.0) ? slabDetailingSlab_3.BendLengthB : slabRebarSetItem4.HookLength);
					double num29 = ((slabRebarSetItem4.HookLength <= 0.0) ? slabDetailingSlab_3.BendLengthB : slabRebarSetItem4.HookLength);
					if (!(slabRebarSetItem4.HookLength > 0.0))
					{
						if (!(num26 <= 0.0) || !(Math.Abs(num24 - num3) >= 100.0))
						{
							num28 = slabDetailingSlab_3.BendLengthA;
						}
						if (!(num27 <= 0.0) || Math.Abs(num25 - num4) < 100.0)
						{
							num29 = slabDetailingSlab_3.BendLengthA;
						}
					}
					double O4FZ63JrfEI = (num24 + num25) / 2.0;
					List<SlabPanel> list3 = slabDetailingSlab_3.Panels.Where((SlabPanel p) => SlabGeometryHelper.mLLnF6i8R1h(x, O4FZ63JrfEI, p.BoundaryVertices)).ToList();
					SlabPanel slabPanel3 = list3.OrderByDescending((SlabPanel p) => p.IsSunken).FirstOrDefault();
					if (slabPanel3 == null && list3.Count > 0)
					{
						slabPanel3 = list3[0];
					}
					double num30 = slabPanel3?.ElevationTop.UkxndTOb2wG() ?? basePoint.Z;
					double double_4 = slabPanel3?.ElevationTop ?? 0.0;
					double num31 = ((num26 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item6.Item1, x, bool_28: false, double_4, bool_29: true) : 0.0);
					double num32 = ((num27 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item6.Item2, x, bool_28: false, double_4, bool_29: true) : 0.0);
					string value4 = JxVHg8WvdwS(slabDetailingSlab_3, num24, num25, x, bool_28: false, bool_29: true);
					string key2 = $"{num24:F1}_{num25:F1}_{num28:F1}_{num29:F1}_{num30:F4}_{num31:F0}_{num32:F0}_{value4}";
					if (!dictionary2.ContainsKey(key2) || !(Math.Abs(x - dictionary2[key2].Item1.Last() - num21) < 1.0))
					{
						if (dictionary2.ContainsKey(key2))
						{
							(List<double>, double, double, double, double, double, double, double) tuple3 = dictionary2[key2];
							XYZ xyz_4 = new XYZ(basePoint.X, basePoint.Y, tuple3.Item6);
							QBeHae6e7Wo(element_1, xyz_4, rebarBarType_2, tuple3.Item2, tuple3.Item3, tuple3.Item1, bool_28: false, double_2, double_, num21, slabDetailingSlab_3, tuple3.Item4, tuple3.Item5, item2, CurrentInfoSettings.TagTopY, rebarHookType);
							dictionary2.Remove(key2);
						}
						dictionary2[key2] = (new List<double> { x }, num24, num25, num28, num29, num30, num31, num32);
					}
					else
					{
						dictionary2[key2].Item1.Add(x);
					}
				}
				foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double)> item7 in dictionary2.Where((KeyValuePair<string, (List<double> Xs, double Start, double End, double HookStart, double HookEnd, double PanelTopZ, double ElevDiffStart, double ElevDiffEnd)> kvp) => kvp.Value.Xs.Last() < x - 0.1).ToList())
				{
					(List<double>, double, double, double, double, double, double, double) value5 = item7.Value;
					XYZ xyz_5 = new XYZ(basePoint.X, basePoint.Y, value5.Item6);
					QBeHae6e7Wo(element_1, xyz_5, rebarBarType_2, value5.Item2, value5.Item3, value5.Item1, bool_28: false, double_2, double_, num21, slabDetailingSlab_3, value5.Item4, value5.Item5, item2, CurrentInfoSettings.TagTopY, rebarHookType);
					dictionary2.Remove(item7.Key);
				}
			}
			foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double)> item8 in dictionary2)
			{
				(List<double>, double, double, double, double, double, double, double) value6 = item8.Value;
				XYZ xyz_6 = new XYZ(basePoint.X, basePoint.Y, value6.Item6);
				QBeHae6e7Wo(element_1, xyz_6, rebarBarType_2, value6.Item2, value6.Item3, value6.Item1, bool_28: false, double_2, double_, num21, slabDetailingSlab_3, value6.Item4, value6.Item5, item2, CurrentInfoSettings.TagTopY, rebarHookType);
			}
		}
		LogHelper.Log("CreateTopLayerRebar Finished for " + slabDetailingSlab_3.LevelName + ".");
	}

	private void lnyHg6xD4CH(SlabDetailingSlab slabDetailingSlab_3, Element element_1)
	{
		LogHelper.Log("CreateBottomRebar Started for " + slabDetailingSlab_3.LevelName + ".");
		LogHelper.Log($"  DEBUG: BoundaryVertices.Count={slabDetailingSlab_3.BoundaryVertices?.Count ?? 0}, BoundaryLoops.Count={slabDetailingSlab_3.BoundaryLoops?.Count ?? 0}, Panels.Count={slabDetailingSlab_3.Panels?.Count ?? 0}");
		if (slabDetailingSlab_3.BoundaryVertices.Count != 0)
		{
			double double_ = slabDetailingSlab_3.EffectiveCoverBottom.UkxndTOb2wG();
			XYZ basePoint = slabDetailingSlab_3.BasePoint;
			List<(double, double)> list = slabDetailingSlab_3.BoundaryLoops.SelectMany((List<(double X, double Y)> l) => l).ToList();
			list.AddRange(slabDetailingSlab_3.Panels.SelectMany((SlabPanel p) => p.BoundaryVertices));
			LogHelper.Log($"  DEBUG: allVerts.Count={list.Count} (BoundaryLoops={slabDetailingSlab_3.BoundaryLoops.Sum((List<(double X, double Y)> l) => l.Count)}, Panels={slabDetailingSlab_3.Panels.Sum((SlabPanel p) => p.BoundaryVertices.Count)})");
			if (list.Count != 0)
			{
				double num = list.Min(((double X, double Y) v) => v.X);
				double num2 = list.Max(((double X, double Y) v) => v.X);
				double num3 = list.Min(((double X, double Y) v) => v.Y);
				double num4 = list.Max(((double X, double Y) v) => v.Y);
				double num5 = slabDetailingSlab_3.Thickness.UkxndTOb2wG();
				double double_2 = 0.0;
				double double_3 = 0.0;
				SlabRebarSetItem slabRebarSetItem = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Bottom && s.Direction == "X");
				SlabRebarSetItem slabRebarSetItem2 = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Bottom && s.Direction == "Y");
				LogHelper.Log($"[BOTTOM-HOOK] enabled={slabDetailingSlab_3.IsCreateBottomHook}, type='{slabDetailingSlab_3.BottomHookType}', X={slabRebarSetItem?.HookLength ?? 0.0:F0}mm, Y={slabRebarSetItem2?.HookLength ?? 0.0:F0}mm");
				if (!slabDetailingSlab_3.IsInvertBottom)
				{
					if (slabRebarSetItem != null)
					{
						double_3 = vw8Hgq8c1mQ(slabRebarSetItem.Diameter).XyyndMBU1Rg();
					}
				}
				else if (slabRebarSetItem2 != null)
				{
					double_2 = vw8Hgq8c1mQ(slabRebarSetItem2.Diameter).XyyndMBU1Rg();
				}
				SlabRebarSetItem slabRebarSetItem3 = slabRebarSetItem;
				if (slabRebarSetItem3 != null)
				{
					RebarBarType rebarBarType_ = vw8Hgq8c1mQ(slabRebarSetItem3.Diameter);
					double num6 = slabRebarSetItem3.Spacing;
					if (num6 <= 1.0)
					{
						num6 = 200.0;
					}
					Dictionary<string, (List<double>, double, double, double, double, double, double, double, double)> dictionary = new Dictionary<string, (List<double>, double, double, double, double, double, double, double, double)>();
					RebarHookType rebarHookType_ = ((!slabDetailingSlab_3.IsCreateBottomHook) ? null : sSCHgg5KZZG(slabDetailingSlab_3.BottomHookType));
					foreach (double u25Z6RJHXtH in uGUHqWvXcLx(num3, num4, num6))
					{
						foreach (var item in S2fHqBs80YE(u25Z6RJHXtH, num, num2, bool_28: true, slabDetailingSlab_3, bool_29: true))
						{
							double num7 = slabDetailingSlab_3.XWYn8u0PXEB(bool_12: true);
							double num8 = slabDetailingSlab_3.Gkqn81m2wdY(bool_12: true);
							double num9 = item.Item1 + num7;
							double num10 = item.Item2 - num8;
							double num11 = JTSHqZXPbQW(slabDetailingSlab_3, item.Item1, bool_28: true, u25Z6RJHXtH, u25Z6RJHXtH, bool_29: true);
							double num12 = JTSHqZXPbQW(slabDetailingSlab_3, item.Item2, bool_28: true, u25Z6RJHXtH, u25Z6RJHXtH, bool_29: false);
							if (!(num11 <= 0.0))
							{
								num9 = item.Item1 - (num11 - num7);
							}
							if (!(num12 <= 0.0))
							{
								num10 = item.Item2 + (num12 - num8);
							}
							if (num10 <= num9 || mTCHgLQYSwc(slabDetailingSlab_3, SlabRebarLayer.Bottom, bool_28: true, u25Z6RJHXtH, num9, num10))
							{
								continue;
							}
							double hookLength = slabRebarSetItem3.HookLength;
							double hookLength2 = slabRebarSetItem3.HookLength;
							double double_4 = (num9 + num10) / 2.0;
							List<SlabPanel> list2 = c1tHg2GY00W(slabDetailingSlab_3, double_4, u25Z6RJHXtH);
							SlabPanel slabPanel2 = list2.OrderByDescending((SlabPanel p) => p.IsSunken).FirstOrDefault();
							if (slabPanel2 == null && list2.Count > 0)
							{
								slabPanel2 = list2[0];
							}
							double num13 = 0.0;
							if (slabPanel2 != null)
							{
								double num14 = RjpHgWT7BJB(slabPanel2, num9, u25Z6RJHXtH, bool_28: false).UkxndTOb2wG();
								double num15 = RjpHgWT7BJB(slabPanel2, num10, u25Z6RJHXtH, bool_28: false).UkxndTOb2wG();
								num13 = (num14 + num15) / 2.0;
							}
							double num16 = ((slabPanel2 == null) ? (0.0 - num5) : (num13 - basePoint.Z));
							double num17 = slabPanel2?.Thickness.UkxndTOb2wG() ?? num5;
							double double_5 = slabPanel2?.ElevationBottom ?? 0.0;
							double num18 = ((num11 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item.Item1, u25Z6RJHXtH, bool_28: true, double_5) : 0.0);
							double num19 = ((num12 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item.Item2, u25Z6RJHXtH, bool_28: true, double_5) : 0.0);
							string value = JxVHg8WvdwS(slabDetailingSlab_3, num9, num10, u25Z6RJHXtH, bool_28: true, bool_29: false);
							string key = $"{num9:F1}_{num10:F1}_{hookLength:F1}_{hookLength2:F1}_{num16:F4}_{num17:F1}_{num18:F0}_{num19:F0}_{value}";
							if (!dictionary.ContainsKey(key) || !(Math.Abs(u25Z6RJHXtH - dictionary[key].Item1.Last() - num6) < 1.0))
							{
								if (dictionary.ContainsKey(key))
								{
									(List<double>, double, double, double, double, double, double, double, double) tuple = dictionary[key];
									eX2HguoKOFy(element_1, basePoint, rebarBarType_, tuple.Item2, tuple.Item3, tuple.Item1, bool_28: true, tuple.Item7, double_, num6, slabDetailingSlab_3, rebarHookType_, tuple.Item4, tuple.Item5, double_2, tuple.Item6, CurrentInfoSettings.TagBottomX, tuple.Item8, tuple.Item9);
									dictionary.Remove(key);
								}
								dictionary[key] = (new List<double> { u25Z6RJHXtH }, num9, num10, hookLength, hookLength2, num16, num17, num18, num19);
							}
							else
							{
								dictionary[key].Item1.Add(u25Z6RJHXtH);
							}
						}
						foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double, double)> item2 in dictionary.Where((KeyValuePair<string, (List<double> Coords, double Start, double End, double HookStart, double HookEnd, double ZOff, double Thick, double ElevDiffStart, double ElevDiffEnd)> kvp) => kvp.Value.Coords.Last() < u25Z6RJHXtH - 0.1).ToList())
						{
							(List<double>, double, double, double, double, double, double, double, double) value2 = item2.Value;
							eX2HguoKOFy(element_1, basePoint, rebarBarType_, value2.Item2, value2.Item3, value2.Item1, bool_28: true, value2.Item7, double_, num6, slabDetailingSlab_3, rebarHookType_, value2.Item4, value2.Item5, double_2, value2.Item6, CurrentInfoSettings.TagBottomX, value2.Item8, value2.Item9);
							dictionary.Remove(item2.Key);
						}
					}
					foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double, double)> item3 in dictionary)
					{
						(List<double>, double, double, double, double, double, double, double, double) value3 = item3.Value;
						eX2HguoKOFy(element_1, basePoint, rebarBarType_, value3.Item2, value3.Item3, value3.Item1, bool_28: true, value3.Item7, double_, num6, slabDetailingSlab_3, rebarHookType_, value3.Item4, value3.Item5, double_2, value3.Item6, CurrentInfoSettings.TagBottomX, value3.Item8, value3.Item9);
					}
				}
				SlabRebarSetItem slabRebarSetItem4 = slabRebarSetItem2;
				if (slabRebarSetItem4 != null)
				{
					RebarBarType rebarBarType_2 = vw8Hgq8c1mQ(slabRebarSetItem4.Diameter);
					double num20 = slabRebarSetItem4.Spacing;
					if (num20 <= 1.0)
					{
						num20 = 200.0;
					}
					Dictionary<string, (List<double>, double, double, double, double, double, double, double, double)> dictionary2 = new Dictionary<string, (List<double>, double, double, double, double, double, double, double, double)>();
					RebarHookType rebarHookType_2 = ((!slabDetailingSlab_3.IsCreateBottomHook) ? null : sSCHgg5KZZG(slabDetailingSlab_3.BottomHookType));
					foreach (double x in uGUHqWvXcLx(num, num2, num20))
					{
						foreach (var item4 in S2fHqBs80YE(x, num3, num4, bool_28: false, slabDetailingSlab_3, bool_29: true))
						{
							double num21 = slabDetailingSlab_3.XWYn8u0PXEB(bool_12: false);
							double num22 = slabDetailingSlab_3.Gkqn81m2wdY(bool_12: false);
							double num23 = item4.Item1 + num21;
							double num24 = item4.Item2 - num22;
							double num25 = JTSHqZXPbQW(slabDetailingSlab_3, item4.Item1, bool_28: false, x, x, bool_29: true);
							double num26 = JTSHqZXPbQW(slabDetailingSlab_3, item4.Item2, bool_28: false, x, x, bool_29: false);
							if (!(num25 <= 0.0))
							{
								num23 = item4.Item1 - (num25 - num21);
							}
							if (!(num26 <= 0.0))
							{
								num24 = item4.Item2 + (num26 - num22);
							}
							if (num24 <= num23 || mTCHgLQYSwc(slabDetailingSlab_3, SlabRebarLayer.Bottom, bool_28: false, x, num23, num24))
							{
								continue;
							}
							double hookLength3 = slabRebarSetItem4.HookLength;
							double hookLength4 = slabRebarSetItem4.HookLength;
							double double_6 = (num23 + num24) / 2.0;
							List<SlabPanel> list3 = c1tHg2GY00W(slabDetailingSlab_3, x, double_6);
							SlabPanel slabPanel3 = list3.OrderByDescending((SlabPanel p) => p.IsSunken).FirstOrDefault();
							if (slabPanel3 == null && list3.Count > 0)
							{
								slabPanel3 = list3[0];
							}
							double num27 = 0.0;
							if (slabPanel3 != null)
							{
								double num28 = RjpHgWT7BJB(slabPanel3, x, num23, bool_28: false).UkxndTOb2wG();
								double num29 = RjpHgWT7BJB(slabPanel3, x, num24, bool_28: false).UkxndTOb2wG();
								num27 = (num28 + num29) / 2.0;
							}
							double num30 = ((slabPanel3 != null) ? (num27 - basePoint.Z) : (0.0 - num5));
							double num31 = slabPanel3?.Thickness.UkxndTOb2wG() ?? num5;
							double double_7 = slabPanel3?.ElevationBottom ?? 0.0;
							double num32 = ((num25 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item4.Item1, x, bool_28: false, double_7) : 0.0);
							double num33 = ((num26 <= 0.0) ? hDYHg0hs1xY(slabDetailingSlab_3, item4.Item2, x, bool_28: false, double_7) : 0.0);
							string value4 = JxVHg8WvdwS(slabDetailingSlab_3, num23, num24, x, bool_28: false, bool_29: false);
							string key2 = $"{num23:F1}_{num24:F1}_{hookLength3:F1}_{hookLength4:F1}_{num30:F4}_{num31:F1}_{num32:F0}_{num33:F0}_{value4}";
							if (!dictionary2.ContainsKey(key2) || !(Math.Abs(x - dictionary2[key2].Item1.Last() - num20) < 1.0))
							{
								if (dictionary2.ContainsKey(key2))
								{
									(List<double>, double, double, double, double, double, double, double, double) tuple2 = dictionary2[key2];
									eX2HguoKOFy(element_1, basePoint, rebarBarType_2, tuple2.Item2, tuple2.Item3, tuple2.Item1, bool_28: false, tuple2.Item7, double_, num20, slabDetailingSlab_3, rebarHookType_2, tuple2.Item4, tuple2.Item5, double_3, tuple2.Item6, CurrentInfoSettings.TagBottomY, tuple2.Item8, tuple2.Item9);
									dictionary2.Remove(key2);
								}
								dictionary2[key2] = (new List<double> { x }, num23, num24, hookLength3, hookLength4, num30, num31, num32, num33);
							}
							else
							{
								dictionary2[key2].Item1.Add(x);
							}
						}
						foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double, double)> item5 in dictionary2.Where((KeyValuePair<string, (List<double> Coords, double Start, double End, double HookStart, double HookEnd, double ZOff, double Thick, double ElevDiffStart, double ElevDiffEnd)> kvp) => kvp.Value.Coords.Last() < x - 0.1).ToList())
						{
							(List<double>, double, double, double, double, double, double, double, double) value5 = item5.Value;
							eX2HguoKOFy(element_1, basePoint, rebarBarType_2, value5.Item2, value5.Item3, value5.Item1, bool_28: false, value5.Item7, double_, num20, slabDetailingSlab_3, rebarHookType_2, value5.Item4, value5.Item5, double_3, value5.Item6, CurrentInfoSettings.TagBottomY, value5.Item8, value5.Item9);
							dictionary2.Remove(item5.Key);
						}
					}
					foreach (KeyValuePair<string, (List<double>, double, double, double, double, double, double, double, double)> item6 in dictionary2)
					{
						(List<double>, double, double, double, double, double, double, double, double) value6 = item6.Value;
						eX2HguoKOFy(element_1, basePoint, rebarBarType_2, value6.Item2, value6.Item3, value6.Item1, bool_28: false, value6.Item7, double_, num20, slabDetailingSlab_3, rebarHookType_2, value6.Item4, value6.Item5, double_3, value6.Item6, CurrentInfoSettings.TagBottomY, value6.Item8, value6.Item9);
					}
				}
				LogHelper.Log("CreateBottomRebar Finished for " + slabDetailingSlab_3.LevelName + ".");
			}
			else
			{
				LogHelper.Log("  -> ABORTED: allVerts is empty!");
			}
		}
		else
		{
			LogHelper.Log("  -> ABORTED: BoundaryVertices is empty!");
		}
	}

	private void hNAHgr0lLFF(SlabDetailingSlab slabDetailingSlab_3, Element element_1)
	{
		LogHelper.Log("CreateSpacerRebars Started for " + slabDetailingSlab_3.LevelName + ".");
		if (!slabDetailingSlab_3.IsCreateSpacer)
		{
			return;
		}
		double num = 10.0.UkxndTOb2wG();
		double num2 = 10.0.UkxndTOb2wG();
		double num3 = 10.0.UkxndTOb2wG();
		double num4 = 10.0.UkxndTOb2wG();
		SlabRebarSetItem slabRebarSetItem = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Bottom && s.Direction == "X");
		SlabRebarSetItem slabRebarSetItem2 = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Bottom && s.Direction == "Y");
		SlabRebarSetItem slabRebarSetItem3 = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "X");
		SlabRebarSetItem slabRebarSetItem4 = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "Y");
		if (slabRebarSetItem != null)
		{
			num = vw8Hgq8c1mQ(slabRebarSetItem.Diameter).XyyndMBU1Rg();
		}
		if (slabRebarSetItem2 != null)
		{
			num2 = vw8Hgq8c1mQ(slabRebarSetItem2.Diameter).XyyndMBU1Rg();
		}
		if (slabRebarSetItem3 != null)
		{
			num3 = vw8Hgq8c1mQ(slabRebarSetItem3.Diameter).XyyndMBU1Rg();
		}
		if (slabRebarSetItem4 != null)
		{
			num4 = vw8Hgq8c1mQ(slabRebarSetItem4.Diameter).XyyndMBU1Rg();
		}
		double num5 = slabDetailingSlab_3.Thickness.UkxndTOb2wG();
		double num6 = ((slabDetailingSlab_3.EffectiveCoverTop + slabDetailingSlab_3.EffectiveCoverBottom) / 2.0).UkxndTOb2wG();
		double num7 = 0.0 - num5 + num6 + num + num2;
		double num8 = 0.0 - num6 - num3 - num4;
		if (!(num8 > num7 + 0.05))
		{
			return;
		}
		RebarBarType rebarBarType_ = vw8Hgq8c1mQ(slabDetailingSlab_3.SpacerDiameter);
		double num9 = slabDetailingSlab_3.SpacerSpacingX;
		double num10 = slabDetailingSlab_3.SpacerSpacingY;
		if (!(num9 > 100.0))
		{
			num9 = 1000.0;
		}
		if (!(num10 > 100.0))
		{
			num10 = 1000.0;
		}
		foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
		{
			List<(double, double)> boundaryVertices = panel.BoundaryVertices;
			if (boundaryVertices.Count < 3)
			{
				continue;
			}
			double num11 = boundaryVertices.Min(((double X, double Y) v) => v.X);
			double num12 = boundaryVertices.Max(((double X, double Y) v) => v.X);
			double num13 = boundaryVertices.Min(((double X, double Y) v) => v.Y);
			double num14 = boundaryVertices.Max(((double X, double Y) v) => v.Y);
			double num15 = num12 - num11;
			double num16 = num14 - num13;
			if (num15 <= 200.0 || !(num16 > 200.0))
			{
				continue;
			}
			int num17 = (int)Math.Ceiling(num15 / num9);
			int num18 = (int)Math.Ceiling(num16 / num10);
			double num19 = num15 / (double)num17;
			double num20 = num16 / (double)num18;
			for (int num21 = 0; num21 < num17; num21++)
			{
				double double_ = num11 + num19 / 2.0 + (double)num21 * num19;
				for (int num22 = 0; num22 < num18; num22++)
				{
					double double_2 = num13 + num20 / 2.0 + (double)num22 * num20;
					if (!qrsHqTTCkbQ(double_, double_2, boundaryVertices))
					{
						continue;
					}
					bool flag = false;
					foreach (List<(double, double)> holeVertex in panel.HoleVertices)
					{
						if ((!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(holeVertex, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_, double_2, holeVertex))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
					bool flag2 = false;
					foreach (List<(double, double)> beamGeometry in slabDetailingSlab_3.BeamGeometries)
					{
						if (qrsHqTTCkbQ(double_, double_2, beamGeometry))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						N1GHgXVZOp4(element_1, slabDetailingSlab_3.BasePoint, rebarBarType_, double_, double_2, num7, num8, slabDetailingSlab_3.SpacerHookLength);
					}
				}
			}
		}
		LogHelper.Log("CreateSpacerRebars Finished for " + slabDetailingSlab_3.LevelName + ".");
	}

	private void N1GHgXVZOp4(Element element_1, XYZ xyz_0, RebarBarType rebarBarType_0, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		LogHelper.Log($"CreateCHookRebar at ({double_14:F0}, {double_15:F0})");
		double num = double_18.UkxndTOb2wG();
		double num2 = rebarBarType_0.lvsnd92g55W();
		if (!(num2 >= rebarBarType_0.XyyndMBU1Rg()))
		{
			num2 = rebarBarType_0.XyyndMBU1Rg() * 2.0;
		}
		double num3 = Math.Abs(double_17 - double_16);
		double num4 = num2 * 1.5;
		if (!(num3 >= num4) || num3 < 0.05)
		{
			LogHelper.Log($"Skipping C-Hook: Height insufficient. H={num3.swCnd3aqcXu():F0}mm < Min={num4.swCnd3aqcXu():F0}mm (based on BendDia={num2.swCnd3aqcXu():F0}mm)");
			return;
		}
		if (num >= 0.05)
		{
			XYZ xYZ = xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_15.UkxndTOb2wG(), double_16);
			XYZ xYZ2 = xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_15.UkxndTOb2wG(), double_17);
			XYZ endpoint = xYZ + new XYZ(num, 0.0, 0.0);
			XYZ endpoint2 = xYZ2 + new XYZ(num, 0.0, 0.0);
			List<Curve> ilist_ = new List<Curve>
			{
				Line.CreateBound(endpoint, xYZ),
				Line.CreateBound(xYZ, xYZ2),
				Line.CreateBound(xYZ2, endpoint2)
			};
			try
			{
				Rebar rebar = eylHgySALhq(null, rebarBarType_0, null, null, element_1, XYZ.BasisY, ilist_, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right);
				if (rebar != null)
				{
					wBuHEcfwYMd.Add(rebar);
					((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("Thép chống (C-Hook)");
				}
				return;
			}
			catch (Exception ex)
			{
				LogHelper.Log("CreateCHookRebar error: " + ex.Message);
				return;
			}
		}
		LogHelper.Log($"Skipping C-Hook: Leg too short ({num.swCnd3aqcXu():F0}mm)");
	}

	private double hDYHg0hs1xY(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, bool bool_28, double double_16, bool bool_29 = false)
	{
		double[] array = new double[5] { 0.0, -50.0, 50.0, -100.0, 100.0 };
		foreach (double num in array)
		{
			double double_17;
			double double_18;
			if (!bool_28)
			{
				double_17 = double_15;
				double_18 = double_14 + num;
			}
			else
			{
				double_17 = double_14 + num;
				double_18 = double_15;
			}
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_17, double_18, null, bool_29);
			if (slabPanel2 != null)
			{
				double num2 = ((!bool_29) ? slabPanel2.ElevationBottom : slabPanel2.ElevationTop);
				double num3 = Math.Abs(double_16 - num2);
				if (num3 > 0.5)
				{
					LogHelper.Log($"GetAdjacentPanelElevationDiff: Found diff={num3:F0}mm (current={double_16:F0}, adjacent={num2:F0}) at edge={double_14:F0}, offset={num:F0}");
					return num3;
				}
			}
		}
		return 0.0;
	}

	private List<SlabPanel> c1tHg2GY00W(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15)
	{
		double num = 1.0;
		List<SlabPanel> list = new List<SlabPanel>();
		for (int i = 0; i < slabDetailingSlab_3.Panels.Count; i++)
		{
			SlabPanel slabPanel2 = slabDetailingSlab_3.Panels[i];
			if (slabPanel2.BoundaryVertices == null || slabPanel2.BoundaryVertices.Count == 0)
			{
				continue;
			}
			if (wQFHEda1F6e != null && i < wQFHEda1F6e.Length)
			{
				ooASM5Zh91VkD0DYVSZ0 ooASM5Zh91VkD0DYVSZ1 = wQFHEda1F6e[i];
				if (double_14 < ooASM5Zh91VkD0DYVSZ1.F85ZhxbOhI5 - num || double_14 > ooASM5Zh91VkD0DYVSZ1.swsZhjBUoBc + num || double_15 < ooASM5Zh91VkD0DYVSZ1.uGqZhmxPngy - num || double_15 > ooASM5Zh91VkD0DYVSZ1.rK3ZhN6SNmF + num)
				{
					continue;
				}
			}
			list.Add(slabPanel2);
		}
		if (list.Count != 0)
		{
			List<SlabPanel> list2 = list.Where((SlabPanel p) => qrsHqTTCkbQ(double_14, double_15, p.BoundaryVertices) && !p.HoleVertices.Any((List<(double X, double Y)> h) => (!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(h, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_14, double_15, h))).ToList();
			if (list2.Count == 0)
			{
				double t = 2.0;
				list2 = list.Where((SlabPanel p) => (qrsHqTTCkbQ(double_14, double_15, p.BoundaryVertices) || qrsHqTTCkbQ(double_14 + t, double_15, p.BoundaryVertices) || qrsHqTTCkbQ(double_14 - t, double_15, p.BoundaryVertices) || qrsHqTTCkbQ(double_14, double_15 + t, p.BoundaryVertices) || qrsHqTTCkbQ(double_14, double_15 - t, p.BoundaryVertices)) && !p.HoleVertices.Any((List<(double X, double Y)> h) => (!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(h, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_14, double_15, h))).ToList();
			}
			if (list2.Count == 0)
			{
				list2 = slabDetailingSlab_3.Panels.Where((SlabPanel p) => qrsHqTTCkbQ(double_14, double_15, p.BoundaryVertices) && !p.HoleVertices.Any((List<(double X, double Y)> h) => (!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(h, slabDetailingSlab_3.SmallHoleThreshold)) && qrsHqTTCkbQ(double_14, double_15, h))).ToList();
			}
			if (list2.Any((SlabPanel p) => !p.IsCantileverRegion))
			{
				list2 = list2.Where((SlabPanel p) => !p.IsCantileverRegion).ToList();
			}
			return list2;
		}
		return list;
	}

	private (double, double, bool) GyOHgfBAF9M(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, bool bool_28, bool bool_29)
	{
		double num = 400.0;
		double num2 = 10.0;
		List<double> list = new List<double>();
		for (double num3 = double_14 - num; !(num3 > double_14 + num); num3 += num2)
		{
			double double_16 = ((!bool_28) ? double_15 : num3);
			double double_17 = ((!bool_28) ? num3 : double_15);
			List<SlabPanel> list2 = c1tHg2GY00W(slabDetailingSlab_3, double_16, double_17);
			if (list2.Count > 1)
			{
				double num4 = list2.Max((SlabPanel p) => bool_29 ? p.ElevationTop : p.ElevationBottom);
				double num5 = list2.Min((SlabPanel p) => bool_29 ? p.ElevationTop : p.ElevationBottom);
				if (num4 - num5 > 5.0)
				{
					list.Add(num3);
				}
			}
		}
		if (list.Count > 0)
		{
			double num6 = list.Min();
			double num7 = list.Max();
			double num8 = num7 - num6;
			if (num8 >= 50.0 && num8 <= 800.0)
			{
				return (num6, num7, true);
			}
		}
		return (double.NaN, double.NaN, false);
	}

	private (double, double, bool) sLPHgIXvgel(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, bool bool_28, bool bool_29)
	{
		(double, double, bool) result = GyOHgfBAF9M(slabDetailingSlab_3, double_14, double_15, bool_28, bool_29);
		if (!result.Item3)
		{
			foreach (List<List<(double, double)>> item in new List<List<List<(double, double)>>> { slabDetailingSlab_3.BeamGeometries, slabDetailingSlab_3.WallGeometries, slabDetailingSlab_3.ColumnGeometries })
			{
				if (item == null)
				{
					continue;
				}
				foreach (List<(double, double)> item2 in item)
				{
					if (item2 == null || item2.Count < 3)
					{
						continue;
					}
					List<double> list = p1SHqDNeKS0(item2, double_15, bool_28);
					if (list.Count < 2)
					{
						continue;
					}
					for (int i = 0; i < list.Count - 1; i++)
					{
						double num = list[i];
						double num2 = list[i + 1];
						if (double_14 < num - 20.0 || !(double_14 <= num2 + 20.0))
						{
							continue;
						}
						double num3 = num2 - num;
						if (num3 >= 100.0 && num3 <= 1200.0)
						{
							double num4 = (num + num2) / 2.0;
							double double_16 = ((!bool_28) ? double_15 : num4);
							double double_17 = ((!bool_28) ? num4 : double_15);
							if (SlabGeometryHelper.mLLnF6i8R1h(double_16, double_17, item2))
							{
								LogHelper.Log($"  GetOverlapOrSupportZoneAroundPoint - Found support zone: {num:F0} to {num2:F0} (width={num3:F0}mm)");
								return (num, num2, true);
							}
						}
					}
				}
			}
			return (double.NaN, double.NaN, false);
		}
		return result;
	}

	private Rebar eylHgySALhq(SlabDetailingSlab slabDetailingSlab_3, RebarBarType rebarBarType_0, RebarHookType rebarHookType_0, RebarHookType rebarHookType_1, Element element_1, XYZ xyz_0, IList<Curve> ilist_0, HTRebarHookOrientation htrebarHookOrientation_0, HTRebarHookOrientation htrebarHookOrientation_1)
	{
		SlabDetailingSlab slabDetailingSlab2 = slabDetailingSlab_3 ?? gJnH4iQhK5n;
		if (slabDetailingSlab2 != null && Math.Abs(slabDetailingSlab2.AxisAngle) > 1E-09 && slabDetailingSlab2.BasePoint != null)
		{
			Autodesk.Revit.DB.Transform eXoZ68n3jnE = slabDetailingSlab2.t96n85AHCRi();
			ilist_0 = ilist_0.Select((Curve curve) => curve.CreateTransformed(eXoZ68n3jnE)).ToList();
			xyz_0 = eXoZ68n3jnE.OfVector(xyz_0).Normalize();
		}
		return RebarApiCompat.CreateFromCurves(FqpHKu1FGtU, RebarStyle.Standard, rebarBarType_0, rebarHookType_0, rebarHookType_1, element_1, xyz_0, ilist_0, htrebarHookOrientation_0, htrebarHookOrientation_1, useExistingShapeIfPossible: true, createNewShape: true);
	}

	private SlabPanel JFyHgS9DYPg(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, double? nullable_0 = null, bool bool_28 = false)
	{
		List<SlabPanel> list = c1tHg2GY00W(slabDetailingSlab_3, double_14, double_15);
		if (list.Count > 1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(46, 3, stringBuilder2);
			handler.AppendLiteral("PixelProbe at (");
			handler.AppendFormatted(double_14, "F0");
			handler.AppendLiteral(", ");
			handler.AppendFormatted(double_15, "F0");
			handler.AppendLiteral("): Found ");
			handler.AppendFormatted(list.Count);
			handler.AppendLiteral(" overlapping panels:");
			stringBuilder3.AppendLine(ref handler);
			foreach (SlabPanel item in list)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 5, stringBuilder2);
				handler.AppendLiteral(" - ");
				handler.AppendFormatted(item.Mark);
				handler.AppendLiteral(": IsSunken=");
				handler.AppendFormatted(item.IsSunken);
				handler.AppendLiteral(", BaseElev=");
				handler.AppendFormatted(item.BaseElevation, "F2");
				handler.AppendLiteral(", ElevTop=");
				handler.AppendFormatted(item.ElevationTop, "F0");
				handler.AppendLiteral(", ElevBot=");
				handler.AppendFormatted(item.ElevationBottom, "F0");
				stringBuilder4.AppendLine(ref handler);
			}
			LogHelper.Log(stringBuilder.ToString());
		}
		if (list.Count != 0)
		{
			if (list.Count != 1)
			{
				if (!nullable_0.HasValue)
				{
					if (list.Count <= 1)
					{
						if (!list.Any((SlabPanel p) => p.IsSunken))
						{
							SlabPanel slabPanel2 = list.OrderBy((SlabPanel p) => p.BaseElevation).First();
							LogHelper.Log("  -> Selected " + slabPanel2.Mark + " (Lowest Elev Priority)");
							return slabPanel2;
						}
						SlabPanel slabPanel3 = (from p in list
							orderby p.IsSunken descending, p.BaseElevation
							select p).First();
						LogHelper.Log("  -> Selected " + slabPanel3.Mark + " (Sunken Priority)");
						return slabPanel3;
					}
					SlabPanel slabPanel4 = null;
					slabPanel4 = (bool_28 ? list.OrderByDescending((SlabPanel p) => p.ElevationTop).First() : list.OrderByDescending((SlabPanel p) => p.ElevationBottom).First());
					LogHelper.Log($"  -> Selected {slabPanel4.Mark} (Overlap Priority, isTop={bool_28}): Elev={((!bool_28) ? slabPanel4.ElevationBottom : slabPanel4.ElevationTop)}mm");
					return slabPanel4;
				}
				SlabPanel slabPanel5 = list.OrderBy((SlabPanel p) => Math.Abs(((!bool_28) ? p.ElevationBottom.UkxndTOb2wG() : p.ElevationTop.UkxndTOb2wG()) - nullable_0.Value)).First();
				LogHelper.Log($"  -> Selected {slabPanel5.Mark} (ReferenceZ Priority, Target={nullable_0.Value:F2}, Diff={Math.Abs(((!bool_28) ? slabPanel5.ElevationBottom.UkxndTOb2wG() : slabPanel5.ElevationTop.UkxndTOb2wG()) - nullable_0.Value):F2})");
				return slabPanel5;
			}
			return list[0];
		}
		return null;
	}

	private double RjpHgWT7BJB(SlabPanel slabPanel_0, double double_14, double double_15, bool bool_28)
	{
		if (slabPanel_0 != null)
		{
			if (slabPanel_0.SlopeNormal != null && Math.Abs(slabPanel_0.SlopeNormal.Z) <= 0.999)
			{
				double num = double_14.UkxndTOb2wG();
				double num2 = double_15.UkxndTOb2wG();
				double x = slabPanel_0.SlopeOrigin.X;
				double y = slabPanel_0.SlopeOrigin.Y;
				double z = slabPanel_0.SlopeOrigin.Z;
				double x2 = slabPanel_0.SlopeNormal.X;
				double y2 = slabPanel_0.SlopeNormal.Y;
				double z2 = slabPanel_0.SlopeNormal.Z;
				if (Math.Abs(z2) >= 0.001)
				{
					double num3 = (z - (x2 * (num - x) + y2 * (num2 - y)) / z2).swCnd3aqcXu();
					if (!bool_28)
					{
						double num4 = slabPanel_0.Thickness / Math.Abs(z2);
						num3 -= num4;
					}
					return num3;
				}
				if (!bool_28)
				{
					return slabPanel_0.ElevationBottom;
				}
				return slabPanel_0.ElevationTop;
			}
			if (!bool_28)
			{
				return slabPanel_0.ElevationBottom;
			}
			return slabPanel_0.ElevationTop;
		}
		return 0.0;
	}

	private string JxVHg8WvdwS(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, double double_16, bool bool_28, bool bool_29)
	{
		List<(double, double, bool)> list = BdgHg5gTZ1v(slabDetailingSlab_3, double_14, double_15, double_16, bool_28, bool_29);
		if (list.Count != 0)
		{
			return string.Join("|", list.Select(((double Coord, double ElevDiffMm, bool IsDropping) t) => $"{t.Coord:F0}_{t.ElevDiffMm:F0}_{t.IsDropping}"));
		}
		return "";
	}

	private List<(double, double, bool)> BdgHg5gTZ1v(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, double double_16, bool bool_28, bool bool_29 = false)
	{
		List<(double, double, bool)> list = new List<(double, double, bool)>();
		double num = 50.0;
		double num2 = double.NaN;
		double num3 = double_14;
		for (double num4 = double_14; num4 <= double_15 + 0.1; num4 += num)
		{
			double double_17 = ((!bool_28) ? double_16 : num4);
			double double_18 = ((!bool_28) ? num4 : double_16);
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_17, double_18, null, bool_29);
			if (slabPanel2 != null)
			{
				double num5 = ((!bool_29) ? slabPanel2.ElevationBottom : slabPanel2.ElevationTop);
				if (!double.IsNaN(num2) && Math.Abs(num5 - num2) > 0.5)
				{
					double item = Math.Abs(num5 - num2);
					bool item2 = num5 < num2;
					double item3 = (num3 + num4) / 2.0;
					list.Add((item3, item, item2));
				}
				num2 = num5;
				num3 = num4;
			}
		}
		return list;
	}

	private void eX2HguoKOFy(Element element_1, XYZ xyz_0, RebarBarType rebarBarType_0, double double_14, double double_15, List<double> list_9, bool bool_28, double double_16, double double_17, double double_18, SlabDetailingSlab slabDetailingSlab_3, RebarHookType rebarHookType_0 = null, double double_19 = 0.0, double double_20 = 0.0, double double_21 = 0.0, double double_22 = 0.0, string string_2 = "", double double_23 = 0.0, double double_24 = 0.0)
	{
		if (list_9.Count == 0)
		{
			return;
		}
		double num = list_9.Min();
		double num2 = list_9.Max();
		double num3 = (num + num2) / 2.0;
		List<(double, double, bool)> list = BdgHg5gTZ1v(slabDetailingSlab_3, double_14, double_15, num3, bool_28);
		if (LogHelper.IsEnabled)
		{
			LogHelper.Log($"[SETGROUP] {string_2} isX={bool_28} coord={num3:F0} span=[{double_14:F0},{double_15:F0}] len={double_15 - double_14:F0} transitions={list.Count}" + ((list.Count <= 0) ? "" : (" -> chuyen sang bo dung TRANSITION: " + string.Join(", ", list.Select(((double Coord, double ElevDiffMm, bool IsDropping) t) => $"@{t.Coord:F0}(d{t.ElevDiffMm:F0})")))));
		}
		if (list.Count <= 0)
		{
			double num4 = rebarBarType_0.XyyndMBU1Rg() / 2.0;
			double double_25 = ((!bool_28) ? num3 : ((double_14 + double_15) / 2.0));
			double double_26 = ((!bool_28) ? ((double_14 + double_15) / 2.0) : num3);
			double double_27 = ((!bool_28) ? num3 : double_14);
			double double_28 = ((!bool_28) ? double_14 : num3);
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_27, double_28, xyz_0.Z);
			if (slabPanel2 == null)
			{
				slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_25, double_26, xyz_0.Z);
			}
			double num5 = 0.0;
			if (slabPanel2 == null)
			{
				num5 = double_17 + num4 + double_21 + double_22;
				LogHelper.Log($"  WARNING: StartPanel not found. Using fallback relative Z. panelZOffset={double_22.swCnd3aqcXu():F1}mm -> currentZ={num5.swCnd3aqcXu():F1}mm");
			}
			else
			{
				double num6 = RjpHgWT7BJB(slabPanel2, double_27, double_28, bool_28: false).UkxndTOb2wG() + double_17 + num4 + double_21;
				num5 = num6 - xyz_0.Z;
				LogHelper.Log($"  StartPanel: {slabPanel2.Mark} (IsTop=False). AbsZ={num6.swCnd3aqcXu():F1}mm, currentZ={num5.swCnd3aqcXu():F1}mm");
			}
			XYZ xYZ;
			XYZ xYZ2;
			XYZ xyz_1;
			if (!bool_28)
			{
				xYZ = new XYZ(xyz_0.X + num.UkxndTOb2wG(), xyz_0.Y + double_14.UkxndTOb2wG(), xyz_0.Z + num5);
				xYZ2 = new XYZ(xyz_0.X + num.UkxndTOb2wG(), xyz_0.Y + double_15.UkxndTOb2wG(), xyz_0.Z + num5);
				xyz_1 = XYZ.BasisX;
			}
			else
			{
				xYZ = new XYZ(xyz_0.X + double_14.UkxndTOb2wG(), xyz_0.Y + num.UkxndTOb2wG(), xyz_0.Z + num5);
				xYZ2 = new XYZ(xyz_0.X + double_15.UkxndTOb2wG(), xyz_0.Y + num.UkxndTOb2wG(), xyz_0.Z + num5);
				xyz_1 = XYZ.BasisY;
			}
			double num7 = double_19 - num4.swCnd3aqcXu();
			double num8 = double_20 - num4.swCnd3aqcXu();
			if (!(num7 >= 0.05))
			{
				num7 = 0.0;
			}
			if (!(num8 >= 0.05))
			{
				num8 = 0.0;
			}
			List<Curve> list2 = new List<Curve>();
			if (!(num7 <= 0.0))
			{
				list2.Add(Line.CreateBound(xYZ + XYZ.BasisZ * num7.UkxndTOb2wG(), xYZ));
			}
			list2.Add(Line.CreateBound(xYZ, xYZ2));
			if (!(num8 <= 0.0))
			{
				list2.Add(Line.CreateBound(xYZ2, xYZ2 + XYZ.BasisZ * num8.UkxndTOb2wG()));
			}
			if (list2.Count != 0 && !list2.Any((Curve c) => c.Length < 0.005))
			{
				try
				{
					Rebar rebar = ((list2.Count > 1) ? eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, null, null, element_1, xyz_1, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left) : eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, rebarHookType_0, rebarHookType_0, element_1, xyz_1, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left));
					if (rebar != null)
					{
						wBuHEcfwYMd.Add(rebar);
						if (!string.IsNullOrEmpty(string_2))
						{
							((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
						}
						if (LogHelper.IsEnabled)
						{
							try
							{
								IList<Curve> centerlineCurves = rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
								if (centerlineCurves != null && centerlineCurves.Count > 0)
								{
									double num9 = double.MaxValue;
									double num10 = double.MinValue;
									foreach (Curve item in centerlineCurves)
									{
										XYZ[] array = new XYZ[2]
										{
											item.GetEndPoint(0),
											item.GetEndPoint(1)
										};
										foreach (XYZ xYZ3 in array)
										{
											double num12 = ((!bool_28) ? xYZ3.Y : xYZ3.X).swCnd3aqcXu() - ((!bool_28) ? xyz_0.Y : xyz_0.X).swCnd3aqcXu();
											if (!(num12 >= num9))
											{
												num9 = num12;
											}
											if (!(num12 <= num10))
											{
												num10 = num12;
											}
										}
									}
									LogHelper.Log($"[BUILT-BAR] {string_2} isX={bool_28} coord={num:F0} yeu_cau=[{double_14:F0},{double_15:F0}] thuc_te=[{num9:F0},{num10:F0}]");
								}
							}
							catch (Exception ex)
							{
								LogHelper.Log("[BUILT-BAR] doc hinh hoc that bai: " + ex.Message);
							}
						}
						if (list_9.Count > 1)
						{
							rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(double_18.UkxndTOb2wG(), (num2 - num).UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
					}
					return;
				}
				catch (Exception ex2)
				{
					LogHelper.Log("CreateBottomSetGroup error: " + ex2.Message);
					return;
				}
			}
			LogHelper.Log("Skipping bottom rebar set: invalid curves");
		}
		else
		{
			t0MHgOnaCLx(element_1, xyz_0, rebarBarType_0, double_14, double_15, num, num2, bool_28, double_16, double_17, slabDetailingSlab_3, double_18, rebarHookType_0, double_19, double_20, double_21, double_22, string_2);
		}
	}

	private void GHjHg1eHhc5(Element element_1, XYZ xyz_0, RebarBarType rebarBarType_0, double double_14, double double_15, double double_16, bool bool_28, double double_17, double double_18, SlabDetailingSlab slabDetailingSlab_3, RebarHookType rebarHookType_0 = null, double double_19 = 0.0, double double_20 = 0.0, double double_21 = 0.0, string string_2 = "", double double_22 = 0.0, double double_23 = 0.0, bool bool_29 = false)
	{
		LogHelper.Log($"CreateSingleRebarElement - {string_2} at coord {double_16:F0}. isTop={bool_29}");
		double num = rebarBarType_0.XyyndMBU1Rg() / 2.0;
		double double_24 = (bool_28 ? double_14 : double_16);
		double double_25 = (bool_28 ? double_16 : double_14);
		double double_26 = ((!bool_28) ? double_16 : double_15);
		double double_27 = ((!bool_28) ? double_15 : double_16);
		_ = XYZ.BasisZ;
		double z;
		double z2;
		if (slabDetailingSlab_3 != null)
		{
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_24, double_25);
			SlabPanel slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_26, double_27);
			_ = slabPanel2?.SlopeNormal;
			double double_28;
			if (slabPanel2 != null)
			{
				double_28 = RjpHgWT7BJB(slabPanel2, double_24, double_25, bool_29);
			}
			else
			{
				double_28 = (bool_29 ? (slabDetailingSlab_3.Panels.FirstOrDefault()?.ElevationTop ?? 0.0) : (slabDetailingSlab_3.Panels.FirstOrDefault()?.ElevationBottom ?? 0.0));
			}
			double double_29;
			if (slabPanel3 != null)
			{
				double_29 = RjpHgWT7BJB(slabPanel3, double_26, double_27, bool_29);
			}
			else
			{
				double_29 = ((!bool_29) ? (slabDetailingSlab_3.Panels.FirstOrDefault()?.ElevationBottom ?? 0.0) : (slabDetailingSlab_3.Panels.FirstOrDefault()?.ElevationTop ?? 0.0));
			}
			if (!bool_29)
			{
				z = double_28.UkxndTOb2wG() + double_18 + num + double_21;
				z2 = double_29.UkxndTOb2wG() + double_18 + num + double_21;
			}
			else
			{
				z = double_28.UkxndTOb2wG() - double_18 - num - double_21;
				z2 = double_29.UkxndTOb2wG() - double_18 - num - double_21;
			}
		}
		else
		{
			double num2 = (bool_29 ? (0.0 - double_18 - num - double_21) : (double_18 + num + double_21));
			z = xyz_0.Z + num2;
			z2 = xyz_0.Z + num2;
		}
		XYZ xYZ;
		XYZ xYZ2;
		XYZ xyz_1;
		if (!bool_28)
		{
			xYZ = new XYZ(xyz_0.X + double_16.UkxndTOb2wG(), xyz_0.Y + double_14.UkxndTOb2wG(), z);
			xYZ2 = new XYZ(xyz_0.X + double_16.UkxndTOb2wG(), xyz_0.Y + double_15.UkxndTOb2wG(), z2);
			xyz_1 = XYZ.BasisX;
		}
		else
		{
			xYZ = new XYZ(xyz_0.X + double_14.UkxndTOb2wG(), xyz_0.Y + double_16.UkxndTOb2wG(), z);
			xYZ2 = new XYZ(xyz_0.X + double_15.UkxndTOb2wG(), xyz_0.Y + double_16.UkxndTOb2wG(), z2);
			xyz_1 = (bool_29 ? XYZ.BasisY : XYZ.BasisY);
		}
		double num3 = xYZ.DistanceTo(xYZ2);
		if (num3 >= 0.01)
		{
			try
			{
				double num4 = double_19 - num.swCnd3aqcXu();
				double num5 = double_20 - num.swCnd3aqcXu();
				List<Curve> list = new List<Curve>();
				if (!(num4 <= 0.0) || num5 > 0.0)
				{
					if (!(num4 <= 0.0))
					{
						double num6 = (bool_29 ? (0.0 - num4.UkxndTOb2wG()) : num4.UkxndTOb2wG());
						list.Add(Line.CreateBound(xYZ + XYZ.BasisZ * num6, xYZ));
					}
					list.Add(Line.CreateBound(xYZ, xYZ2));
					if (!(num5 <= 0.0))
					{
						double num7 = (bool_29 ? (0.0 - num5.UkxndTOb2wG()) : num5.UkxndTOb2wG());
						list.Add(Line.CreateBound(xYZ2, xYZ2 + XYZ.BasisZ * num7));
					}
					list = list.Where((Curve c) => c.Length > 0.001).ToList();
					if (list.Count == 0)
					{
						LogHelper.Log("Skipping single rebar: no valid curves after filtering");
						return;
					}
				}
				else
				{
					list.Add(Line.CreateBound(xYZ, xYZ2));
				}
				Rebar rebar;
				if (list.Count <= 1)
				{
					HTRebarHookOrientation hTRebarHookOrientation = (bool_29 ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
					rebar = eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, rebarHookType_0, rebarHookType_0, element_1, xyz_1, list, hTRebarHookOrientation, hTRebarHookOrientation);
				}
				else
				{
					rebar = eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, null, null, element_1, xyz_1, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left);
				}
				if (rebar != null)
				{
					wBuHEcfwYMd.Add(rebar);
					if (!string.IsNullOrEmpty(string_2))
					{
						((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
					}
				}
				return;
			}
			catch (Exception ex)
			{
				LogHelper.Log("CreateSingleRebarElement error: " + ex.Message);
				return;
			}
		}
		LogHelper.Log($"Skipping single rebar: main line too short ({num3.swCnd3aqcXu():F0}mm)");
	}

	private void Q9kHg7Hbwjj(Element element_1, XYZ xyz_0, RebarBarType rebarBarType_0, double double_14, double double_15, double double_16, bool bool_28, double double_17, double double_18, SlabDetailingSlab slabDetailingSlab_3, RebarHookType rebarHookType_0 = null, double double_19 = 0.0, double double_20 = 0.0, double double_21 = 0.0, double double_22 = 0.0, string string_2 = "", bool bool_29 = false)
	{
		LogHelper.Log($"CreateSingleRebarElementWithTransitions - {string_2}: coord={double_16:F0}, isTop={bool_29}");
		List<(double, double, bool)> list = BdgHg5gTZ1v(slabDetailingSlab_3, double_14, double_15, double_16, bool_28, bool_29);
		if (list.Count == 0)
		{
			double double_23 = ((!bool_28) ? double_16 : ((double_14 + double_15) / 2.0));
			double double_24 = ((!bool_28) ? ((double_14 + double_15) / 2.0) : double_16);
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_23, double_24, xyz_0.Z, bool_28: true);
			if (slabPanel2 == null || ((!bool_29 || slabPanel2.ElevationTop == 0.0) && (bool_29 || slabPanel2.ElevationBottom == 0.0)))
			{
				XYZ xyz_1 = ((slabPanel2 != null) ? new XYZ(xyz_0.X, xyz_0.Y, slabPanel2.BaseElevation) : xyz_0);
				GHjHg1eHhc5(element_1, xyz_1, rebarBarType_0, double_14, double_15, double_16, bool_28, double_17, double_18, slabDetailingSlab_3, rebarHookType_0, double_19, double_20, double_21 + double_22, string_2, 0.0, 0.0, bool_29);
				return;
			}
			double num = rebarBarType_0.XyyndMBU1Rg() / 2.0;
			double num2 = ((!bool_29) ? (slabPanel2.ElevationBottom.UkxndTOb2wG() + double_18 + num + double_21) : (slabPanel2.ElevationTop.UkxndTOb2wG() - double_18 - num - double_21));
			double num3 = ((!bool_29) ? (0.0 - double_17 + double_18 + num) : (0.0 - double_18 - num));
			XYZ xyz_2 = new XYZ(xyz_0.X, xyz_0.Y, num2 - num3);
			GHjHg1eHhc5(element_1, xyz_2, rebarBarType_0, double_14, double_15, double_16, bool_28, double_17, double_18, slabDetailingSlab_3, rebarHookType_0, double_19, double_20, 0.0, string_2, 0.0, 0.0, bool_29);
			return;
		}
		LogHelper.Log($"CreateSingleRebarElementWithTransitions: Found {list.Count} elevation transitions");
		double num4 = rebarBarType_0.XyyndMBU1Rg() / 2.0;
		double double_25 = (bool_28 ? ((double_14 + double_15) / 2.0) : double_16);
		double double_26 = ((!bool_28) ? ((double_14 + double_15) / 2.0) : double_16);
		SlabPanel slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_25, double_26, xyz_0.Z, bool_28: true);
		double num5 = 0.0;
		if (slabPanel3 != null)
		{
			double double_27 = ((!bool_28) ? double_16 : double_14);
			double double_28 = (bool_28 ? double_16 : double_14);
			double num6 = RjpHgWT7BJB(slabPanel3, double_27, double_28, bool_29).UkxndTOb2wG();
			double num7 = ((!bool_29) ? (num6 + double_18 + num4 + double_21) : (num6 - double_18 - num4 - double_21));
			num5 = num7 - xyz_0.Z;
			LogHelper.Log($"  Using ABSOLUTE start Z from panel {slabPanel3.Mark}. rawZ={num6.swCnd3aqcXu():F0}mm, currentZ={num5.swCnd3aqcXu():F0}mm");
		}
		else
		{
			double double_29 = (bool_28 ? double_14 : double_16);
			double double_30 = ((!bool_28) ? double_14 : double_16);
			slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_29, double_30, xyz_0.Z, bool_28: true);
			if (slabPanel3 == null)
			{
				double double_31 = (bool_28 ? double_15 : double_16);
				double double_32 = ((!bool_28) ? double_15 : double_16);
				slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_31, double_32, xyz_0.Z, bool_28: true);
			}
			if (slabPanel3 != null)
			{
				double num8 = RjpHgWT7BJB(slabPanel3, double_29, double_30, bool_29).UkxndTOb2wG();
				double num9 = ((!bool_29) ? (num8 + double_18 + num4 + double_21) : (num8 - double_18 - num4 - double_21));
				num5 = num9 - xyz_0.Z;
				LogHelper.Log($"  Using ABSOLUTE start Z from panel {slabPanel3.Mark} (found via additional probing). absZ={num9.swCnd3aqcXu():F0}mm, currentZ={num5.swCnd3aqcXu():F0}mm");
			}
			else
			{
				double num10 = (bool_28 ? ((double_14 + double_15) / 2.0) : double_16);
				double num11 = (bool_28 ? double_16 : ((double_14 + double_15) / 2.0));
				foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
				{
					if (panel.BoundaryVertices != null && panel.BoundaryVertices.Count != 0)
					{
						double num12 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.X);
						double num13 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.X);
						double num14 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.Y);
						double num15 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.Y);
						double num16 = 100.0;
						if (num10 >= num12 - num16 && num10 <= num13 + num16 && num11 >= num14 - num16 && num11 <= num15 + num16 && (bool_29 ? panel.ElevationTop : panel.ElevationBottom) != 0.0)
						{
							slabPanel3 = panel;
							double num17 = RjpHgWT7BJB(panel, double_29, double_30, bool_29).UkxndTOb2wG();
							double num18 = (bool_29 ? (num17 - double_18 - num4 - double_21) : (num17 + double_18 + num4 + double_21));
							num5 = num18 - xyz_0.Z;
							LogHelper.Log($"  Using ABSOLUTE start Z from panel {panel.Mark} (found via bbox fallback). absZ={num18.swCnd3aqcXu():F0}mm, currentZ={num5.swCnd3aqcXu():F0}mm");
							break;
						}
					}
				}
				if (slabPanel3 == null)
				{
					double num19 = (bool_29 ? (0.0 - double_18 - num4 - double_21 - double_22) : (double_18 + num4 + double_21 + double_22));
					double num20 = 0.0;
					if (list.Count > 0)
					{
						(double, double, bool) tuple = list[0];
						if (!tuple.Item3)
						{
							num20 = 0.0 - tuple.Item2.UkxndTOb2wG();
						}
					}
					num5 = num19 + num20;
					LogHelper.Log($"  WARNING: Panel not found. Using relative start Z. zPos={num19.swCnd3aqcXu():F0}mm, currentZ={num5.swCnd3aqcXu():F0}mm");
				}
			}
		}
		XYZ xyz_3 = ((!bool_28) ? XYZ.BasisX : XYZ.BasisY);
		List<Curve> list2 = new List<Curve>();
		double num21 = double_19 - num4.swCnd3aqcXu();
		if (num21 > 0.0)
		{
			XYZ endpoint = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_14.UkxndTOb2wG(), num5 + num21.UkxndTOb2wG())) : (xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num5 + num21.UkxndTOb2wG())));
			XYZ endpoint2 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_14.UkxndTOb2wG(), num5)) : (xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num5)));
			list2.Add(Line.CreateBound(endpoint, endpoint2));
		}
		double num22 = double_14;
		foreach (var item3 in list)
		{
			double item = item3.Item1;
			bool item2 = item3.Item3;
			double num23 = 120.0;
			double num24 = 60.0;
			(double, double, bool) tuple2 = sLPHgIXvgel(slabDetailingSlab_3, item, double_16, bool_28, bool_29);
			double num25;
			double num26;
			if (tuple2.Item3)
			{
				(num25, num26, _) = tuple2;
				LogHelper.Log($"  Crank mapped to Overlap/Support Zone (Single): {num25:F0} to {num26:F0} (width={num26 - num25:F0}mm)");
				goto IL_0268;
			}
			bool flag;
			if (!bool_29)
			{
				flag = item2;
				if (flag)
				{
					goto IL_051f;
				}
			}
			else
			{
				flag = !item2;
				if (flag)
				{
					goto IL_051f;
				}
			}
			double num27 = item - num24 - num23;
			goto IL_0524;
			IL_0524:
			num25 = num27;
			num26 = (flag ? (item + num24 + num23) : (item - num24));
			goto IL_0268;
			IL_0268:
			if (!(num25 > num22 + 10.0))
			{
				num25 = num22;
			}
			if (num25 > num22 + 10.0)
			{
				double double_33 = (bool_28 ? num22 : double_16);
				double double_34 = ((!bool_28) ? num22 : double_16);
				double double_35 = (bool_28 ? num25 : double_16);
				double double_36 = (bool_28 ? double_16 : num25);
				double z = num5;
				double num28 = num5;
				SlabPanel slabPanel4 = JFyHgS9DYPg(slabDetailingSlab_3, double_33, double_34, xyz_0.Z, bool_29);
				if (slabPanel4 != null)
				{
					double num29 = RjpHgWT7BJB(slabPanel4, double_33, double_34, bool_29).UkxndTOb2wG();
					double num30 = RjpHgWT7BJB(slabPanel4, double_35, double_36, bool_29).UkxndTOb2wG();
					num28 = num5 + (num30 - num29);
				}
				else
				{
					SlabPanel slabPanel5 = JFyHgS9DYPg(slabDetailingSlab_3, double_35, double_36, xyz_0.Z, bool_29);
					if (slabPanel5 != null)
					{
						double num31 = RjpHgWT7BJB(slabPanel5, double_35, double_36, bool_29).UkxndTOb2wG();
						num28 = (bool_29 ? (num31 - double_18 - num4 - double_21) : (num31 + double_18 + num4 + double_21)) - xyz_0.Z;
					}
				}
				XYZ xYZ = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num22.UkxndTOb2wG(), z)) : (xyz_0 + new XYZ(num22.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z)));
				XYZ xYZ2 = (bool_28 ? (xyz_0 + new XYZ(num25.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num28)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num25.UkxndTOb2wG(), num28)));
				num5 = num28;
				if (xYZ.DistanceTo(xYZ2) > 0.01)
				{
					list2.Add(Line.CreateBound(xYZ, xYZ2));
				}
			}
			double double_37 = Math.Max(num25, num22);
			double num32 = Math.Min(num26, double_15);
			double num33 = num5 + xyz_0.Z;
			double double_38 = ((!bool_28) ? double_16 : (num32 + 20.0));
			double double_39 = (bool_28 ? double_16 : (num32 + 20.0));
			SlabPanel slabPanel6 = JFyHgS9DYPg(slabDetailingSlab_3, double_38, double_39, xyz_0.Z, bool_29);
			if (slabPanel6 != null)
			{
				double num34 = RjpHgWT7BJB(slabPanel6, double_38, double_39, bool_29).UkxndTOb2wG();
				num33 = ((!bool_29) ? (num34 + double_18 + num4 + double_21) : (num34 - double_18 - num4 - double_21));
			}
			double num35 = num33 - xyz_0.Z;
			XYZ xYZ3 = (bool_28 ? (xyz_0 + new XYZ(double_37.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num5)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_37.UkxndTOb2wG(), num5)));
			XYZ xYZ4 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num32.UkxndTOb2wG(), num35)) : (xyz_0 + new XYZ(num32.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num35)));
			if (!(xYZ3.DistanceTo(xYZ4) <= 0.01))
			{
				list2.Add(Line.CreateBound(xYZ3, xYZ4));
			}
			num5 = num35;
			num22 = num32;
			continue;
			IL_051f:
			num27 = item + num24;
			goto IL_0524;
		}
		if (!(double_15 <= num22 + 10.0))
		{
			double double_40 = ((!bool_28) ? double_16 : num22);
			double double_41 = (bool_28 ? double_16 : num22);
			double double_42 = ((!bool_28) ? double_16 : double_15);
			double double_43 = (bool_28 ? double_16 : double_15);
			double z2 = num5;
			double num36 = num5;
			SlabPanel slabPanel7 = JFyHgS9DYPg(slabDetailingSlab_3, double_40, double_41, xyz_0.Z, bool_29);
			if (slabPanel7 == null)
			{
				SlabPanel slabPanel8 = JFyHgS9DYPg(slabDetailingSlab_3, double_42, double_43, xyz_0.Z, bool_29);
				if (slabPanel8 != null)
				{
					double num37 = RjpHgWT7BJB(slabPanel8, double_42, double_43, bool_29).UkxndTOb2wG();
					num36 = (bool_29 ? (num37 - double_18 - num4 - double_21) : (num37 + double_18 + num4 + double_21)) - xyz_0.Z;
				}
			}
			else
			{
				double num38 = RjpHgWT7BJB(slabPanel7, double_40, double_41, bool_29).UkxndTOb2wG();
				double num39 = RjpHgWT7BJB(slabPanel7, double_42, double_43, bool_29).UkxndTOb2wG();
				num36 = num5 + (num39 - num38);
			}
			XYZ xYZ5 = (bool_28 ? (xyz_0 + new XYZ(num22.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z2)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num22.UkxndTOb2wG(), z2)));
			XYZ xYZ6 = (bool_28 ? (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num36)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num36)));
			num5 = num36;
			if (xYZ5.DistanceTo(xYZ6) > 0.01)
			{
				list2.Add(Line.CreateBound(xYZ5, xYZ6));
			}
		}
		double num40 = double_20 - num4.swCnd3aqcXu();
		if (!(num40 <= 0.0))
		{
			XYZ endpoint3 = (bool_28 ? (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num5)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num5)));
			XYZ endpoint4 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num5 + num40.UkxndTOb2wG())) : (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num5 + num40.UkxndTOb2wG())));
			list2.Add(Line.CreateBound(endpoint3, endpoint4));
		}
		list2 = list2.Where((Curve c) => c.Length > 0.005).ToList();
		if (list2.Count == 0)
		{
			LogHelper.Log("CreateSingleRebarElementWithTransitions: No valid curves");
			return;
		}
		try
		{
			HTRebarHookOrientation hTRebarHookOrientation = (bool_29 ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
			RebarHookType rebarHookType_1 = ((num21 > 0.0) ? null : rebarHookType_0);
			RebarHookType rebarHookType_2 = ((num40 > 0.0) ? null : rebarHookType_0);
			Rebar rebar = eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, rebarHookType_1, rebarHookType_2, element_1, xyz_3, list2, hTRebarHookOrientation, hTRebarHookOrientation);
			if (rebar != null)
			{
				wBuHEcfwYMd.Add(rebar);
				if (!string.IsNullOrEmpty(string_2))
				{
					((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2 + " (transitions)");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("CreateSingleRebarElementWithTransitions error: " + ex.Message);
		}
	}

	private void t0MHgOnaCLx(Element element_1, XYZ xyz_0, RebarBarType rebarBarType_0, double double_14, double double_15, double double_16, double double_17, bool bool_28, double double_18, double double_19, SlabDetailingSlab slabDetailingSlab_3, double double_20, RebarHookType rebarHookType_0 = null, double double_21 = 0.0, double double_22 = 0.0, double double_23 = 0.0, double double_24 = 0.0, string string_2 = "", bool bool_29 = false)
	{
		LogHelper.Log($"CreateSingleRebarElementWithTransitionsForSet - {string_2}: firstCoord={double_16:F0}, lastCoord={double_17:F0}, isTop={bool_29}, stackingOffset={double_23.swCnd3aqcXu():F1}mm");
		double num = (double_16 + double_17) / 2.0;
		List<(double, double, bool)> list = BdgHg5gTZ1v(slabDetailingSlab_3, double_14, double_15, num, bool_28, bool_29);
		double num2 = rebarBarType_0.XyyndMBU1Rg() / 2.0;
		double num3 = ((!bool_28) ? num : ((double_14 + double_15) / 2.0));
		double num4 = (bool_28 ? num : ((double_14 + double_15) / 2.0));
		double double_25 = ((!bool_28) ? num : double_14);
		double double_26 = (bool_28 ? num : double_14);
		SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_25, double_26, xyz_0.Z, bool_29);
		if (slabPanel2 == null)
		{
			double num5 = ((double_15 <= double_14) ? (-1.0) : 1.0);
			double num6 = 150.0;
			if (!(Math.Abs(double_15 - double_14) >= 200.0))
			{
				num6 = Math.Abs(double_15 - double_14) / 2.0;
			}
			double double_27 = (bool_28 ? (double_14 + num5 * num6) : num);
			double double_28 = (bool_28 ? num : (double_14 + num5 * num6));
			slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_27, double_28, xyz_0.Z, bool_29);
			if (slabPanel2 != null)
			{
				LogHelper.Log($"  StartPanel found via probing at dist {num6}mm: {slabPanel2.Mark}");
			}
		}
		if (slabPanel2 == null)
		{
			double num7 = ((!(double_15 <= double_14)) ? 1.0 : (-1.0));
			double num8 = 100.0;
			double num9 = Math.Min(2000.0, Math.Abs(double_15 - double_14));
			for (double num10 = num8; num10 <= num9; num10 += num8)
			{
				double double_29 = ((!bool_28) ? num : (double_14 + num7 * num10));
				double double_30 = (bool_28 ? num : (double_14 + num7 * num10));
				slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_29, double_30, xyz_0.Z, bool_29);
				if (slabPanel2 != null)
				{
					LogHelper.Log($"  StartPanel found via SCANNING at dist {num10:F0}mm: {slabPanel2.Mark}");
					break;
				}
			}
		}
		if (slabPanel2 == null)
		{
			slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, num3, num4, xyz_0.Z, bool_29);
		}
		double num13;
		if (slabPanel2 != null)
		{
			double double_31 = ((!bool_28) ? num : double_14);
			double double_32 = ((!bool_28) ? double_14 : num);
			double num11 = RjpHgWT7BJB(slabPanel2, double_31, double_32, bool_29).UkxndTOb2wG();
			double num12 = (bool_29 ? (num11 - double_19 - num2 - double_23) : (num11 + double_19 + num2 + double_23));
			num13 = num12 - xyz_0.Z;
			LogHelper.Log($"  StartPanel: {slabPanel2.Mark} (IsTop={bool_29}). PanelTop={slabPanel2.ElevationTop:F1}, PanelBot={slabPanel2.ElevationBottom:F1}, Thick={slabPanel2.Thickness:F1}");
			LogHelper.Log($"  Z-Calc: rawZ={num11:F1}, cover={double_19.swCnd3aqcXu():F1}, rad={num2.swCnd3aqcXu():F1}, stack={double_23:F1} -> absZ={num12.swCnd3aqcXu():F1}mm");
			LogHelper.Log($"  Final: BaseZ={xyz_0.Z.swCnd3aqcXu():F1}, currentZ={num13.swCnd3aqcXu():F1}");
		}
		else
		{
			LogHelper.Log($"  WARNING: StartPanel not found at ({num3:F0}, {num4:F0}). Using fallback relative logic.");
			LogHelper.Log($"  WARNING: StartPanel not found at ({num3:F0}, {num4:F0}). Using fallback relative logic.");
			double num14 = (bool_29 ? (0.0 - double_19 - num2 - double_23 - double_24) : (double_19 + num2 + double_23 + double_24));
			double num15 = 0.0;
			if (list.Count > 0)
			{
				(double, double, bool) tuple = list[0];
				if (!tuple.Item3)
				{
					num15 = 0.0 - tuple.Item2.UkxndTOb2wG();
				}
			}
			num13 = num14 + num15;
		}
		XYZ xyz_1 = (bool_28 ? XYZ.BasisY : XYZ.BasisX);
		double num16 = ((slabDetailingSlab_3.SplitThreshold <= 0.0) ? 101.0 : (slabDetailingSlab_3.SplitThreshold + 1.0));
		List<List<Curve>> list2 = new List<List<Curve>>();
		List<Curve> list3 = new List<Curve>();
		list2.Add(list3);
		double num17 = double_21 - num2.swCnd3aqcXu();
		double num18 = double_22 - num2.swCnd3aqcXu();
		if (!(num17 <= 0.0))
		{
			XYZ endpoint = (bool_28 ? (xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13 + num17.UkxndTOb2wG())) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_14.UkxndTOb2wG(), num13 + num17.UkxndTOb2wG())));
			XYZ endpoint2 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_14.UkxndTOb2wG(), num13)) : (xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13)));
			list3.Add(Line.CreateBound(endpoint, endpoint2));
		}
		double num19 = double_14;
		foreach (var (num20, num21, flag) in list)
		{
			double num22;
			double num23;
			bool flag2;
			double num24;
			double num25;
			double num26;
			if (num21 <= num16)
			{
				num22 = 120.0;
				num23 = 60.0;
				(double, double, bool) tuple3 = sLPHgIXvgel(slabDetailingSlab_3, num20, double_16, bool_28, bool_29);
				if (!tuple3.Item3)
				{
					if (!bool_29)
					{
						flag2 = flag;
						if (!flag2)
						{
							goto IL_04c7;
						}
					}
					else
					{
						flag2 = !flag;
						if (!flag2)
						{
							goto IL_04c7;
						}
					}
					num24 = num20 + num23;
					goto IL_04cf;
				}
				(num25, num26, _) = tuple3;
				LogHelper.Log($"  Crank mapped to Overlap/Support Zone: {num25:F0} to {num26:F0} (width={num26 - num25:F0}mm)");
				goto IL_04e0;
			}
			LogHelper.Log($"  Split Rebar at {num20:F0} due to ElevDiff {num21:F0}mm > {num16}mm");
			double num27 = num20;
			if (num27 <= num19 + 2.0)
			{
				num27 = num19;
			}
			if (num27 > num19)
			{
				double double_33 = ((!bool_28) ? num : num19);
				double double_34 = (bool_28 ? num : num19);
				double double_35 = (bool_28 ? num27 : num);
				double double_36 = (bool_28 ? num : num27);
				double z = num13;
				double num28 = num13;
				SlabPanel slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_33, double_34, num13 + xyz_0.Z, bool_29);
				if (slabPanel3 == null)
				{
					SlabPanel slabPanel4 = JFyHgS9DYPg(slabDetailingSlab_3, double_35, double_36, num13 + xyz_0.Z, bool_29);
					if (slabPanel4 != null)
					{
						double num29 = RjpHgWT7BJB(slabPanel4, double_35, double_36, bool_29).UkxndTOb2wG();
						num28 = (bool_29 ? (num29 - double_19 - num2 - double_23) : (num29 + double_19 + num2 + double_23)) - xyz_0.Z;
					}
				}
				else
				{
					double num30 = RjpHgWT7BJB(slabPanel3, double_33, double_34, bool_29).UkxndTOb2wG();
					double num31 = RjpHgWT7BJB(slabPanel3, double_35, double_36, bool_29).UkxndTOb2wG();
					num28 = num13 + (num31 - num30);
				}
				XYZ xYZ = (bool_28 ? (xyz_0 + new XYZ(num19.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num19.UkxndTOb2wG(), z)));
				XYZ xYZ2 = (bool_28 ? (xyz_0 + new XYZ(num27.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num28)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num27.UkxndTOb2wG(), num28)));
				num13 = num28;
				if (!(xYZ.DistanceTo(xYZ2) <= 0.01))
				{
					list3.Add(Line.CreateBound(xYZ, xYZ2));
				}
			}
			if (!(num18 <= 0.0))
			{
				XYZ endpoint3 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num27.UkxndTOb2wG(), num13)) : (xyz_0 + new XYZ(num27.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13)));
				XYZ endpoint4 = (bool_28 ? (xyz_0 + new XYZ(num27.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13 + num18.UkxndTOb2wG())) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num27.UkxndTOb2wG(), num13 + num18.UkxndTOb2wG())));
				list3.Add(Line.CreateBound(endpoint3, endpoint4));
			}
			List<Curve> list4 = new List<Curve>();
			list2.Add(list4);
			list3 = list4;
			double num32 = ((!flag) ? (num13 + num21.UkxndTOb2wG()) : (num13 - num21.UkxndTOb2wG()));
			LogHelper.Log($"  Split Segment: NewZ (Rel from Diff)={num32.swCnd3aqcXu():F0}mm");
			num19 = num20;
			num13 = num32;
			if (num17 > 0.0)
			{
				XYZ endpoint5 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num19.UkxndTOb2wG(), num13 + num17.UkxndTOb2wG())) : (xyz_0 + new XYZ(num19.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13 + num17.UkxndTOb2wG())));
				XYZ endpoint6 = (bool_28 ? (xyz_0 + new XYZ(num19.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num19.UkxndTOb2wG(), num13)));
				list3.Add(Line.CreateBound(endpoint5, endpoint6));
			}
			continue;
			IL_04e0:
			if (!(num25 > num19 + 10.0))
			{
				num25 = num19;
			}
			if (!(num25 <= num19 + 10.0))
			{
				double double_37 = (bool_28 ? num19 : num);
				double double_38 = ((!bool_28) ? num19 : num);
				double double_39 = (bool_28 ? num25 : num);
				double double_40 = (bool_28 ? num : num25);
				double z2 = num13;
				double num33 = num13;
				SlabPanel slabPanel5 = JFyHgS9DYPg(slabDetailingSlab_3, double_37, double_38, num13 + xyz_0.Z, bool_29);
				if (slabPanel5 == null)
				{
					SlabPanel slabPanel6 = JFyHgS9DYPg(slabDetailingSlab_3, double_39, double_40, num13 + xyz_0.Z, bool_29);
					if (slabPanel6 != null)
					{
						double num34 = RjpHgWT7BJB(slabPanel6, double_39, double_40, bool_29).UkxndTOb2wG();
						num33 = ((!bool_29) ? (num34 + double_19 + num2 + double_23) : (num34 - double_19 - num2 - double_23)) - xyz_0.Z;
					}
				}
				else
				{
					double num35 = RjpHgWT7BJB(slabPanel5, double_37, double_38, bool_29).UkxndTOb2wG();
					double num36 = RjpHgWT7BJB(slabPanel5, double_39, double_40, bool_29).UkxndTOb2wG();
					num33 = num13 + (num36 - num35);
				}
				XYZ xYZ3 = (bool_28 ? (xyz_0 + new XYZ(num19.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z2)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num19.UkxndTOb2wG(), z2)));
				XYZ xYZ4 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num25.UkxndTOb2wG(), num33)) : (xyz_0 + new XYZ(num25.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num33)));
				num13 = num33;
				if (xYZ3.DistanceTo(xYZ4) > 0.01)
				{
					list3.Add(Line.CreateBound(xYZ3, xYZ4));
				}
			}
			double double_41 = Math.Max(num25, num19);
			double num37 = Math.Min(num26, double_15);
			double num38 = ((((double_15 <= double_14) ? (-1.0) : 1.0) <= 0.0) ? (Math.Min(num37, num20) - 50.0) : (Math.Max(num37, num20) + 50.0));
			double double_42 = (bool_28 ? num38 : num);
			double double_43 = ((!bool_28) ? num38 : num);
			SlabPanel slabPanel7 = JFyHgS9DYPg(slabDetailingSlab_3, double_42, double_43, num13 + xyz_0.Z, bool_29);
			double num40;
			if (slabPanel7 != null)
			{
				double num39 = RjpHgWT7BJB(slabPanel7, double_42, double_43, bool_29).UkxndTOb2wG();
				num40 = ((!bool_29) ? (num39 + double_19 + num2 + double_23) : (num39 - double_19 - num2 - double_23)) - xyz_0.Z;
			}
			else
			{
				num40 = ((!flag) ? (num13 + num21.UkxndTOb2wG()) : (num13 - num21.UkxndTOb2wG()));
			}
			XYZ xYZ5 = (bool_28 ? (xyz_0 + new XYZ(double_41.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_41.UkxndTOb2wG(), num13)));
			XYZ xYZ6 = (bool_28 ? (xyz_0 + new XYZ(num37.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num40)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num37.UkxndTOb2wG(), num40)));
			if (!(xYZ5.DistanceTo(xYZ6) <= 0.01))
			{
				list3.Add(Line.CreateBound(xYZ5, xYZ6));
			}
			num13 = num40;
			num19 = num37;
			continue;
			IL_04cf:
			num25 = num24;
			num26 = ((!flag2) ? (num20 - num23) : (num20 + num23 + num22));
			goto IL_04e0;
			IL_04c7:
			num24 = num20 - num23 - num22;
			goto IL_04cf;
		}
		if (!(double_15 <= num19 + 10.0))
		{
			double double_44 = (bool_28 ? num19 : num);
			double double_45 = ((!bool_28) ? num19 : num);
			double double_46 = ((!bool_28) ? num : double_15);
			double double_47 = (bool_28 ? num : double_15);
			double z3 = num13;
			double num41 = num13;
			SlabPanel slabPanel8 = JFyHgS9DYPg(slabDetailingSlab_3, double_44, double_45, num13 + xyz_0.Z, bool_29);
			if (slabPanel8 == null)
			{
				SlabPanel slabPanel9 = JFyHgS9DYPg(slabDetailingSlab_3, double_46, double_47, num13 + xyz_0.Z, bool_29);
				if (slabPanel9 != null)
				{
					double num42 = RjpHgWT7BJB(slabPanel9, double_46, double_47, bool_29).UkxndTOb2wG();
					num41 = ((!bool_29) ? (num42 + double_19 + num2 + double_23) : (num42 - double_19 - num2 - double_23)) - xyz_0.Z;
				}
			}
			else
			{
				double num43 = RjpHgWT7BJB(slabPanel8, double_44, double_45, bool_29).UkxndTOb2wG();
				double num44 = RjpHgWT7BJB(slabPanel8, double_46, double_47, bool_29).UkxndTOb2wG();
				num41 = num13 + (num44 - num43);
			}
			XYZ xYZ7 = (bool_28 ? (xyz_0 + new XYZ(num19.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z3)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num19.UkxndTOb2wG(), z3)));
			XYZ xYZ8 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num41)) : (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num41)));
			num13 = num41;
			if (xYZ7.DistanceTo(xYZ8) > 0.01)
			{
				list3.Add(Line.CreateBound(xYZ7, xYZ8));
			}
		}
		if (!(num18 <= 0.0))
		{
			XYZ endpoint7 = (bool_28 ? (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num13)));
			XYZ endpoint8 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num13 + num18.UkxndTOb2wG())) : (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num13 + num18.UkxndTOb2wG())));
			list3.Add(Line.CreateBound(endpoint7, endpoint8));
		}
		int num45 = 0;
		foreach (List<Curve> item in list2)
		{
			List<Curve> list5 = item.Where((Curve c) => c.Length > 0.005).ToList();
			if (LogHelper.IsEnabled)
			{
				double num46 = 0.0;
				foreach (Curve item2 in list5)
				{
					num46 += item2.Length.swCnd3aqcXu();
				}
				LogHelper.Log($"[TRANS-SEG] {string_2} isX={bool_28} coord={double_16:F0} seg#{num45} curves={list5.Count}/{item.Count} tongDai={num46:F0}mm (span yeu cau=[{double_14:F0},{double_15:F0}] len={double_15 - double_14:F0})");
			}
			if (list5.Count == 0)
			{
				continue;
			}
			try
			{
				RebarHookType rebarHookType_1 = ((num17 > 0.0) ? null : rebarHookType_0);
				RebarHookType rebarHookType_2 = ((num18 > 0.0) ? null : rebarHookType_0);
				Rebar rebar = eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, rebarHookType_1, rebarHookType_2, element_1, xyz_1, list5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left);
				if (rebar == null && LogHelper.IsEnabled)
				{
					LogHelper.Log($"[TRANS-SEG] {string_2} coord={double_16:F0} seg#{num45}: CreateFromCurves tra ve NULL - thanh thep nay KHONG duoc tao.");
				}
				if (rebar != null)
				{
					wBuHEcfwYMd.Add(rebar);
					if (!string.IsNullOrEmpty(string_2))
					{
						((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
					}
					double num47 = (double_17 - double_16).UkxndTOb2wG();
					if (num47 > 0.01)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(double_20.UkxndTOb2wG(), num47, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.Log($"CreateSingleRebarElementWithTransitionsForSet error (seg {num45}): {ex.Message}");
			}
			num45++;
		}
	}

	private RebarBarType vw8Hgq8c1mQ(string string_2)
	{
		List<RebarBarType> list = new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		if (list.Count != 0)
		{
			RebarBarType rebarBarType = list.FirstOrDefault((RebarBarType t) => t.Name.Contains(string_2));
			if (rebarBarType == null)
			{
				string sd6Z6gOGnrW = string_2.Replace("D", "");
				rebarBarType = list.FirstOrDefault((RebarBarType t) => t.Name.Contains(sd6Z6gOGnrW));
			}
			if (rebarBarType == null)
			{
				rebarBarType = list.FirstOrDefault();
				LogHelper.Log($"GetRebarBarType Warning: Type '{string_2}' not found. Using fallback '{rebarBarType?.Name}'.");
			}
			return rebarBarType;
		}
		LogHelper.Log("GetRebarBarType Error: No RebarBarTypes exist in the project!");
		return null;
	}

	private RebarHookType sSCHgg5KZZG(string string_2)
	{
		if (string.IsNullOrEmpty(string_2) || string_2 == "None")
		{
			return null;
		}
		return new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType t) => t.Name == string_2);
	}

	private void LYTHgauZwdV()
	{
		HookTypes.Clear();
		HookTypes.Add("None");
		foreach (string item in (from RebarHookType h in new FilteredElementCollector(FqpHKu1FGtU).OfClass(typeof(RebarHookType))
			select h.Name into n
			orderby n
			select n).ToList())
		{
			HookTypes.Add(item);
		}
	}

	private void yHvHgKtNleS(Xdy8coZhUuJKDekvtM7f xdy8coZhUuJKDekvtM7f_0, bool bool_28, XYZ xyz_0, double double_14, double double_15, RebarBarType rebarBarType_0, double double_16, double double_17, Element element_1, string string_2)
	{
		double num = rebarBarType_0.XyyndMBU1Rg() / 2.0;
		double z = 0.0 - double_14 - num - double_15;
		XYZ xYZ;
		XYZ xYZ2;
		XYZ xyz_1;
		if (!bool_28)
		{
			xYZ = xyz_0 + new XYZ(xdy8coZhUuJKDekvtM7f_0.Start.UkxndTOb2wG(), xdy8coZhUuJKDekvtM7f_0.FirstPos.UkxndTOb2wG(), z);
			xYZ2 = xyz_0 + new XYZ(xdy8coZhUuJKDekvtM7f_0.End.UkxndTOb2wG(), xdy8coZhUuJKDekvtM7f_0.FirstPos.UkxndTOb2wG(), z);
			xyz_1 = XYZ.BasisY;
		}
		else
		{
			xYZ = xyz_0 + new XYZ(xdy8coZhUuJKDekvtM7f_0.FirstPos.UkxndTOb2wG(), xdy8coZhUuJKDekvtM7f_0.Start.UkxndTOb2wG(), z);
			xYZ2 = xyz_0 + new XYZ(xdy8coZhUuJKDekvtM7f_0.FirstPos.UkxndTOb2wG(), xdy8coZhUuJKDekvtM7f_0.End.UkxndTOb2wG(), z);
			xyz_1 = XYZ.BasisX;
		}
		double num2 = xYZ.DistanceTo(xYZ2);
		if (num2 >= 0.01)
		{
			List<Curve> ilist_ = new List<Curve> { Line.CreateBound(xYZ, xYZ2) };
			try
			{
				Rebar rebar = eylHgySALhq(null, rebarBarType_0, null, null, element_1, xyz_1, ilist_, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right);
				if (rebar != null)
				{
					wBuHEcfwYMd.Add(rebar);
					if (!string.IsNullOrEmpty(string_2))
					{
						((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
					}
					double num3 = xdy8coZhUuJKDekvtM7f_0.LastPos - xdy8coZhUuJKDekvtM7f_0.FirstPos;
					if (num3 > 1.0)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(double_16.UkxndTOb2wG(), num3.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
				return;
			}
			catch (Exception ex)
			{
				LogHelper.Log("CreateDistRebarSet error: " + ex.Message);
				return;
			}
		}
		LogHelper.Log($"Skipping dist rebar: line too short ({num2.swCnd3aqcXu():F0}mm)");
	}

	private (double, double) MM7HgExPZ04(SlabDetailingSlab slabDetailingSlab_3)
	{
		double num = 0.0;
		List<SlabRebarSetItem> list = slabDetailingSlab_3.RebarSets.Where((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "X").ToList();
		SlabRebarSetItem slabRebarSetItem = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.TopAdd && s.Direction == "X");
		if (list.Count > 0)
		{
			num = Math.Max(num, list.Max((SlabRebarSetItem slabRebarSetItem_0) => vw8Hgq8c1mQ(slabRebarSetItem_0.Diameter).XyyndMBU1Rg()));
		}
		if (slabRebarSetItem != null)
		{
			num = Math.Max(num, vw8Hgq8c1mQ(slabRebarSetItem.Diameter).XyyndMBU1Rg());
		}
		double num2 = 0.0;
		List<SlabRebarSetItem> list2 = slabDetailingSlab_3.RebarSets.Where((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.Top && s.Direction == "Y").ToList();
		SlabRebarSetItem slabRebarSetItem2 = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.TopAdd && s.Direction == "Y");
		if (list2.Count > 0)
		{
			num2 = Math.Max(num2, list2.Max((SlabRebarSetItem slabRebarSetItem_0) => vw8Hgq8c1mQ(slabRebarSetItem_0.Diameter).XyyndMBU1Rg()));
		}
		if (slabRebarSetItem2 != null)
		{
			num2 = Math.Max(num2, vw8Hgq8c1mQ(slabRebarSetItem2.Diameter).XyyndMBU1Rg());
		}
		double num3 = 0.0;
		double num4 = 0.0;
		if (!slabDetailingSlab_3.IsInvertTop)
		{
			num3 = 0.0;
			num4 = num;
		}
		else
		{
			num3 = num2;
			num4 = 0.0;
		}
		return (num3, num4);
	}

	private void LrBHg4rVt1M(Rebar rebar_0, Element element_1, bool bool_28, double double_14)
	{
		if (rebar_0 == null || element_1 == null)
		{
			return;
		}
		try
		{
			RebarConstraintsManager rebarConstraintsManager = rebar_0.GetRebarConstraintsManager();
			if (rebarConstraintsManager == null)
			{
				return;
			}
			IList<RebarConstrainedHandle> allConstrainedHandles = rebarConstraintsManager.GetAllConstrainedHandles();
			if (allConstrainedHandles == null)
			{
				return;
			}
			foreach (RebarConstrainedHandle item in allConstrainedHandles)
			{
				MethodInfo methodInfo = rebarConstraintsManager.GetType().GetMethod("GetConstraintCandidatesForHandle") ?? rebarConstraintsManager.GetType().GetMethod("GetPotentialConstraintsOnHandle");
				if (methodInfo == null || !(methodInfo.Invoke(rebarConstraintsManager, new object[1] { item }) is IList { Count: not 0 } list))
				{
					continue;
				}
				object obj = null;
				foreach (object item2 in list)
				{
					if (item2 == null)
					{
						continue;
					}
					try
					{
						MethodInfo method = item2.GetType().GetMethod("GetTargetElementId");
						if (method != null)
						{
							ElementId elementId = method.Invoke(item2, null) as ElementId;
							if (elementId != null && elementId == element_1.Id)
							{
								obj = item2;
								break;
							}
						}
					}
					catch
					{
					}
					if (obj != null)
					{
						break;
					}
					try
					{
						MethodInfo method2 = item2.GetType().GetMethod("GetTargetHostFaceAndTransform");
						if (method2 != null)
						{
							object[] array = new object[2];
							method2.Invoke(item2, array);
							Face face = array[0] as Face;
							if (face != null && face.Reference != null && face.Reference.ElementId == element_1.Id)
							{
								obj = item2;
								break;
							}
						}
					}
					catch
					{
					}
				}
				if (obj != null)
				{
					MethodInfo method3 = rebarConstraintsManager.GetType().GetMethod("SetPreferredConstraint", new Type[2]
					{
						item.GetType(),
						obj.GetType()
					});
					if (method3 != null)
					{
						method3.Invoke(rebarConstraintsManager, new object[2] { item, obj });
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("SetRebarCoverConstraint error: " + ex.Message);
		}
	}

	public void PhKHgo5OMtW()
	{
		ScaHgkht4aX(((SlabDetailingModel)CW0HK10nVrj).SelectedSlab);
	}

	public void ScaHgkht4aX(SlabDetailingSlab slabDetailingSlab_3)
	{
		if (slabDetailingSlab_3 == null)
		{
			return;
		}
		slabDetailingSlab_3.TopRebarZones.Clear();
		double result = 4.0;
		if (!string.IsNullOrEmpty(slabDetailingSlab_3.HatLengthFactor) && slabDetailingSlab_3.HatLengthFactor.Contains("/"))
		{
			double.TryParse(slabDetailingSlab_3.HatLengthFactor.Split('/').Last(), out result);
		}
		if (result == 0.0)
		{
			result = 4.0;
		}
		foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
		{
			if (panel.SkipTop || panel.IsCantileverRegion)
			{
				continue;
			}
			List<(double, double)> KwJZ6oXIx03 = panel.BoundaryVertices;
			if (KwJZ6oXIx03.Count < 3)
			{
				continue;
			}
			double num = KwJZ6oXIx03.Min(((double X, double Y) v) => v.X);
			double num2 = KwJZ6oXIx03.Max(((double X, double Y) v) => v.X);
			double num3 = KwJZ6oXIx03.Min(((double X, double Y) v) => v.Y);
			double num4 = KwJZ6oXIx03.Max(((double X, double Y) v) => v.Y);
			double num5 = num2 - num;
			double num6 = num4 - num3;
			double num7 = Math.Min(num5, num6);
			if (num7 < slabDetailingSlab_3.MinHatSpan && !panel.IsFullHat)
			{
				continue;
			}
			double num8 = DwgHgAxbOw4(num7 / result, slabDetailingSlab_3.L4Rounding);
			double num9 = ((!panel.IsFullHat) ? num8 : num5);
			double num10 = (panel.IsFullHat ? num6 : num8);
			bool Bt3Z6ddokZx = false;
			bool m6bZrViLndk = false;
			bool IW5Z6t0uss2 = false;
			bool NyHZrs0lphr = false;
			bool v4iZ6YRDpHU = false;
			bool wl5Z6zASyxl = false;
			bool QaWZ6pc91Uw = false;
			bool F5xZrnRBATB = false;
			double TvnZ6kOV0MD = (num + num2) / 2.0;
			double jRCZ6A5PZhy = (num3 + num4) / 2.0;
			Func<int, string> LOIZ6FxD6bR = (int edgeIdx) =>
			{
				if (edgeIdx < 0 || edgeIdx >= KwJZ6oXIx03.Count)
				{
					return (string)null;
				}
				(double, double) tuple = KwJZ6oXIx03[edgeIdx];
				(double, double) tuple2 = KwJZ6oXIx03[(edgeIdx + 1) % KwJZ6oXIx03.Count];
				double num11 = (tuple.Item1 + tuple2.Item1) / 2.0;
				double num12 = (tuple.Item2 + tuple2.Item2) / 2.0;
				double num13 = Math.Abs(tuple.Item1 - tuple2.Item1);
				if (Math.Abs(tuple.Item2 - tuple2.Item2) <= num13)
				{
					if (!(num12 <= jRCZ6A5PZhy))
					{
						return "Top";
					}
					return "Bottom";
				}
				return (!(num11 > TvnZ6kOV0MD)) ? "Left" : "Right";
			};
			Action<int, bool> action = (int edgeIdx, bool isFullSpan) =>
			{
				switch (LOIZ6FxD6bR(edgeIdx))
				{
				case "Bottom":
					if (isFullSpan)
					{
						wl5Z6zASyxl = true;
					}
					else
					{
						m6bZrViLndk = true;
					}
					break;
				case "Left":
					if (!isFullSpan)
					{
						Bt3Z6ddokZx = true;
					}
					else
					{
						v4iZ6YRDpHU = true;
					}
					break;
				case "Top":
					if (isFullSpan)
					{
						F5xZrnRBATB = true;
					}
					else
					{
						NyHZrs0lphr = true;
					}
					break;
				case "Right":
					if (!isFullSpan)
					{
						IW5Z6t0uss2 = true;
					}
					else
					{
						QaWZ6pc91Uw = true;
					}
					break;
				}
			};
			foreach (int skipTopEdge in panel.SkipTopEdges)
			{
				action(skipTopEdge, arg2: false);
			}
			foreach (int fullSpanEdge in panel.FullSpanEdges)
			{
				action(fullSpanEdge, arg2: true);
			}
			double effectiveCoverAnchor = slabDetailingSlab_3.EffectiveCoverAnchor;
			if (num9 > 0.1 && !Bt3Z6ddokZx)
			{
				double double_ = num;
				double double_2 = (v4iZ6YRDpHU ? num2 : (num + num9));
				string text = saNHgYlxxUv(slabDetailingSlab_3, "X", num, num3, num4);
				if (La4HqJV1BrY(slabDetailingSlab_3, text, num, jRCZ6A5PZhy, bool_28: true, bool_29: true, out var double_3))
				{
					double_ = double_3;
				}
				Ro8HaH0Wlmn(slabDetailingSlab_3, panel, "Left", double_, double_2, num3 + effectiveCoverAnchor, num4 - effectiveCoverAnchor, "X", effectiveCoverAnchor, text);
			}
			if (num9 > 0.1 && !IW5Z6t0uss2)
			{
				double double_4 = (QaWZ6pc91Uw ? num : (num2 - num9));
				double double_5 = num2;
				string text2 = saNHgYlxxUv(slabDetailingSlab_3, "X", num2, num3, num4);
				if (La4HqJV1BrY(slabDetailingSlab_3, text2, num2, jRCZ6A5PZhy, bool_28: true, bool_29: false, out var double_6))
				{
					double_5 = double_6;
				}
				Ro8HaH0Wlmn(slabDetailingSlab_3, panel, "Right", double_4, double_5, num3 + effectiveCoverAnchor, num4 - effectiveCoverAnchor, "X", effectiveCoverAnchor, text2);
			}
			if (!(num10 <= 0.1) && !m6bZrViLndk)
			{
				double double_7 = num3;
				double double_8 = ((!wl5Z6zASyxl) ? (num3 + num10) : num4);
				string text3 = saNHgYlxxUv(slabDetailingSlab_3, "Y", num3, num, num2);
				if (La4HqJV1BrY(slabDetailingSlab_3, text3, num3, TvnZ6kOV0MD, bool_28: false, bool_29: true, out var double_9))
				{
					double_7 = double_9;
				}
				Ro8HaH0Wlmn(slabDetailingSlab_3, panel, "Bottom", num + effectiveCoverAnchor, num2 - effectiveCoverAnchor, double_7, double_8, "Y", effectiveCoverAnchor, text3);
			}
			if (num10 > 0.1 && !NyHZrs0lphr)
			{
				double double_10 = (F5xZrnRBATB ? num3 : (num4 - num10));
				double double_11 = num4;
				string text4 = saNHgYlxxUv(slabDetailingSlab_3, "Y", num4, num, num2);
				if (La4HqJV1BrY(slabDetailingSlab_3, text4, num4, TvnZ6kOV0MD, bool_28: false, bool_29: false, out var double_12))
				{
					double_11 = double_12;
				}
				Ro8HaH0Wlmn(slabDetailingSlab_3, panel, "Top", num + effectiveCoverAnchor, num2 - effectiveCoverAnchor, double_10, double_11, "Y", effectiveCoverAnchor, text4);
			}
		}
		bVtHaUnfqqS(slabDetailingSlab_3);
		KWiHgdaweHQ(slabDetailingSlab_3);
		Cw9HgpWNjlx(slabDetailingSlab_3);
	}

	private static double DwgHgAxbOw4(double double_14, double double_15)
	{
		if (!(double_15 <= 0.0))
		{
			return Math.Round(double_14 / double_15) * double_15;
		}
		return double_14;
	}

	private List<ryOAitZwVoNhCLlJB1IB> dN6HgFelQSs(SlabDetailingSlab slabDetailingSlab_3, string string_2, double double_14, double double_15, double double_16)
	{
		List<ryOAitZwVoNhCLlJB1IB> ib3ZriXbUwu = new List<ryOAitZwVoNhCLlJB1IB>();
		dr4HahdP16Y(slabDetailingSlab_3.BeamGeometries, "Beam", bool_28: false);
		dr4HahdP16Y(slabDetailingSlab_3.WallGeometries, "Wall", bool_28: false);
		dr4HahdP16Y(slabDetailingSlab_3.ColumnGeometries, "Column", bool_28: true);
		List<ryOAitZwVoNhCLlJB1IB> list = new List<ryOAitZwVoNhCLlJB1IB>();
		foreach (ryOAitZwVoNhCLlJB1IB UcIZrlnOViF in ib3ZriXbUwu.OrderByDescending((ryOAitZwVoNhCLlJB1IB match) => match.MaxAlong - match.MinAlong))
		{
			if (!list.Any((ryOAitZwVoNhCLlJB1IB existing) => !(UcIZrlnOViF.MinAlong < existing.MinAlong - 10.0) && UcIZrlnOViF.MaxAlong <= existing.MaxAlong + 10.0))
			{
				list.Add(UcIZrlnOViF);
			}
		}
		return list;
		void dr4HahdP16Y(List<List<(double, double)>> list_9, string value, bool bool_28)
		{
			if (list_9 != null)
			{
				for (int i = 0; i < list_9.Count; i++)
				{
					List<(double, double)> list2 = list_9[i];
					if (list2 != null && list2.Count >= 3)
					{
						double num = list2.Min(((double X, double Y) item) => item.X);
						double num2 = list2.Max(((double X, double Y) item) => item.X);
						double num3 = list2.Min(((double X, double Y) item) => item.Y);
						double num4 = list2.Max(((double X, double Y) item) => item.Y);
						bool flag = num4 - num3 >= num2 - num;
						bool flag2 = ((!(string_2 == "X")) ? (!flag) : flag);
						if (bool_28 || flag2)
						{
							double val = ((!(string_2 == "X")) ? num : num3);
							double val2 = ((!(string_2 == "X")) ? num2 : num4);
							double num5 = ((!(string_2 == "X")) ? num3 : num);
							double num6 = ((!(string_2 == "X")) ? num4 : num2);
							double num7 = Math.Max(1.0, num6 - num5);
							double num8 = Math.Max(50.0, num7 * 0.35);
							if (!(double_14 < num5 - num8) && !(double_14 > num6 + num8))
							{
								double num9 = Math.Max(double_15, val);
								double num10 = Math.Min(double_16, val2);
								if (!(num10 - num9 < 50.0))
								{
									ib3ZriXbUwu.Add(new ryOAitZwVoNhCLlJB1IB
									{
										Id = $"{value}:{i}",
										MinAlong = num9,
										MaxAlong = num10
									});
								}
							}
						}
					}
				}
			}
		}
	}

	private string saNHgYlxxUv(SlabDetailingSlab slabDetailingSlab_3, string string_2, double double_14, double double_15, double double_16)
	{
		return (from item in dN6HgFelQSs(slabDetailingSlab_3, string_2, double_14, double_15, double_16)
			where item.Id.StartsWith("Beam:", StringComparison.Ordinal)
			orderby item.MaxAlong - item.MinAlong descending
			select item.Id).FirstOrDefault() ?? string.Empty;
	}

	private void KWiHgdaweHQ(SlabDetailingSlab slabDetailingSlab_3)
	{
		foreach (SlabTopRebarZone item in slabDetailingSlab_3.TopRebarZones.Where((SlabTopRebarZone item) => !item.IsBridgedSkip))
		{
			string text = string.Join(",", item.ConnectedPanels.OrderBy((string item) => item, StringComparer.Ordinal));
			item.StableKey = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}:{3}|{4}:{5}|{6:F1}|{7:F1}|{8:F1}|{9:F1}", item.Direction, text, item.SourceStartPanelMark, item.SourceStartSide, item.SourceEndPanelMark, item.SourceEndSide, item.StartCoord, item.EndCoord, item.MinAlongRebar, item.MaxAlongRebar);
			item.ZoneId = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3:F1}|{4:F1}|{5:F1}|{6:F1}", item.SupportId, item.Direction, text, item.StartCoord, item.EndCoord, item.MinAlongRebar, item.MaxAlongRebar);
		}
	}

	private void Cw9HgpWNjlx(SlabDetailingSlab slabDetailingSlab_3)
	{
		foreach (var ae7ZrNHcOiV in slabDetailingSlab_3.Panels.Where((SlabPanel panel) => panel.FullSpanTargets != null).SelectMany((SlabPanel panel) => panel.FullSpanTargets.Select((SlabEdgeLink target) => new
		{
			SourcePanel = panel,
			Target = target
		})).ToList())
		{
			SlabEdgeLink uHMZrcBxvhk = ae7ZrNHcOiV.Target;
			SlabTopRebarZone slabTopRebarZone2 = null;
			if (!string.IsNullOrEmpty(uHMZrcBxvhk.SourceZoneKey))
			{
				slabTopRebarZone2 = slabDetailingSlab_3.TopRebarZones.FirstOrDefault((SlabTopRebarZone item) => !item.IsBridgedSkip && item.StableKey == uHMZrcBxvhk.SourceZoneKey);
			}
			if (slabTopRebarZone2 == null)
			{
				slabTopRebarZone2 = (from candidate in slabDetailingSlab_3.TopRebarZones.Where((SlabTopRebarZone candidate) =>
					{
						if (candidate.IsBridgedSkip)
						{
							return false;
						}
						if (uHMZrcBxvhk.SourceAtStart)
						{
							if (candidate.SourceStartPanelMark == ae7ZrNHcOiV.SourcePanel.Mark)
							{
								return candidate.SourceStartSide == uHMZrcBxvhk.SourceSide;
							}
							return false;
						}
						return candidate.SourceEndPanelMark == ae7ZrNHcOiV.SourcePanel.Mark && candidate.SourceEndSide == uHMZrcBxvhk.SourceSide;
					})
					orderby Math.Abs((uHMZrcBxvhk.SourceAtStart ? candidate.StartCoord : candidate.EndCoord) - uHMZrcBxvhk.SourceCoordinate)
					select candidate).FirstOrDefault();
			}
			if (slabTopRebarZone2 == null)
			{
				continue;
			}
			uHMZrcBxvhk.SourceZoneKey = slabTopRebarZone2.StableKey;
			bool bool_;
			if (!(bool_ = slabTopRebarZone2.Direction == "X") && slabTopRebarZone2.Direction != "Y")
			{
				continue;
			}
			double? num = QCmHgz830JI(slabDetailingSlab_3, uHMZrcBxvhk, bool_);
			if (!num.HasValue)
			{
				continue;
			}
			aGkHgt0cd8b(slabDetailingSlab_3, slabTopRebarZone2, uHMZrcBxvhk, bool_);
			if (!(uHMZrcBxvhk.SourceSegmentEnd - uHMZrcBxvhk.SourceSegmentStart < 50.0))
			{
				slabTopRebarZone2.StartCoord = uHMZrcBxvhk.SourceSegmentStart;
				slabTopRebarZone2.EndCoord = uHMZrcBxvhk.SourceSegmentEnd;
				slabTopRebarZone2.BridgedStartCoord = null;
				slabTopRebarZone2.BridgedEndCoord = null;
			}
			if (!uHMZrcBxvhk.SourceAtStart)
			{
				if (num.Value <= slabTopRebarZone2.StartCoord + 50.0)
				{
					continue;
				}
				slabTopRebarZone2.EndCoord = num.Value;
			}
			else
			{
				if (num.Value >= slabTopRebarZone2.EndCoord - 50.0)
				{
					continue;
				}
				slabTopRebarZone2.StartCoord = num.Value;
			}
			slabTopRebarZone2.IsManualSpan = true;
			slabTopRebarZone2.IsBridging = true;
			slabTopRebarZone2.ZoneVertices = uZNHaVjEEAM(slabTopRebarZone2.Direction, slabTopRebarZone2.StartCoord, slabTopRebarZone2.EndCoord, slabTopRebarZone2.MinAlongRebar, slabTopRebarZone2.MaxAlongRebar);
		}
	}

	private void aGkHgt0cd8b(SlabDetailingSlab slabDetailingSlab_3, SlabTopRebarZone slabTopRebarZone_0, SlabEdgeLink slabEdgeLink_0, bool bool_28)
	{
		if (!(slabEdgeLink_0.SourceSegmentEnd - slabEdgeLink_0.SourceSegmentStart >= 50.0))
		{
			return;
		}
		double num = slabTopRebarZone_0.MaxAlongRebar - slabTopRebarZone_0.MinAlongRebar;
		foreach (SlabTopRebarZone topRebarZone in slabDetailingSlab_3.TopRebarZones)
		{
			if (topRebarZone == slabTopRebarZone_0 || topRebarZone.IsBridgedSkip || !string.Equals(topRebarZone.Direction, slabTopRebarZone_0.Direction, StringComparison.Ordinal))
			{
				continue;
			}
			double num2 = (topRebarZone.MinAlongRebar + topRebarZone.MaxAlongRebar) / 2.0;
			double num3 = topRebarZone.MaxAlongRebar - topRebarZone.MinAlongRebar;
			if (!(Math.Abs(num2 - slabEdgeLink_0.SourceFixedCoordinate) > 2.0) && !(Math.Abs(num3 - num) > 2.0))
			{
				double fadZrZrMIgN = topRebarZone.BridgedStartCoord ?? topRebarZone.StartCoord;
				double VyjZrPn2op4 = topRebarZone.BridgedEndCoord ?? topRebarZone.EndCoord;
				if (S2fHqBs80YE(num2, fadZrZrMIgN, VyjZrPn2op4, bool_28, slabDetailingSlab_3, topRebarZone.IsBridging).Any(((double Start, double End) segment) => !(Math.Abs(Math.Max(segment.Start, fadZrZrMIgN) - slabEdgeLink_0.SourceSegmentStart) > 2.0) && Math.Abs(Math.Min(segment.End, VyjZrPn2op4) - slabEdgeLink_0.SourceSegmentEnd) <= 2.0))
				{
					topRebarZone.IsBridgedSkip = true;
					LogHelper.Log($"[FULL SPAN] Bo zone trung {topRebarZone.StableKey} tai {slabEdgeLink_0.SourceFixedCoordinate:F0}, doan=[{slabEdgeLink_0.SourceSegmentStart:F0},{slabEdgeLink_0.SourceSegmentEnd:F0}].");
				}
			}
		}
	}

	private double? QCmHgz830JI(SlabDetailingSlab slabDetailingSlab_3, SlabEdgeLink slabEdgeLink_0, bool bool_28)
	{
		List<(double, double)> list = null;
		if (!string.Equals(slabEdgeLink_0.TargetKind, "Beam", StringComparison.OrdinalIgnoreCase))
		{
			list = slabDetailingSlab_3.Panels.FirstOrDefault((SlabPanel item) => item.Mark == slabEdgeLink_0.TargetPanelMark)?.BoundaryVertices;
		}
		else if (slabDetailingSlab_3.BeamGeometries != null && slabEdgeLink_0.TargetGeometryIndex >= 0 && slabEdgeLink_0.TargetGeometryIndex < slabDetailingSlab_3.BeamGeometries.Count)
		{
			list = slabDetailingSlab_3.BeamGeometries[slabEdgeLink_0.TargetGeometryIndex];
		}
		if (list == null || list.Count < 2 || slabEdgeLink_0.TargetEdgeIndex < 0 || slabEdgeLink_0.TargetEdgeIndex >= list.Count)
		{
			return null;
		}
		(double, double) tuple = list[slabEdgeLink_0.TargetEdgeIndex];
		(double, double) tuple2 = list[(slabEdgeLink_0.TargetEdgeIndex + 1) % list.Count];
		double num = ((!bool_28) ? ((tuple.Item2 + tuple2.Item2) / 2.0) : ((tuple.Item1 + tuple2.Item1) / 2.0));
		double num2 = Math.Sign(slabEdgeLink_0.SourceCoordinate - num);
		if (num2 != 0.0)
		{
			return num + num2 * slabDetailingSlab_3.EffectiveCoverAnchor;
		}
		return num;
	}

	private static List<(double, double)> uZNHaVjEEAM(string string_2, double double_14, double double_15, double double_16, double double_17)
	{
		if (string_2 == "X")
		{
			return new List<(double, double)>
			{
				(double_14, double_16),
				(double_15, double_16),
				(double_15, double_17),
				(double_14, double_17)
			};
		}
		return new List<(double, double)>
		{
			(double_16, double_14),
			(double_17, double_14),
			(double_17, double_15),
			(double_16, double_15)
		};
	}

	private bool f2iHanfLFFK(SlabPanel slabPanel_0, int int_7, string string_2)
	{
		if (slabPanel_0.BoundaryVertices == null || int_7 >= slabPanel_0.BoundaryVertices.Count)
		{
			return false;
		}
		List<(double, double)> boundaryVertices = slabPanel_0.BoundaryVertices;
		(double, double) tuple = boundaryVertices[int_7];
		(double, double) tuple2 = boundaryVertices[(int_7 + 1) % boundaryVertices.Count];
		double num = boundaryVertices.Min(((double X, double Y) v) => v.X);
		double num2 = boundaryVertices.Max(((double X, double Y) v) => v.X);
		double num3 = boundaryVertices.Min(((double X, double Y) v) => v.Y);
		double num4 = boundaryVertices.Max(((double X, double Y) v) => v.Y);
		switch (string_2)
		{
		case "Right":
			if (Math.Abs(tuple.Item1 - num2) >= 100.0)
			{
				return false;
			}
			return Math.Abs(tuple2.Item1 - num2) < 100.0;
		case "Bottom":
			if (Math.Abs(tuple.Item2 - num3) >= 100.0)
			{
				return false;
			}
			return Math.Abs(tuple2.Item2 - num3) < 100.0;
		case "Left":
			if (!(Math.Abs(tuple.Item1 - num) < 100.0))
			{
				return false;
			}
			return Math.Abs(tuple2.Item1 - num) < 100.0;
		default:
			return false;
		case "Top":
			if (!(Math.Abs(tuple.Item2 - num4) < 100.0))
			{
				return false;
			}
			return Math.Abs(tuple2.Item2 - num4) < 100.0;
		}
	}

	private void QKoHasSCIGq(SlabDetailingSlab slabDetailingSlab_3, SlabPanel slabPanel_0, int int_7, double double_14, double double_15)
	{
		List<(double, double)> boundaryVertices = slabPanel_0.BoundaryVertices;
		(double, double) tuple = boundaryVertices[int_7];
		(double, double) tuple2 = boundaryVertices[(int_7 + 1) % boundaryVertices.Count];
		double num = tuple2.Item1 - tuple.Item1;
		double num2 = tuple2.Item2 - tuple.Item2;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1.0)
		{
			num /= num3;
			num2 /= num3;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			for (int i = 0; i < boundaryVertices.Count; i++)
			{
				(double, double) tuple3 = boundaryVertices[i];
				(double, double) tuple4 = boundaryVertices[(i + 1) % boundaryVertices.Count];
				num6 += (tuple4.Item1 - tuple3.Item1) * (tuple4.Item2 + tuple3.Item2);
			}
			double num7 = ((!(num6 <= 0.0)) ? (-1.0) : 1.0);
			num4 = num7 * (0.0 - num2);
			num5 = num7 * num;
			SlabTopRebarZone slabTopRebarZone2 = new SlabTopRebarZone
			{
				IsBridging = false,
				Direction = "Custom",
				ConnectedPanels = new List<string> { slabPanel_0.Mark },
				EdgeDirX = num,
				EdgeDirY = num2,
				EdgeStart = (X: tuple.Item1 + double_15 * num, Y: tuple.Item2 + double_15 * num2),
				EdgeEnd = (X: tuple2.Item1 - double_15 * num, Y: tuple2.Item2 - double_15 * num2),
				ZoneVertices = new List<(double, double)>
				{
					(tuple.Item1 + double_15 * num, tuple.Item2 + double_15 * num2),
					(tuple2.Item1 - double_15 * num, tuple2.Item2 - double_15 * num2),
					(tuple2.Item1 - double_15 * num + num4 * double_14, tuple2.Item2 - double_15 * num2 + num5 * double_14),
					(tuple.Item1 + double_15 * num + num4 * double_14, tuple.Item2 + double_15 * num2 + num5 * double_14)
				}
			};
			slabTopRebarZone2.MinAlongRebar = 0.0;
			slabTopRebarZone2.MaxAlongRebar = num3 - 2.0 * double_15;
			slabDetailingSlab_3.TopRebarZones.Add(slabTopRebarZone2);
		}
	}

	private void Ro8HaH0Wlmn(SlabDetailingSlab slabDetailingSlab_3, SlabPanel slabPanel_0, string string_2, double double_14, double double_15, double double_16, double double_17, string string_3, double double_18, string string_4)
	{
		if (!(double_15 >= double_14))
		{
			double num = double_15;
			double_15 = double_14;
			double_14 = num;
		}
		if (!(double_17 >= double_16))
		{
			double num2 = double_17;
			double_17 = double_16;
			double_16 = num2;
		}
		SlabTopRebarZone slabTopRebarZone2 = new SlabTopRebarZone
		{
			IsBridging = false,
			IsManualSpan = false,
			SourceStartPanelMark = slabPanel_0.Mark,
			SourceStartSide = string_2,
			SourceEndPanelMark = slabPanel_0.Mark,
			SourceEndSide = string_2,
			SupportId = (string_4 ?? ""),
			Direction = string_3,
			ConnectedPanels = new List<string> { slabPanel_0.Mark },
			ZoneVertices = new List<(double, double)>
			{
				(double_14, double_16),
				(double_15, double_16),
				(double_15, double_17),
				(double_14, double_17)
			}
		};
		if (string_3 == "X")
		{
			slabTopRebarZone2.StartCoord = double_14;
			slabTopRebarZone2.EndCoord = double_15;
			slabTopRebarZone2.MinAlongRebar = double_16;
			slabTopRebarZone2.MaxAlongRebar = double_17;
		}
		else
		{
			slabTopRebarZone2.StartCoord = double_16;
			slabTopRebarZone2.EndCoord = double_17;
			slabTopRebarZone2.MinAlongRebar = double_14;
			slabTopRebarZone2.MaxAlongRebar = double_15;
		}
		slabDetailingSlab_3.TopRebarZones.Add(slabTopRebarZone2);
	}

	private void bVtHaUnfqqS(SlabDetailingSlab slabDetailingSlab_3)
	{
		List<SlabTopRebarZone> list = slabDetailingSlab_3.TopRebarZones.ToList();
		List<SlabTopRebarZone> list2 = new List<SlabTopRebarZone>();
		List<SlabTopRebarZone> list3 = new List<SlabTopRebarZone>();
		Dictionary<SlabTopRebarZone, List<(double, double)>> xtlZrbDeRgG = new Dictionary<SlabTopRebarZone, List<(double, double)>>();
		HashSet<string> hashSet = new HashSet<string>();
		LogHelper.Log($"[BRIDGE] Start support-based: {list.Count} source zone(s).");
		foreach (SlabTopRebarZone item in list)
		{
			item.IsBridging = false;
			item.IsBridgedSkip = false;
			item.BridgedStartCoord = null;
			item.BridgedEndCoord = null;
		}
		for (int i = 0; i < (slabDetailingSlab_3.BeamGeometries?.Count ?? 0); i++)
		{
			List<(double, double)> list4 = slabDetailingSlab_3.BeamGeometries[i];
			if (list4 == null || list4.Count < 3)
			{
				continue;
			}
			double num = list4.Min(((double X, double Y) point) => point.X);
			double num2 = list4.Max(((double X, double Y) point) => point.X);
			double num3 = list4.Min(((double X, double Y) point) => point.Y);
			double num4 = list4.Max(((double X, double Y) point) => point.Y);
			bool flag;
			string text = ((flag = num2 - num > num4 - num3) ? "Y" : "X");
			double val = (flag ? (num4 - num3) : (num2 - num));
			double num5 = Math.Max(100.0, val);
			List<SlabTopRebarZone> list5 = new List<SlabTopRebarZone>();
			List<SlabTopRebarZone> list6 = new List<SlabTopRebarZone>();
			foreach (SlabTopRebarZone item2 in list)
			{
				if (item2.Direction != text)
				{
					continue;
				}
				bool num6;
				if (flag)
				{
					if (item2.MaxAlongRebar <= num + 10.0)
					{
						continue;
					}
					num6 = item2.MinAlongRebar < num2 - 10.0;
				}
				else
				{
					if (item2.MaxAlongRebar <= num3 + 10.0)
					{
						continue;
					}
					num6 = item2.MinAlongRebar < num4 - 10.0;
				}
				if (!num6)
				{
					continue;
				}
				if (!flag)
				{
					if (!(item2.SourceStartSide == "Right") || Math.Abs(item2.EndCoord - num) > num5)
					{
						if (item2.SourceStartSide == "Left" && Math.Abs(item2.StartCoord - num2) <= num5)
						{
							list6.Add(item2);
						}
					}
					else
					{
						list5.Add(item2);
					}
				}
				else if (!(item2.SourceStartSide == "Top") || !(Math.Abs(item2.EndCoord - num3) <= num5))
				{
					if (item2.SourceStartSide == "Bottom" && Math.Abs(item2.StartCoord - num4) <= num5)
					{
						list6.Add(item2);
					}
				}
				else
				{
					list5.Add(item2);
				}
			}
			foreach (SlabTopRebarZone MckZrBFKDnQ in list5)
			{
				foreach (SlabTopRebarZone GD9ZrwONyb7 in list6)
				{
					double num7 = Math.Max(MckZrBFKDnQ.MinAlongRebar, GD9ZrwONyb7.MinAlongRebar);
					double num8 = Math.Min(MckZrBFKDnQ.MaxAlongRebar, GD9ZrwONyb7.MaxAlongRebar);
					if (num8 - num7 < 50.0)
					{
						continue;
					}
					SlabPanel slabPanel2 = slabDetailingSlab_3.Panels.FirstOrDefault((SlabPanel panel) => panel.Mark == MckZrBFKDnQ.ConnectedPanels.FirstOrDefault());
					SlabPanel slabPanel3 = slabDetailingSlab_3.Panels.FirstOrDefault((SlabPanel panel) => panel.Mark == GD9ZrwONyb7.ConnectedPanels.FirstOrDefault());
					if (slabPanel2 != null && slabPanel3 != null)
					{
						double num9 = ((slabDetailingSlab_3.SplitThreshold <= 0.0) ? 100.0 : slabDetailingSlab_3.SplitThreshold);
						if (Math.Abs(slabPanel2.ElevationTop - slabPanel3.ElevationTop) > num9)
						{
							continue;
						}
					}
					double num10 = Math.Min(MckZrBFKDnQ.StartCoord, GD9ZrwONyb7.StartCoord);
					double num11 = Math.Max(MckZrBFKDnQ.EndCoord, GD9ZrwONyb7.EndCoord);
					string text2 = $"Beam:{i}";
					string text3 = string.Format(CultureInfo.InvariantCulture, "{0}:{1:F0}:{2:F0}:{3:F0}:{4:F0}", text, Math.Round(num10), Math.Round(num11), Math.Round(num7), Math.Round(num8));
					if (hashSet.Add(text3))
					{
						list2.Add(new SlabTopRebarZone
						{
							IsBridging = true,
							SupportId = text2,
							Direction = text,
							StartCoord = num10,
							EndCoord = num11,
							SourceStartPanelMark = MckZrBFKDnQ.SourceStartPanelMark,
							SourceStartSide = MckZrBFKDnQ.SourceStartSide,
							SourceEndPanelMark = GD9ZrwONyb7.SourceEndPanelMark,
							SourceEndSide = GD9ZrwONyb7.SourceEndSide,
							MinAlongRebar = num7,
							MaxAlongRebar = num8,
							ConnectedPanels = MckZrBFKDnQ.ConnectedPanels.Concat(GD9ZrwONyb7.ConnectedPanels).Distinct().ToList(),
							ZoneVertices = Jj0Ha6lEUBR(text, num10, num11, num7, num8)
						});
						TheHawSttRD(MckZrBFKDnQ, num7, num8);
						TheHawSttRD(GD9ZrwONyb7, num7, num8);
					}
					else
					{
						TheHawSttRD(MckZrBFKDnQ, num7, num8);
						TheHawSttRD(GD9ZrwONyb7, num7, num8);
						LogHelper.Log($"[BRIDGE] Bo vung trung: {text3} (tu {text2}, panels {string.Join("+", MckZrBFKDnQ.ConnectedPanels)}/{string.Join("+", GD9ZrwONyb7.ConnectedPanels)}).");
					}
				}
			}
		}
		foreach (KeyValuePair<SlabTopRebarZone, List<(double, double)>> item3 in xtlZrbDeRgG)
		{
			SlabTopRebarZone key = item3.Key;
			key.IsBridgedSkip = true;
			foreach (var item4 in OyZHaQt4VQ9(key.MinAlongRebar, key.MaxAlongRebar, item3.Value))
			{
				if (!(item4.Item2 - item4.Item1 < 50.0))
				{
					list3.Add(new SlabTopRebarZone
					{
						SupportId = key.SupportId,
						Direction = key.Direction,
						StartCoord = key.StartCoord,
						EndCoord = key.EndCoord,
						SourceStartPanelMark = key.SourceStartPanelMark,
						SourceStartSide = key.SourceStartSide,
						SourceEndPanelMark = key.SourceEndPanelMark,
						SourceEndSide = key.SourceEndSide,
						MinAlongRebar = item4.Item1,
						MaxAlongRebar = item4.Item2,
						ConnectedPanels = key.ConnectedPanels.ToList(),
						ZoneVertices = Jj0Ha6lEUBR(key.Direction, key.StartCoord, key.EndCoord, item4.Item1, item4.Item2)
					});
				}
			}
		}
		LogHelper.Log($"[BRIDGE] Finished: {list2.Count} bridged zone(s) created.");
		slabDetailingSlab_3.TopRebarZones.AddRange(list2);
		slabDetailingSlab_3.TopRebarZones.AddRange(list3);
		void TheHawSttRD(object object_5, double double_14, double double_15)
		{
			if (!xtlZrbDeRgG.TryGetValue((SlabTopRebarZone)object_5, out var value))
			{
				value = new List<(double, double)>();
				xtlZrbDeRgG[(SlabTopRebarZone)object_5] = value;
			}
			value.Add((double_14, double_15));
		}
	}

	private bool wQeHaLobScV(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, bool bool_28, bool bool_29, double double_16)
	{
		if (double_16 <= 0.0)
		{
			double num = double_14 + (bool_29 ? (-50.0) : 50.0);
			double fFiZrr8T5yQ = ((!bool_28) ? double_15 : num);
			double MJDZrXKGwuT = (bool_28 ? double_15 : num);
			if (slabDetailingSlab_3.BeamGeometries != null && slabDetailingSlab_3.BeamGeometries.Any((List<(double X, double Y)> beam) => SlabGeometryHelper.mLLnF6i8R1h(fFiZrr8T5yQ, MJDZrXKGwuT, beam)))
			{
				return true;
			}
			if (slabDetailingSlab_3.ColumnGeometries == null)
			{
				return false;
			}
			return slabDetailingSlab_3.ColumnGeometries.Any((List<(double X, double Y)> column) => SlabGeometryHelper.mLLnF6i8R1h(fFiZrr8T5yQ, MJDZrXKGwuT, column));
		}
		return true;
	}

	private double WRwHaCgVZZL(SlabDetailingSlab slabDetailingSlab_3, SlabTopRebarZone slabTopRebarZone_0, SlabRebarSetItem slabRebarSetItem_0, bool bool_28, double double_14, double double_15, bool bool_29, double double_16)
	{
		if (slabRebarSetItem_0.HookLength <= 0.0)
		{
			SlabEdgeLink slabEdgeLink = null;
			if (slabTopRebarZone_0.IsManualSpan)
			{
				slabEdgeLink = slabDetailingSlab_3.Panels.Where((SlabPanel panel) => panel.FullSpanTargets != null).SelectMany((SlabPanel panel) => panel.FullSpanTargets).FirstOrDefault((SlabEdgeLink target) => target.SourceAtStart == bool_28 && !string.IsNullOrEmpty(target.SourceZoneKey) && string.Equals(target.SourceZoneKey, slabTopRebarZone_0.StableKey, StringComparison.Ordinal));
			}
			if (slabEdgeLink == null)
			{
				if (!slabTopRebarZone_0.IsBridging || slabTopRebarZone_0.IsManualSpan)
				{
					string text = ((!bool_28) ? slabTopRebarZone_0.SourceEndSide : slabTopRebarZone_0.SourceStartSide);
					if ((!bool_28 || (!(text == "Left") && !(text == "Bottom"))) && (bool_28 || (!(text == "Right") && !(text == "Top"))))
					{
						return slabDetailingSlab_3.BendLengthB;
					}
					if (!wQeHaLobScV(slabDetailingSlab_3, double_14, double_15, bool_29, bool_28, double_16))
					{
						return slabDetailingSlab_3.BendLengthB;
					}
					return slabDetailingSlab_3.BendLengthA;
				}
				return slabDetailingSlab_3.BendLengthB;
			}
			if (!string.Equals(slabEdgeLink.TargetKind, "Beam", StringComparison.OrdinalIgnoreCase))
			{
				return slabDetailingSlab_3.BendLengthB;
			}
			return slabDetailingSlab_3.BendLengthA;
		}
		return slabRebarSetItem_0.HookLength;
	}

	private void sJQHai7Tkuw(SlabDetailingSlab slabDetailingSlab_3, Element element_1)
	{
		LogHelper.Log("CreateTopRebar Started for " + slabDetailingSlab_3.LevelName + ".");
		if (slabDetailingSlab_3.TopRebarZones.Count == 0)
		{
			return;
		}
		double double_ = slabDetailingSlab_3.EffectiveCoverTop.UkxndTOb2wG();
		double double_2 = slabDetailingSlab_3.Thickness.UkxndTOb2wG();
		XYZ basePoint = slabDetailingSlab_3.BasePoint;
		double num = slabDetailingSlab_3.BoundaryVertices.Min(((double X, double Y) p) => p.X);
		double num2 = slabDetailingSlab_3.BoundaryVertices.Max(((double X, double Y) p) => p.X);
		double num3 = slabDetailingSlab_3.BoundaryVertices.Min(((double X, double Y) p) => p.Y);
		double num4 = slabDetailingSlab_3.BoundaryVertices.Max(((double X, double Y) p) => p.Y);
		(double, double) tuple = MM7HgExPZ04(slabDetailingSlab_3);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		List<aqKp2NZwU7rEg6eaA58g> list_ = new List<aqKp2NZwU7rEg6eaA58g>();
		foreach (SlabTopRebarZone NkQZry7SmGQ in slabDetailingSlab_3.TopRebarZones)
		{
			if (!(NkQZry7SmGQ.Direction == "Custom"))
			{
				if (!NkQZry7SmGQ.IsBridgedSkip)
				{
					if (!KsxHgUEkLER(slabDetailingSlab_3, NkQZry7SmGQ))
					{
						SlabRebarSetItem slabRebarSetItem = slabDetailingSlab_3.RebarSets.FirstOrDefault((SlabRebarSetItem s) => s.Layer == SlabRebarLayer.TopAdd && s.Direction == NkQZry7SmGQ.Direction);
						if (slabRebarSetItem != null)
						{
							RebarBarType rebarBarType_ = vw8Hgq8c1mQ(slabRebarSetItem.Diameter);
							double spacing = slabRebarSetItem.Spacing;
							Dictionary<string, (List<double>, double, double, double, double)> dictionary = new Dictionary<string, (List<double>, double, double, double, double)>();
							if (NkQZry7SmGQ.Direction == "X")
							{
								double num5 = NkQZry7SmGQ.BridgedStartCoord ?? NkQZry7SmGQ.StartCoord;
								double num6 = NkQZry7SmGQ.BridgedEndCoord ?? NkQZry7SmGQ.EndCoord;
								double bNfZrWtVnfT;
								for (bNfZrWtVnfT = NkQZry7SmGQ.MinAlongRebar + slabRebarSetItem.Spacing / 2.0; bNfZrWtVnfT <= NkQZry7SmGQ.MaxAlongRebar; bNfZrWtVnfT += slabRebarSetItem.Spacing)
								{
									foreach (var item3 in S2fHqBs80YE(bNfZrWtVnfT, num5, num6, bool_28: true, slabDetailingSlab_3, NkQZry7SmGQ.IsBridging))
									{
										double num7 = Math.Max(item3.Item1, num5);
										double num8 = Math.Min(item3.Item2, num6);
										if (num8 - num7 < 50.0)
										{
											continue;
										}
										double num9 = JTSHqZXPbQW(slabDetailingSlab_3, num7, bool_28: true, bNfZrWtVnfT, bNfZrWtVnfT, bool_29: true);
										double num10 = JTSHqZXPbQW(slabDetailingSlab_3, num8, bool_28: true, bNfZrWtVnfT, bNfZrWtVnfT, bool_29: false);
										bool flag = false;
										if (num9 <= 0.0)
										{
											if (!(Math.Abs(num7 - num) >= 300.0))
											{
												num7 = num + slabDetailingSlab_3.EffectiveCoverAnchor;
											}
										}
										else
										{
											num7 = AmKHqRRNsg1(slabDetailingSlab_3, num7, bool_28: true, bNfZrWtVnfT, bool_29: true) + slabDetailingSlab_3.EffectiveCoverAnchor;
											flag = true;
										}
										if (!flag)
										{
											double double_3 = item3.Item1 - 50.0;
											if (slabDetailingSlab_3.BeamGeometries != null)
											{
												foreach (List<(double, double)> beamGeometry in slabDetailingSlab_3.BeamGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(double_3, bNfZrWtVnfT, beamGeometry))
													{
														flag = true;
														break;
													}
												}
											}
											if (!flag && slabDetailingSlab_3.ColumnGeometries != null)
											{
												foreach (List<(double, double)> columnGeometry in slabDetailingSlab_3.ColumnGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(double_3, bNfZrWtVnfT, columnGeometry))
													{
														flag = true;
														break;
													}
												}
											}
										}
										bool flag2 = false;
										if (num10 <= 0.0)
										{
											if (!(Math.Abs(num8 - num2) >= 300.0))
											{
												num8 = num2 - slabDetailingSlab_3.EffectiveCoverAnchor;
											}
										}
										else
										{
											num8 = AmKHqRRNsg1(slabDetailingSlab_3, num8, bool_28: true, bNfZrWtVnfT, bool_29: false) - slabDetailingSlab_3.EffectiveCoverAnchor;
											flag2 = true;
										}
										if (!flag2)
										{
											double double_4 = item3.Item2 + 50.0;
											if (slabDetailingSlab_3.BeamGeometries != null)
											{
												foreach (List<(double, double)> beamGeometry2 in slabDetailingSlab_3.BeamGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(double_4, bNfZrWtVnfT, beamGeometry2))
													{
														flag2 = true;
														break;
													}
												}
											}
											if (!flag2 && slabDetailingSlab_3.ColumnGeometries != null)
											{
												foreach (List<(double, double)> columnGeometry2 in slabDetailingSlab_3.ColumnGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(double_4, bNfZrWtVnfT, columnGeometry2))
													{
														flag2 = true;
														break;
													}
												}
											}
										}
										double num11 = WRwHaCgVZZL(slabDetailingSlab_3, NkQZry7SmGQ, slabRebarSetItem, bool_28: true, item3.Item1, bNfZrWtVnfT, bool_29: true, num9);
										double num12 = WRwHaCgVZZL(slabDetailingSlab_3, NkQZry7SmGQ, slabRebarSetItem, bool_28: false, item3.Item2, bNfZrWtVnfT, bool_29: true, num10);
										string value = JxVHg8WvdwS(slabDetailingSlab_3, num7, num8, bNfZrWtVnfT, bool_28: true, bool_29: true);
										string key = $"{num7:F1}_{num8:F1}_{num11:F1}_{num12:F1}_{value}";
										if (!dictionary.ContainsKey(key) || Math.Abs(bNfZrWtVnfT - dictionary[key].Item1.Last() - spacing) >= 1.0)
										{
											if (dictionary.ContainsKey(key))
											{
												double double_5 = (dictionary[key].Item2 + dictionary[key].Item3) / 2.0;
												double double_6 = dictionary[key].Item1[0];
												SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_5, double_6);
												XYZ xyz_ = ((slabPanel2 == null) ? basePoint : new XYZ(basePoint.X, basePoint.Y, slabPanel2.BaseElevation));
												QBeHae6e7Wo(element_1, xyz_, rebarBarType_, dictionary[key].Item2, dictionary[key].Item3, dictionary[key].Item1, bool_28: true, double_2, double_, spacing, slabDetailingSlab_3, dictionary[key].Item4, dictionary[key].Item5, item, CurrentInfoSettings.TagHatX);
												if (slabDetailingSlab_3.IsCreateTopAddDistribution)
												{
													mfAHajNSVmN(list_, slabDetailingSlab_3, element_1, xyz_, dictionary[key].Item2, dictionary[key].Item3, dictionary[key].Item1, bool_28: true, double_2, double_, rebarBarType_.XyyndMBU1Rg(), item, NkQZry7SmGQ, CurrentInfoSettings.TagDist);
												}
												dictionary.Remove(key);
											}
											dictionary[key] = (new List<double> { bNfZrWtVnfT }, num7, num8, num11, num12);
										}
										else
										{
											dictionary[key].Item1.Add(bNfZrWtVnfT);
										}
									}
									foreach (KeyValuePair<string, (List<double>, double, double, double, double)> item4 in dictionary.Where((KeyValuePair<string, (List<double> Coords, double Start, double End, double HookStart, double HookEnd)> kvp) => kvp.Value.Coords.Last() < bNfZrWtVnfT - 0.1).ToList())
									{
										double double_7 = (item4.Value.Item2 + item4.Value.Item3) / 2.0;
										double double_8 = item4.Value.Item1[0];
										SlabPanel slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_7, double_8);
										XYZ xyz_2 = ((slabPanel3 != null) ? new XYZ(basePoint.X, basePoint.Y, slabPanel3.BaseElevation) : basePoint);
										QBeHae6e7Wo(element_1, xyz_2, rebarBarType_, item4.Value.Item2, item4.Value.Item3, item4.Value.Item1, bool_28: true, double_2, double_, spacing, slabDetailingSlab_3, item4.Value.Item4, item4.Value.Item5, item, CurrentInfoSettings.TagHatX);
										if (slabDetailingSlab_3.IsCreateTopAddDistribution)
										{
											mfAHajNSVmN(list_, slabDetailingSlab_3, element_1, xyz_2, item4.Value.Item2, item4.Value.Item3, item4.Value.Item1, bool_28: true, double_2, double_, rebarBarType_.XyyndMBU1Rg(), item, NkQZry7SmGQ, CurrentInfoSettings.TagDist);
										}
										dictionary.Remove(item4.Key);
									}
								}
								foreach (KeyValuePair<string, (List<double>, double, double, double, double)> item5 in dictionary)
								{
									double double_9 = (item5.Value.Item2 + item5.Value.Item3) / 2.0;
									double double_10 = item5.Value.Item1[0];
									SlabPanel slabPanel4 = JFyHgS9DYPg(slabDetailingSlab_3, double_9, double_10);
									XYZ xyz_3 = ((slabPanel4 == null) ? basePoint : new XYZ(basePoint.X, basePoint.Y, slabPanel4.BaseElevation));
									QBeHae6e7Wo(element_1, xyz_3, rebarBarType_, item5.Value.Item2, item5.Value.Item3, item5.Value.Item1, bool_28: true, double_2, double_, spacing, slabDetailingSlab_3, item5.Value.Item4, item5.Value.Item5, item, CurrentInfoSettings.TagHatX);
									if (slabDetailingSlab_3.IsCreateTopAddDistribution)
									{
										mfAHajNSVmN(list_, slabDetailingSlab_3, element_1, xyz_3, item5.Value.Item2, item5.Value.Item3, item5.Value.Item1, bool_28: true, double_2, double_, rebarBarType_.XyyndMBU1Rg(), item, NkQZry7SmGQ, CurrentInfoSettings.TagDist);
									}
								}
							}
							else
							{
								if (!(NkQZry7SmGQ.Direction == "Y"))
								{
									continue;
								}
								double num13 = NkQZry7SmGQ.BridgedStartCoord ?? NkQZry7SmGQ.StartCoord;
								double num14 = NkQZry7SmGQ.BridgedEndCoord ?? NkQZry7SmGQ.EndCoord;
								double x;
								for (x = NkQZry7SmGQ.MinAlongRebar + slabRebarSetItem.Spacing / 2.0; x <= NkQZry7SmGQ.MaxAlongRebar; x += slabRebarSetItem.Spacing)
								{
									foreach (var item6 in S2fHqBs80YE(x, num13, num14, bool_28: false, slabDetailingSlab_3, NkQZry7SmGQ.IsBridging))
									{
										double num15 = Math.Max(item6.Item1, num13);
										double num16 = Math.Min(item6.Item2, num14);
										if (num16 - num15 < 50.0)
										{
											continue;
										}
										double num17 = JTSHqZXPbQW(slabDetailingSlab_3, num15, bool_28: false, x, x, bool_29: true);
										double num18 = JTSHqZXPbQW(slabDetailingSlab_3, num16, bool_28: false, x, x, bool_29: false);
										bool flag3 = false;
										if (num17 <= 0.0)
										{
											if (!(Math.Abs(num15 - num3) >= 300.0))
											{
												num15 = num3 + slabDetailingSlab_3.EffectiveCoverAnchor;
											}
										}
										else
										{
											num15 = AmKHqRRNsg1(slabDetailingSlab_3, num15, bool_28: false, x, bool_29: true) + slabDetailingSlab_3.EffectiveCoverAnchor;
											flag3 = true;
										}
										if (!flag3)
										{
											double double_11 = item6.Item1 - 50.0;
											if (slabDetailingSlab_3.BeamGeometries != null)
											{
												foreach (List<(double, double)> beamGeometry3 in slabDetailingSlab_3.BeamGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(x, double_11, beamGeometry3))
													{
														flag3 = true;
														break;
													}
												}
											}
											if (!flag3 && slabDetailingSlab_3.ColumnGeometries != null)
											{
												foreach (List<(double, double)> columnGeometry3 in slabDetailingSlab_3.ColumnGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(x, double_11, columnGeometry3))
													{
														flag3 = true;
														break;
													}
												}
											}
										}
										bool flag4 = false;
										if (!(num18 > 0.0))
										{
											if (!(Math.Abs(num16 - num4) >= 300.0))
											{
												num16 = num4 - slabDetailingSlab_3.EffectiveCoverAnchor;
											}
										}
										else
										{
											num16 = AmKHqRRNsg1(slabDetailingSlab_3, num16, bool_28: false, x, bool_29: false) - slabDetailingSlab_3.EffectiveCoverAnchor;
											flag4 = true;
										}
										if (!flag4)
										{
											double double_12 = item6.Item2 + 50.0;
											if (slabDetailingSlab_3.BeamGeometries != null)
											{
												foreach (List<(double, double)> beamGeometry4 in slabDetailingSlab_3.BeamGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(x, double_12, beamGeometry4))
													{
														flag4 = true;
														break;
													}
												}
											}
											if (!flag4 && slabDetailingSlab_3.ColumnGeometries != null)
											{
												foreach (List<(double, double)> columnGeometry4 in slabDetailingSlab_3.ColumnGeometries)
												{
													if (SlabGeometryHelper.mLLnF6i8R1h(x, double_12, columnGeometry4))
													{
														flag4 = true;
														break;
													}
												}
											}
										}
										double num19 = WRwHaCgVZZL(slabDetailingSlab_3, NkQZry7SmGQ, slabRebarSetItem, bool_28: true, item6.Item1, x, bool_29: false, num17);
										double num20 = WRwHaCgVZZL(slabDetailingSlab_3, NkQZry7SmGQ, slabRebarSetItem, bool_28: false, item6.Item2, x, bool_29: false, num18);
										string value2 = JxVHg8WvdwS(slabDetailingSlab_3, num15, num16, x, bool_28: false, bool_29: true);
										string key2 = $"{num15:F1}_{num16:F1}_{num19:F1}_{num20:F1}_{value2}";
										if (!dictionary.ContainsKey(key2) || Math.Abs(x - dictionary[key2].Item1.Last() - spacing) >= 1.0)
										{
											if (dictionary.ContainsKey(key2))
											{
												double double_13 = dictionary[key2].Item1[0];
												double double_14 = (dictionary[key2].Item2 + dictionary[key2].Item3) / 2.0;
												SlabPanel slabPanel5 = JFyHgS9DYPg(slabDetailingSlab_3, double_13, double_14);
												XYZ xyz_4 = ((slabPanel5 == null) ? basePoint : new XYZ(basePoint.X, basePoint.Y, slabPanel5.BaseElevation));
												QBeHae6e7Wo(element_1, xyz_4, rebarBarType_, dictionary[key2].Item2, dictionary[key2].Item3, dictionary[key2].Item1, bool_28: false, double_2, double_, spacing, slabDetailingSlab_3, dictionary[key2].Item4, dictionary[key2].Item5, item2, CurrentInfoSettings.TagHatY);
												if (slabDetailingSlab_3.IsCreateTopAddDistribution)
												{
													mfAHajNSVmN(list_, slabDetailingSlab_3, element_1, xyz_4, dictionary[key2].Item2, dictionary[key2].Item3, dictionary[key2].Item1, bool_28: false, double_2, double_, rebarBarType_.XyyndMBU1Rg(), item2, NkQZry7SmGQ, CurrentInfoSettings.TagDist);
												}
												dictionary.Remove(key2);
											}
											dictionary[key2] = (new List<double> { x }, num15, num16, num19, num20);
										}
										else
										{
											dictionary[key2].Item1.Add(x);
										}
									}
									foreach (KeyValuePair<string, (List<double>, double, double, double, double)> item7 in dictionary.Where((KeyValuePair<string, (List<double> Coords, double Start, double End, double HookStart, double HookEnd)> kvp) => kvp.Value.Coords.Last() < x - 0.1).ToList())
									{
										double double_15 = item7.Value.Item1[0];
										double double_16 = (item7.Value.Item2 + item7.Value.Item3) / 2.0;
										SlabPanel slabPanel6 = JFyHgS9DYPg(slabDetailingSlab_3, double_15, double_16);
										XYZ xyz_5 = ((slabPanel6 == null) ? basePoint : new XYZ(basePoint.X, basePoint.Y, slabPanel6.BaseElevation));
										QBeHae6e7Wo(element_1, xyz_5, rebarBarType_, item7.Value.Item2, item7.Value.Item3, item7.Value.Item1, bool_28: false, double_2, double_, spacing, slabDetailingSlab_3, item7.Value.Item4, item7.Value.Item5, item2, CurrentInfoSettings.TagHatY);
										if (slabDetailingSlab_3.IsCreateTopAddDistribution)
										{
											mfAHajNSVmN(list_, slabDetailingSlab_3, element_1, xyz_5, item7.Value.Item2, item7.Value.Item3, item7.Value.Item1, bool_28: false, double_2, double_, rebarBarType_.XyyndMBU1Rg(), item2, NkQZry7SmGQ, CurrentInfoSettings.TagDist);
										}
										dictionary.Remove(item7.Key);
									}
								}
								foreach (KeyValuePair<string, (List<double>, double, double, double, double)> item8 in dictionary)
								{
									double double_17 = item8.Value.Item1[0];
									double double_18 = (item8.Value.Item2 + item8.Value.Item3) / 2.0;
									SlabPanel slabPanel7 = JFyHgS9DYPg(slabDetailingSlab_3, double_17, double_18);
									XYZ xyz_6 = ((slabPanel7 != null) ? new XYZ(basePoint.X, basePoint.Y, slabPanel7.BaseElevation) : basePoint);
									QBeHae6e7Wo(element_1, xyz_6, rebarBarType_, item8.Value.Item2, item8.Value.Item3, item8.Value.Item1, bool_28: false, double_2, double_, spacing, slabDetailingSlab_3, item8.Value.Item4, item8.Value.Item5, item2, CurrentInfoSettings.TagHatY);
									if (slabDetailingSlab_3.IsCreateTopAddDistribution)
									{
										mfAHajNSVmN(list_, slabDetailingSlab_3, element_1, xyz_6, item8.Value.Item2, item8.Value.Item3, item8.Value.Item1, bool_28: false, double_2, double_, rebarBarType_.XyyndMBU1Rg(), item2, NkQZry7SmGQ, CurrentInfoSettings.TagDist);
									}
								}
							}
						}
						else
						{
							LogHelper.Log("    -> SKIP: No RebarSet for TopAdd+" + NkQZry7SmGQ.Direction);
						}
					}
					else
					{
						LogHelper.Log("    -> SKIP: User exclusion");
					}
				}
				else
				{
					LogHelper.Log("    -> SKIP: IsBridgedSkip=true");
				}
			}
			else
			{
				LogHelper.Log("    -> SKIP: Custom direction");
			}
		}
		hYnHaNfAcST(list_);
		LogHelper.Log("CreateTopRebar Finished for " + slabDetailingSlab_3.LevelName + ".");
	}

	private void QBeHae6e7Wo(Element element_1, XYZ xyz_0, RebarBarType rebarBarType_0, double double_14, double double_15, List<double> list_9, bool bool_28, double double_16, double double_17, double double_18, SlabDetailingSlab slabDetailingSlab_3, double double_19, double double_20, double double_21 = 0.0, string string_2 = "", RebarHookType rebarHookType_0 = null)
	{
		if (list_9.Count == 0)
		{
			return;
		}
		double num = list_9[0];
		double num2 = list_9[0];
		if (list_9.Count > 1)
		{
			num2 = list_9.Last();
		}
		List<(double, double, bool)> list = BdgHg5gTZ1v(slabDetailingSlab_3, double_14, double_15, num, bool_28, bool_29: true);
		if (list.Count <= 0)
		{
			double num3 = rebarBarType_0.XyyndMBU1Rg() / 2.0;
			double num4 = (num + num2) / 2.0;
			double num5 = ((!bool_28) ? num4 : ((double_14 + double_15) / 2.0));
			double num6 = ((!bool_28) ? ((double_14 + double_15) / 2.0) : num4);
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, num5, num6, xyz_0.Z);
			if (slabPanel2 == null)
			{
				foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
				{
					if (panel.BoundaryVertices != null && panel.BoundaryVertices.Count != 0)
					{
						double num7 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.X);
						double num8 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.X);
						double num9 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.Y);
						double num10 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.Y);
						double num11 = 100.0;
						if (num5 >= num7 - num11 && num5 <= num8 + num11 && num6 >= num9 - num11 && num6 <= num10 + num11 && panel.ElevationTop != 0.0)
						{
							slabPanel2 = panel;
							break;
						}
					}
				}
			}
			double double_22 = ((!bool_28) ? num4 : double_14);
			double double_23 = ((!bool_28) ? double_14 : num4);
			double double_24 = ((!bool_28) ? num4 : double_15);
			double double_25 = ((!bool_28) ? double_15 : num4);
			double num13;
			double num14;
			if (slabPanel2 == null)
			{
				double num12 = 0.0 - double_17 - num3 - double_21;
				num13 = xyz_0.Z + num12;
				num14 = xyz_0.Z + num12;
				LogHelper.Log($"CreateTopSetGroup: Fallback to relative Z (Flat). basePoint.Z={xyz_0.Z.swCnd3aqcXu():F0}mm");
			}
			else
			{
				double num15 = RjpHgWT7BJB(slabPanel2, double_22, double_23, bool_28: true).UkxndTOb2wG();
				double num16 = RjpHgWT7BJB(slabPanel2, double_24, double_25, bool_28: true).UkxndTOb2wG();
				num13 = num15 - double_17 - num3 - double_21;
				num14 = num16 - double_17 - num3 - double_21;
				LogHelper.Log($"CreateTopSetGroup: ABSOLUTE Z Sloped. Start={num13.swCnd3aqcXu():F0}mm, End={num14.swCnd3aqcXu():F0}mm");
			}
			XYZ xYZ;
			XYZ xYZ2;
			XYZ xyz_1;
			if (!bool_28)
			{
				xYZ = new XYZ(xyz_0.X + num.UkxndTOb2wG(), xyz_0.Y + double_14.UkxndTOb2wG(), num13);
				xYZ2 = new XYZ(xyz_0.X + num.UkxndTOb2wG(), xyz_0.Y + double_15.UkxndTOb2wG(), num14);
				xyz_1 = XYZ.BasisX;
			}
			else
			{
				xYZ = new XYZ(xyz_0.X + double_14.UkxndTOb2wG(), xyz_0.Y + num.UkxndTOb2wG(), num13);
				xYZ2 = new XYZ(xyz_0.X + double_15.UkxndTOb2wG(), xyz_0.Y + num.UkxndTOb2wG(), num14);
				xyz_1 = XYZ.BasisY;
			}
			LogHelper.Log($"  p1.Z={xYZ.Z.swCnd3aqcXu():F1}mm, p2.Z={xYZ2.Z.swCnd3aqcXu():F1}mm");
			double num17 = xYZ.DistanceTo(xYZ2);
			if (num17 >= 0.05)
			{
				List<Curve> list2 = new List<Curve>();
				double double_26 = double_19 - num3.swCnd3aqcXu();
				double double_27 = double_20 - num3.swCnd3aqcXu();
				if (!(double_26.UkxndTOb2wG() <= 0.05))
				{
					list2.Add(Line.CreateBound(xYZ - XYZ.BasisZ * double_26.UkxndTOb2wG(), xYZ));
				}
				list2.Add(Line.CreateBound(xYZ, xYZ2));
				if (!(double_27.UkxndTOb2wG() <= 0.05))
				{
					list2.Add(Line.CreateBound(xYZ2, xYZ2 - XYZ.BasisZ * double_27.UkxndTOb2wG()));
				}
				try
				{
					Rebar rebar = eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, rebarHookType_0, rebarHookType_0, element_1, xyz_1, list2, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right);
					if (rebar != null)
					{
						wBuHEcfwYMd.Add(rebar);
						QiEHa9ywP4Q(rebar, xYZ, xYZ2, bool_28, num, num2);
						if (!string.IsNullOrEmpty(string_2))
						{
							((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
						}
						LrBHg4rVt1M(rebar, element_1, bool_28: true, slabDetailingSlab_3.EffectiveCoverTop);
						if (list_9.Count > 1)
						{
							rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(double_18.UkxndTOb2wG(), (num2 - num).UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
					}
					return;
				}
				catch (Exception ex)
				{
					LogHelper.Log("CreateTopSetGroup error: " + ex.Message);
					return;
				}
			}
			LogHelper.Log($"Skipping rebar: main line too short ({num17.swCnd3aqcXu():F0}mm < 15mm)");
		}
		else
		{
			LogHelper.Log($"CreateTopSetGroup: Found {list.Count} transitions - using transition-aware shape");
			gpQHaMmb7uh(element_1, xyz_0, rebarBarType_0, double_14, double_15, num, num2, bool_28, double_16, double_17, slabDetailingSlab_3, double_18, double_19, double_20, double_21, string_2, rebarHookType_0);
		}
	}

	private double ibTHalrVwMe(SlabDetailingSlab slabDetailingSlab_3, double double_14, double double_15, double double_16, double double_17, double double_18, XYZ xyz_0, double double_19, double double_20, double double_21)
	{
		double value = double_18 + xyz_0.Z;
		SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, double_14, double_15, value, bool_28: true);
		if (slabPanel2 == null)
		{
			SlabPanel slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, double_16, double_17, value, bool_28: true);
			if (slabPanel3 == null)
			{
				return double_18;
			}
			double num = RjpHgWT7BJB(slabPanel3, double_16, double_17, bool_28: true).UkxndTOb2wG() - double_19 - double_20 - double_21 - xyz_0.Z;
			if (slabPanel3.SlopeNormal == null || !(Math.Abs(slabPanel3.SlopeNormal.Z) <= 0.999))
			{
				if (!(Math.Abs(num - double_18) <= 0.5.UkxndTOb2wG()))
				{
					LogHelper.Log($"[TOP-SEG] Doan ({double_14:F0},{double_15:F0})->({double_16:F0},{double_17:F0}) khong tra ra panel dau doan; panel cuoi {slabPanel3.Mark} lech {(num - double_18).swCnd3aqcXu():F1}mm nhung la panel phang nen giu doan nam ngang.");
				}
				return double_18;
			}
			return num;
		}
		double num2 = RjpHgWT7BJB(slabPanel2, double_14, double_15, bool_28: true).UkxndTOb2wG();
		double num3 = RjpHgWT7BJB(slabPanel2, double_16, double_17, bool_28: true).UkxndTOb2wG();
		return double_18 + (num3 - num2);
	}

	private void gpQHaMmb7uh(Element element_1, XYZ xyz_0, RebarBarType rebarBarType_0, double double_14, double double_15, double double_16, double double_17, bool bool_28, double double_18, double double_19, SlabDetailingSlab slabDetailingSlab_3, double double_20, double double_21, double double_22, double double_23 = 0.0, string string_2 = "", RebarHookType rebarHookType_0 = null)
	{
		LogHelper.Log($"CreateTopSetGroupWithTransitions - {string_2}: start={double_14:F0}, end={double_15:F0}, firstCoord={double_16:F0}, lastCoord={double_17:F0}, isX={bool_28}, stackingOffset={double_23.swCnd3aqcXu():F1}mm");
		List<(double, double, bool)> list = BdgHg5gTZ1v(slabDetailingSlab_3, double_14, double_15, double_16, bool_28, bool_29: true);
		double num = rebarBarType_0.XyyndMBU1Rg() / 2.0;
		double num2 = ((!bool_28) ? double_16 : double_14);
		double num3 = (bool_28 ? double_16 : double_14);
		SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, num2, num3);
		if (slabPanel2 == null)
		{
			double num4 = ((list.Count <= 0) ? double_15 : list[0].Item1);
			double num5 = (double_14 + num4) / 2.0;
			double num6 = (bool_28 ? num5 : double_16);
			double num7 = ((!bool_28) ? num5 : double_16);
			SlabPanel slabPanel3 = JFyHgS9DYPg(slabDetailingSlab_3, num6, num7);
			if (slabPanel3 != null)
			{
				slabPanel2 = slabPanel3;
				num2 = num6;
				num3 = num7;
				LogHelper.Log($"  StartPanel: diem dau ({((!bool_28) ? double_16 : double_14):F0}) nam ngoai san, do lai tai giua doan dau ({num5:F0}) -> {slabPanel3.Mark} (ElevTop={slabPanel3.ElevationTop:F0}mm).");
			}
		}
		double num8 = 0.0;
		if (slabPanel2 != null)
		{
			double num9 = RjpHgWT7BJB(slabPanel2, num2, num3, bool_28: true).UkxndTOb2wG() - double_19 - num - double_23;
			num8 = num9 - xyz_0.Z;
			LogHelper.Log($"  StartPanel found: {slabPanel2.Mark}. AbsZ={num9.swCnd3aqcXu():F1}mm, BasePointZ={xyz_0.Z.swCnd3aqcXu():F1}mm => currentZ={num8.swCnd3aqcXu():F1}mm (stackingOffset={double_23.swCnd3aqcXu():F1}mm)");
		}
		else
		{
			foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
			{
				if (panel.BoundaryVertices != null && panel.BoundaryVertices.Count != 0 && panel.ElevationTop != 0.0)
				{
					double num10 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.X);
					double num11 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.X);
					double num12 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.Y);
					double num13 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.Y);
					double num14 = 100.0;
					if (num2 >= num10 - num14 && num2 <= num11 + num14 && num3 >= num12 - num14 && !(num3 > num13 + num14))
					{
						slabPanel2 = panel;
						double num15 = RjpHgWT7BJB(slabPanel2, num2, num3, bool_28: true).UkxndTOb2wG() - double_19 - num - double_23;
						num8 = num15 - xyz_0.Z;
						LogHelper.Log($"  StartPanel found: {slabPanel2.Mark} (via bbox fallback). AbsZ={num15.swCnd3aqcXu():F1}mm, currentZ={num8.swCnd3aqcXu():F1}mm");
						break;
					}
				}
			}
			if (slabPanel2 == null)
			{
				double num16 = 0.0 - double_19 - num - double_23;
				double num17 = 0.0;
				if (list.Count > 0 && !list[0].Item3)
				{
					num17 = 0.0 - list[0].Item2.UkxndTOb2wG();
				}
				num8 = num16 + num17;
				LogHelper.Log($"  WARNING: StartPanel not found. Using fallback relative Z={num8.swCnd3aqcXu():F1}mm.");
			}
		}
		XYZ xyz_1 = ((!bool_28) ? XYZ.BasisX : XYZ.BasisY);
		List<List<Curve>> list2 = new List<List<Curve>>();
		List<Curve> list3 = new List<Curve>();
		list2.Add(list3);
		double num18 = double_21 - num.swCnd3aqcXu();
		double num19 = double_22 - num.swCnd3aqcXu();
		if (!(num18 <= 0.0))
		{
			XYZ endpoint = (bool_28 ? (xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8 - num18.UkxndTOb2wG())) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_14.UkxndTOb2wG(), num8 - num18.UkxndTOb2wG())));
			XYZ endpoint2 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_14.UkxndTOb2wG(), num8)) : (xyz_0 + new XYZ(double_14.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8)));
			list3.Add(Line.CreateBound(endpoint, endpoint2));
		}
		double num20 = double_14;
		foreach (var (num21, num22, flag) in list)
		{
			if (num22 <= 51.0)
			{
				(double, double, bool) tuple2 = sLPHgIXvgel(slabDetailingSlab_3, num21, double_16, bool_28, bool_29: true);
				double num23;
				double num24;
				if (tuple2.Item3)
				{
					(num23, num24, _) = tuple2;
					LogHelper.Log($"  Top Crank mapped to Overlap/Support Zone: {num23:F0} to {num24:F0} (width={num24 - num23:F0}mm)");
				}
				else
				{
					num23 = num21 - 50.0;
					num24 = num21 + 50.0;
				}
				if (!(num23 > num20 + 50.0))
				{
					num23 = num20;
				}
				if (!(num23 <= num20 + 50.0))
				{
					double double_24 = (bool_28 ? num20 : double_16);
					double double_25 = ((!bool_28) ? num20 : double_16);
					double double_26 = (bool_28 ? num23 : double_16);
					double double_27 = ((!bool_28) ? num23 : double_16);
					double z = num8;
					double num25 = num8;
					num25 = ibTHalrVwMe(slabDetailingSlab_3, double_24, double_25, double_26, double_27, num8, xyz_0, double_19, num, double_23);
					XYZ xYZ = (bool_28 ? (xyz_0 + new XYZ(num20.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num20.UkxndTOb2wG(), z)));
					XYZ xYZ2 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num23.UkxndTOb2wG(), num25)) : (xyz_0 + new XYZ(num23.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num25)));
					num8 = num25;
					if (xYZ.DistanceTo(xYZ2) > 0.01)
					{
						list3.Add(Line.CreateBound(xYZ, xYZ2));
					}
				}
				double double_28 = Math.Max(num23, num20);
				double num26 = Math.Min(num24, double_15);
				double num27 = ((((double_15 <= double_14) ? (-1.0) : 1.0) <= 0.0) ? (Math.Min(num26, num21) - 50.0) : (Math.Max(num26, num21) + 50.0));
				double double_29 = (bool_28 ? num27 : double_16);
				double double_30 = ((!bool_28) ? num27 : double_16);
				SlabPanel slabPanel4 = JFyHgS9DYPg(slabDetailingSlab_3, double_29, double_30, num8 + xyz_0.Z, bool_28: true);
				double num28;
				if (slabPanel4 != null)
				{
					num28 = slabPanel4.ElevationTop.UkxndTOb2wG() - double_19 - num - double_23 - xyz_0.Z;
				}
				else
				{
					num28 = ((!flag) ? (num8 + num22.UkxndTOb2wG()) : (num8 - num22.UkxndTOb2wG()));
				}
				LogHelper.Log($"  TopTransition at {num21:F0}: elevDiff={num22:F0}mm, isDropping={flag} -> newZ={num28.swCnd3aqcXu():F0}mm");
				XYZ xYZ3 = (bool_28 ? (xyz_0 + new XYZ(double_28.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_28.UkxndTOb2wG(), num8)));
				XYZ xYZ4 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num26.UkxndTOb2wG(), num28)) : (xyz_0 + new XYZ(num26.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num28)));
				if (!(xYZ3.DistanceTo(xYZ4) <= 0.01))
				{
					list3.Add(Line.CreateBound(xYZ3, xYZ4));
				}
				num8 = num28;
				num20 = num26;
				continue;
			}
			LogHelper.Log($"  Split Top Rebar at {num21:F0} due to ElevDiff {num22:F0}mm > 51mm");
			double num29 = num21;
			if (num29 <= num20 + 2.0)
			{
				num29 = num20;
			}
			if (num29 > num20)
			{
				double double_31 = ((!bool_28) ? double_16 : num20);
				double double_32 = (bool_28 ? double_16 : num20);
				double double_33 = (bool_28 ? num29 : double_16);
				double double_34 = (bool_28 ? double_16 : num29);
				double z2 = num8;
				double num30 = num8;
				num30 = ibTHalrVwMe(slabDetailingSlab_3, double_31, double_32, double_33, double_34, num8, xyz_0, double_19, num, double_23);
				XYZ xYZ5 = (bool_28 ? (xyz_0 + new XYZ(num20.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z2)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num20.UkxndTOb2wG(), z2)));
				XYZ xYZ6 = (bool_28 ? (xyz_0 + new XYZ(num29.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num30)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num29.UkxndTOb2wG(), num30)));
				num8 = num30;
				if (!(xYZ5.DistanceTo(xYZ6) <= 0.01))
				{
					list3.Add(Line.CreateBound(xYZ5, xYZ6));
				}
			}
			if (!(num19 <= 0.0))
			{
				XYZ endpoint3 = (bool_28 ? (xyz_0 + new XYZ(num29.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num29.UkxndTOb2wG(), num8)));
				XYZ endpoint4 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num29.UkxndTOb2wG(), num8 - num19.UkxndTOb2wG())) : (xyz_0 + new XYZ(num29.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8 - num19.UkxndTOb2wG())));
				list3.Add(Line.CreateBound(endpoint3, endpoint4));
			}
			list3 = new List<Curve>();
			list2.Add(list3);
			double num31 = ((double_15 <= double_14) ? (-1.0) : 1.0);
			double num32 = num21 + num31 * 100.0;
			double double_35 = ((!bool_28) ? double_16 : num32);
			double double_36 = ((!bool_28) ? num32 : double_16);
			SlabPanel slabPanel5 = JFyHgS9DYPg(slabDetailingSlab_3, double_35, double_36);
			if (slabPanel5 != null)
			{
				num8 = slabPanel5.ElevationTop.UkxndTOb2wG() - double_19 - num - double_23 - xyz_0.Z;
			}
			else
			{
				num8 = ((!flag) ? (num8 + num22.UkxndTOb2wG()) : (num8 - num22.UkxndTOb2wG()));
			}
			num20 = num21;
			if (num18 > 0.0)
			{
				XYZ endpoint5 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num20.UkxndTOb2wG(), num8 - num18.UkxndTOb2wG())) : (xyz_0 + new XYZ(num20.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8 - num18.UkxndTOb2wG())));
				XYZ endpoint6 = (bool_28 ? (xyz_0 + new XYZ(num20.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num20.UkxndTOb2wG(), num8)));
				list3.Add(Line.CreateBound(endpoint5, endpoint6));
			}
		}
		if (!(double_15 <= num20 + 10.0))
		{
			double double_37 = ((!bool_28) ? double_16 : num20);
			double double_38 = (bool_28 ? double_16 : num20);
			double double_39 = (bool_28 ? double_15 : double_16);
			double double_40 = (bool_28 ? double_16 : double_15);
			double z3 = num8;
			double num33 = num8;
			num33 = ibTHalrVwMe(slabDetailingSlab_3, double_37, double_38, double_39, double_40, num8, xyz_0, double_19, num, double_23);
			XYZ xYZ7 = (bool_28 ? (xyz_0 + new XYZ(num20.UkxndTOb2wG(), double_16.UkxndTOb2wG(), z3)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), num20.UkxndTOb2wG(), z3)));
			XYZ xYZ8 = (bool_28 ? (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num33)) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num33)));
			num8 = num33;
			if (xYZ7.DistanceTo(xYZ8) > 0.01)
			{
				list3.Add(Line.CreateBound(xYZ7, xYZ8));
			}
		}
		if (!(num19 <= 0.0))
		{
			XYZ endpoint7 = ((!bool_28) ? (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num8)) : (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8)));
			XYZ endpoint8 = (bool_28 ? (xyz_0 + new XYZ(double_15.UkxndTOb2wG(), double_16.UkxndTOb2wG(), num8 - num19.UkxndTOb2wG())) : (xyz_0 + new XYZ(double_16.UkxndTOb2wG(), double_15.UkxndTOb2wG(), num8 - num19.UkxndTOb2wG())));
			list3.Add(Line.CreateBound(endpoint7, endpoint8));
		}
		int num34 = 0;
		foreach (List<Curve> item in list2)
		{
			List<Curve> list4 = item.Where((Curve c) => c.Length > 0.005).ToList();
			if (list4.Count == 0)
			{
				num34++;
				continue;
			}
			try
			{
				RebarHookType rebarHookType_1 = ((num34 == 0) ? rebarHookType_0 : null);
				RebarHookType rebarHookType_2 = ((num34 != list2.Count - 1) ? null : rebarHookType_0);
				Rebar rebar = eylHgySALhq(slabDetailingSlab_3, rebarBarType_0, rebarHookType_1, rebarHookType_2, element_1, xyz_1, list4, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right);
				if (rebar != null)
				{
					wBuHEcfwYMd.Add(rebar);
					vevHaxQ3oBa(rebar, list4, bool_28, double_16, double_17);
					if (!string.IsNullOrEmpty(string_2))
					{
						((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_2);
					}
					LrBHg4rVt1M(rebar, element_1, bool_28: true, slabDetailingSlab_3.EffectiveCoverTop);
					double num35 = (double_17 - double_16).UkxndTOb2wG();
					if (num35 > 0.01)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(double_20.UkxndTOb2wG(), num35, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.Log("CreateTopSetGroupWithTransitions error: " + ex.Message);
			}
			num34++;
		}
	}

	private void QiEHa9ywP4Q(Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, bool bool_28, double double_14, double double_15)
	{
		if (rebar_0 != null && xyz_0 != null && xyz_1 != null)
		{
			double num = ((double_15 - double_14) * 0.5).UkxndTOb2wG();
			XYZ xYZ = ((!bool_28) ? (XYZ.BasisX * num) : (XYZ.BasisY * num));
			bgpHET02G0q[rebar_0.Id.bqynAg4Pog4()] = new SlabLineSegment
			{
				StartPoint = xyz_0 + xYZ,
				EndPoint = xyz_1 + xYZ
			};
		}
	}

	private void vevHaxQ3oBa(Rebar rebar_0, IList<Curve> ilist_0, bool bool_28, double double_14, double double_15)
	{
		if (rebar_0 == null || ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		XYZ QfeZr1t62kH = ((!bool_28) ? XYZ.BasisY : XYZ.BasisX);
		List<XYZ> list = ilist_0.SelectMany((Curve curve) => new XYZ[2]
		{
			curve.GetEndPoint(0),
			curve.GetEndPoint(1)
		}).ToList();
		if (list.Count != 0)
		{
			XYZ xyz_ = list.OrderBy((XYZ point) => point.DotProduct(QfeZr1t62kH)).First();
			XYZ xyz_2 = list.OrderByDescending((XYZ point) => point.DotProduct(QfeZr1t62kH)).First();
			QiEHa9ywP4Q(rebar_0, xyz_, xyz_2, bool_28, double_14, double_15);
		}
	}

	private List<(double, double)> IjLHamWQ7A0(double double_14, double double_15, double double_16, bool bool_28, SlabDetailingSlab slabDetailingSlab_3, SlabTopRebarZone slabTopRebarZone_0)
	{
		if (!(double_16 >= double_15))
		{
			double num = double_16;
			double num2 = double_15;
			double_16 = num2;
			double_15 = num;
		}
		if (!(double_16 - double_15 >= 1.0) || slabTopRebarZone_0 == null)
		{
			return new List<(double, double)>();
		}
		HashSet<string> xqWZrgXyGPn = new HashSet<string>(slabTopRebarZone_0.ConnectedPanels ?? new List<string>(), StringComparer.Ordinal);
		List<SlabPanel> list = slabDetailingSlab_3.Panels.Where((SlabPanel panel) => xqWZrgXyGPn.Contains(panel.Mark)).ToList();
		if (list.Count != 0)
		{
			List<double> list2 = new List<double> { double_15, double_16 };
			foreach (SlabPanel item in list)
			{
				list2.AddRange(from value in p1SHqDNeKS0(item.BoundaryVertices, double_14, bool_28)
					where !(value < double_15) && value <= double_16
					select value);
				if (item.HoleVertices == null)
				{
					continue;
				}
				foreach (List<(double, double)> holeVertex in item.HoleVertices)
				{
					if (!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(holeVertex, slabDetailingSlab_3.SmallHoleThreshold))
					{
						list2.AddRange(from value in p1SHqDNeKS0(holeVertex, double_14, bool_28)
							where !(value < double_15) && value <= double_16
							select value);
					}
				}
			}
			List<double> list3 = list2.OrderBy((double value) => value).Aggregate(new List<double>(), (List<double> result, double value) =>
			{
				if (result.Count == 0 || !(Math.Abs(value - result[result.Count - 1]) <= 0.5))
				{
					result.Add(value);
				}
				return result;
			});
			List<(double, double)> list4 = new List<(double, double)>();
			for (int num3 = 0; num3 < list3.Count - 1; num3++)
			{
				double num4 = list3[num3];
				double num5 = list3[num3 + 1];
				if (!(num5 - num4 >= 50.0))
				{
					continue;
				}
				double num6 = (num4 + num5) / 2.0;
				double x = ((!bool_28) ? double_14 : num6);
				double D7fZrkOo3El = ((!bool_28) ? num6 : double_14);
				if (list.Any((SlabPanel panel) =>
				{
					if (!SlabGeometryHelper.mLLnF6i8R1h(x, D7fZrkOo3El, panel.BoundaryVertices))
					{
						return false;
					}
					return panel.HoleVertices == null || !panel.HoleVertices.Any((List<(double X, double Y)> hole) => (!slabDetailingSlab_3.IgnoreSmallHoles || !m4jHqb556L8(hole, slabDetailingSlab_3.SmallHoleThreshold)) && SlabGeometryHelper.mLLnF6i8R1h(x, D7fZrkOo3El, hole));
				}) && !WSFHqQo2lDC(x, D7fZrkOo3El, bool_28, slabDetailingSlab_3))
				{
					if (list4.Count <= 0 || !(num4 <= list4[list4.Count - 1].Item2 + 1.0))
					{
						list4.Add((num4, num5));
						continue;
					}
					(double, double) tuple = list4[list4.Count - 1];
					list4[list4.Count - 1] = (tuple.Item1, num5);
				}
			}
			return list4;
		}
		return new List<(double, double)>();
	}

	private void mfAHajNSVmN(List<aqKp2NZwU7rEg6eaA58g> list_9, SlabDetailingSlab slabDetailingSlab_3, Element element_1, XYZ xyz_0, double double_14, double double_15, List<double> list_10, bool bool_28, double double_16, double double_17, double double_18, double double_19, SlabTopRebarZone slabTopRebarZone_0, string string_2 = "")
	{
		if (!slabDetailingSlab_3.IsCreateTopAddDistribution || list_10.Count < 2)
		{
			return;
		}
		RebarBarType barType = vw8Hgq8c1mQ(slabDetailingSlab_3.TopAddDistributionDiameter);
		double JnyZrdQJ2YS = slabDetailingSlab_3.TopAddDistributionSpacing;
		double distZOffset = double_19 + double_18;
		double double_20 = list_10.Min();
		double double_21 = list_10.Max();
		bool flag = bool_28;
		List<Xdy8coZhUuJKDekvtM7f> list = new List<Xdy8coZhUuJKDekvtM7f>();
		List<Xdy8coZhUuJKDekvtM7f> list2 = new List<Xdy8coZhUuJKDekvtM7f>();
		double num = double_14 + JnyZrdQJ2YS / 2.0;
		double num2 = double_15 - JnyZrdQJ2YS / 3.0;
		double rdhZrpgLvRC;
		for (rdhZrpgLvRC = num; rdhZrpgLvRC <= num2; rdhZrpgLvRC += JnyZrdQJ2YS)
		{
			List<(double, double)> list3 = IjLHamWQ7A0(rdhZrpgLvRC, double_20, double_21, !flag, slabDetailingSlab_3, slabTopRebarZone_0);
			List<(double, double)> list4 = new List<(double, double)>();
			foreach (var item in list3)
			{
				double double_22 = item.Item1 + (item.Item2 - item.Item1) / 2.0;
				if (IjLHamWQ7A0(double_22, double_14, double_15, flag, slabDetailingSlab_3, slabTopRebarZone_0).Any(((double Start, double End) s) => !(rdhZrpgLvRC < s.Start - 1.0) && rdhZrpgLvRC <= s.End + 1.0))
				{
					list4.Add((item.Item1, item.Item2));
				}
			}
			foreach (Xdy8coZhUuJKDekvtM7f item2 in list)
			{
				item2.Updated = false;
			}
			foreach (var pS7ZXVr4yxZ in list4)
			{
				Xdy8coZhUuJKDekvtM7f xdy8coZhUuJKDekvtM7f = list.FirstOrDefault((Xdy8coZhUuJKDekvtM7f g) => !(Math.Abs(g.Start - pS7ZXVr4yxZ.Item1) >= 1.0) && Math.Abs(g.End - pS7ZXVr4yxZ.Item2) < 1.0 && Math.Abs(rdhZrpgLvRC - (g.LastPos + JnyZrdQJ2YS)) < 1.0);
				if (xdy8coZhUuJKDekvtM7f == null)
				{
					list.Add(new Xdy8coZhUuJKDekvtM7f
					{
						Start = pS7ZXVr4yxZ.Item1,
						End = pS7ZXVr4yxZ.Item2,
						FirstPos = rdhZrpgLvRC,
						LastPos = rdhZrpgLvRC,
						Updated = true
					});
				}
				else
				{
					xdy8coZhUuJKDekvtM7f.LastPos = rdhZrpgLvRC;
					xdy8coZhUuJKDekvtM7f.Updated = true;
				}
			}
			list2.AddRange(list.Where((Xdy8coZhUuJKDekvtM7f g) => !g.Updated));
			list.RemoveAll((Xdy8coZhUuJKDekvtM7f g) => !g.Updated);
		}
		list2.AddRange(list);
		using List<Xdy8coZhUuJKDekvtM7f>.Enumerator enumerator2 = list2.GetEnumerator();
		aqKp2NZwU7rEg6eaA58g aqKp2NZwU7rEg6eaA58g2;
		object obj2;
		Xdy8coZhUuJKDekvtM7f current2;
		XYZ basePoint;
		for (; enumerator2.MoveNext(); aqKp2NZwU7rEg6eaA58g2.SupportId = (string)obj2, aqKp2NZwU7rEg6eaA58g2.Group = new Xdy8coZhUuJKDekvtM7f
		{
			Start = current2.Start,
			End = current2.End,
			FirstPos = current2.FirstPos,
			LastPos = current2.LastPos
		}, aqKp2NZwU7rEg6eaA58g2.IsDistY = flag, aqKp2NZwU7rEg6eaA58g2.BasePoint = basePoint, aqKp2NZwU7rEg6eaA58g2.CoverFoot = double_17, aqKp2NZwU7rEg6eaA58g2.DistZOffset = distZOffset, aqKp2NZwU7rEg6eaA58g2.BarType = barType, aqKp2NZwU7rEg6eaA58g2.Spacing = JnyZrdQJ2YS, aqKp2NZwU7rEg6eaA58g2.ThicknessFoot = double_16, aqKp2NZwU7rEg6eaA58g2.Host = element_1, aqKp2NZwU7rEg6eaA58g2.Tag = string_2, list_9.Add(aqKp2NZwU7rEg6eaA58g2))
		{
			current2 = enumerator2.Current;
			double num3 = (flag ? ((current2.Start + current2.End) / 2.0) : current2.FirstPos);
			double num4 = (flag ? current2.FirstPos : ((current2.Start + current2.End) / 2.0));
			SlabPanel slabPanel2 = JFyHgS9DYPg(slabDetailingSlab_3, num3, num4, xyz_0.Z);
			if (slabPanel2 == null)
			{
				foreach (SlabPanel panel in slabDetailingSlab_3.Panels)
				{
					if (panel.BoundaryVertices != null && panel.BoundaryVertices.Count != 0)
					{
						double num5 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.X);
						double num6 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.X);
						double num7 = panel.BoundaryVertices.Min(((double X, double Y) v) => v.Y);
						double num8 = panel.BoundaryVertices.Max(((double X, double Y) v) => v.Y);
						double num9 = 100.0;
						if (num3 >= num5 - num9 && num3 <= num6 + num9 && num4 >= num7 - num9 && !(num4 > num8 + num9))
						{
							slabPanel2 = panel;
							break;
						}
					}
				}
			}
			basePoint = ((slabPanel2 == null) ? xyz_0 : new XYZ(xyz_0.X, xyz_0.Y, slabPanel2.BaseElevation));
			aqKp2NZwU7rEg6eaA58g2 = new aqKp2NZwU7rEg6eaA58g();
			object obj;
			if (slabTopRebarZone_0 != null)
			{
				obj = slabTopRebarZone_0.ZoneId;
				if (obj != null)
				{
					goto IL_0395;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0395;
			IL_0395:
			aqKp2NZwU7rEg6eaA58g2.ZoneId = (string)obj;
			if (slabTopRebarZone_0 != null)
			{
				obj2 = slabTopRebarZone_0.SupportId;
				if (obj2 != null)
				{
					continue;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
		}
	}

	private void hYnHaNfAcST(List<aqKp2NZwU7rEg6eaA58g> list_9)
	{
		if (list_9 == null || list_9.Count == 0)
		{
			return;
		}
		List<aqKp2NZwU7rEg6eaA58g> list = new List<aqKp2NZwU7rEg6eaA58g>();
		foreach (var item in list_9.GroupBy((aqKp2NZwU7rEg6eaA58g item) =>
		{
			string zoneId = item.ZoneId;
			string supportId = item.SupportId;
			bool isDistY = item.IsDistY;
			double baseZ = Math.Round(item.BasePoint.Z, 6);
			RebarBarType barType = item.BarType;
			object obj;
			if (barType != null)
			{
				obj = barType.Name;
				if (obj != null)
				{
					goto IL_003e;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_003e;
			IL_003e:
			return new
			{
				ZoneId = zoneId,
				SupportId = supportId,
				IsDistY = isDistY,
				BaseZ = baseZ,
				BarType = (string)obj,
				Spacing = Math.Round(item.Spacing, 3),
				Cover = Math.Round(item.CoverFoot, 6),
				Offset = Math.Round(item.DistZOffset, 6)
			};
		}))
		{
			List<aqKp2NZwU7rEg6eaA58g> list2 = new List<aqKp2NZwU7rEg6eaA58g>();
			foreach (aqKp2NZwU7rEg6eaA58g gEaZXHbLNiS in item.OrderByDescending((aqKp2NZwU7rEg6eaA58g item) => Math.Max(0.0, item.Group.End - item.Group.Start) * Math.Max(0.0, item.Group.LastPos - item.Group.FirstPos)))
			{
				if (!list2.Any((aqKp2NZwU7rEg6eaA58g existing) => !(gEaZXHbLNiS.Group.Start < existing.Group.Start - 1.0) && gEaZXHbLNiS.Group.End <= existing.Group.End + 1.0 && gEaZXHbLNiS.Group.FirstPos >= existing.Group.FirstPos - 1.0 && gEaZXHbLNiS.Group.LastPos <= existing.Group.LastPos + 1.0))
				{
					list2.Add(gEaZXHbLNiS);
				}
			}
			list.AddRange(list2);
		}
		foreach (aqKp2NZwU7rEg6eaA58g item2 in list)
		{
			yHvHgKtNleS(item2.Group, item2.IsDistY, item2.BasePoint, item2.CoverFoot, item2.DistZOffset, item2.BarType, item2.Spacing, item2.ThicknessFoot, item2.Host, item2.Tag);
		}
	}

	static SlabDetailingViewModel()
	{
		okFHarh57Ey = tpNHOIolRUT(30, 200, 200, 200);
		pnbHaXBCcPY = sxZHOy4DtB5(Brushes.Gray, 0.7);
		g9VHa0qCEBT = tpNHOIolRUT(30, 100, 100, 100);
		QDZHa2rhunN = tpNHOIolRUT(120, byte.MaxValue, 165, 0);
		oWpHafW8tMS = pnbHaXBCcPY;
		pLwHaIc0WA2 = sxZHOy4DtB5(Brushes.OrangeRed, 1.5);
		qcUHayujLJv = tpNHOIolRUT(200, 30, 30, 50);
		hn8HaS1TuBb = sxZHOy4DtB5(Brushes.Red, 0.5, DashStyles.Dash);
		gsjHaW7uoP2 = sxZHOy4DtB5(Brushes.LimeGreen, 0.8, DashStyles.Dash);
		GdcHa88dJop = sxZHOy4DtB5(Brushes.Red, 0.8, DashStyles.Dash);
		o4UHa5DEngM = sxZHOy4DtB5(Brushes.Gold, 1.8);
		UR6HauXUICb = sxZHOy4DtB5(Brushes.DeepSkyBlue, 1.0, DashStyles.Dash);
		nDKHa1aoWMw = tpNHOIolRUT(28, byte.MaxValue, 60, 60);
		SEWHa7gq0iw = tpNHOIolRUT(28, 50, 205, 50);
		QtEHaOVLBm7 = sxZHOy4DtB5(tpNHOIolRUT(200, byte.MaxValue, 80, 80), 1.0);
		HSgHaqyTNPb = sxZHOy4DtB5(tpNHOIolRUT(200, 80, 220, 80), 1.0);
		mkBHagA1SfK = tpNHOIolRUT(40, 120, 115, 95);
		bsjHaav9NAi = sxZHOy4DtB5(tpNHOIolRUT(150, 180, 170, 130), 0.5);
		FcrHaKsrKfY = tpNHOIolRUT(80, 100, 95, 80);
		iYmHaEhotDB = sxZHOy4DtB5(tpNHOIolRUT(180, 180, 170, 130), 0.8);
		jndHa4w9WGt = tpNHOIolRUT(100, 112, 128, 144);
		KitHao43S6w = sxZHOy4DtB5(Brushes.SlateGray, 0.5, DashStyles.Dash);
		hDrHakFNCab = sxZHOy4DtB5(Brushes.DeepSkyBlue, 0.5, new DashStyle(new double[2] { 4.0, 2.0 }, 0.0));
		StbHaAhWkHq = sxZHOy4DtB5(Brushes.OrangeRed, 0.5, new DashStyle(new double[2] { 2.0, 2.0 }, 0.0));
		cKSHaFYEwyE = sxZHOy4DtB5(Brushes.LimeGreen, 1.0, DashStyles.Dash);
		lHjHaY7gKrR = sxZHOy4DtB5(Brushes.Yellow, 2.5);
		oArHad8hxC7 = sxZHOy4DtB5(Brushes.Yellow, 3.0);
		cGdHapbbEP5 = sxZHOy4DtB5(tpNHOIolRUT(110, 200, 90, 90), 0.6, new DashStyle(new double[4] { 14.0, 5.0, 2.0, 5.0 }, 0.0));
		vgmHatWVnMq = sxZHOy4DtB5(tpNHOIolRUT(180, 210, 100, 100), 0.8);
		OkkHazQjPr0 = tpNHOIolRUT(210, 25, 25, 35);
		ugGHKVs02Tx = tpNHOIolRUT(230, 235, 150, 150);
		ioCHKnkRD25 = tpNHOIolRUT(35, 139, 0, 139);
		TpUHKsH1ryt = sxZHOy4DtB5(tpNHOIolRUT(80, 139, 0, 139), 0.5);
		jnbHKHKrBXM = tpNHOIolRUT(80, 0, 200, 0);
		mnjHKUWCfEn = sxZHOy4DtB5(tpNHOIolRUT(200, 0, 150, 0), 1.5);
		h1THKL8VgSB = tpNHOIolRUT(12, 186, 85, 211);
		AKaHKCpLoIx = tpNHOIolRUT(18, 186, 85, 211);
		xUEHKiFMudF = sxZHOy4DtB5(tpNHOIolRUT(80, 186, 85, 211), 0.5, DashStyles.Dot);
		CfVHKeHCNaf = sxZHOy4DtB5(tpNHOIolRUT(120, 186, 85, 211), 0.5, DashStyles.Dot);
		fPRHKlkS53K = sxZHOy4DtB5(Brushes.Orchid, 2.0);
		w3eHKMg0Rbs = sxZHOy4DtB5(Brushes.Orchid, 2.0);
		wQIHK98p7Jw = sxZHOy4DtB5(Brushes.Orchid, 2.0);
		D0aHKxF0C1P = sxZHOy4DtB5(tpNHOIolRUT(120, 186, 85, 211), 0.5, DashStyles.Dash);
		sdqHKmesFwf = tpNHOIolRUT(12, 30, 144, byte.MaxValue);
		R3fHKjSfDMd = tpNHOIolRUT(12, 32, 178, 170);
		GYdHKNo4ZK0 = sxZHOy4DtB5(tpNHOIolRUT(80, 30, 144, byte.MaxValue), 0.5, DashStyles.Dot);
		zbYHKcBfjrH = sxZHOy4DtB5(tpNHOIolRUT(80, 32, 178, 170), 0.5, DashStyles.Dot);
		FIOHKTXtakW = sxZHOy4DtB5(Brushes.DodgerBlue, 2.0);
		PApHK3TVyLr = sxZHOy4DtB5(Brushes.LightSeaGreen, 2.0);
		wyZHKZShHGs = sxZHOy4DtB5(tpNHOIolRUT(120, 30, 144, byte.MaxValue), 0.5, DashStyles.Dash);
		mqaHKPZfabU = sxZHOy4DtB5(tpNHOIolRUT(120, 32, 178, 170), 0.5, DashStyles.Dash);
		pecHKRWHBRE = tpNHOIolRUT(12, byte.MaxValue, 69, 0);
		zNrHKJX3uat = tpNHOIolRUT(12, byte.MaxValue, 99, 71);
		uHYHKDAlaAh = sxZHOy4DtB5(tpNHOIolRUT(80, byte.MaxValue, 69, 0), 0.5, DashStyles.Dot);
		QwVHKbcs1oU = sxZHOy4DtB5(tpNHOIolRUT(80, byte.MaxValue, 99, 71), 0.5, DashStyles.Dot);
		BFXHKv74cS2 = sxZHOy4DtB5(Brushes.OrangeRed, 2.0);
		itGHKB6n86x = sxZHOy4DtB5(Brushes.Tomato, 2.0);
		ftQHKGXJfpD = sxZHOy4DtB5(tpNHOIolRUT(120, byte.MaxValue, 69, 0), 0.5, DashStyles.Dash);
		iLUHKhrwKyF = sxZHOy4DtB5(tpNHOIolRUT(120, byte.MaxValue, 99, 71), 0.5, DashStyles.Dash);
		hIWHKwXShf4 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.ExtraBold, FontStretches.Normal);
		EqXHKQqbXiI = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		iX6HK60CFV7 = new Typeface("Segoe UI");
	}

	[CompilerGenerated]
	internal static Geometry svgHacjYrfM(List<(double, double)> list_9)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (list_9 == null || list_9.Count < 3)
		{
			return null;
		}
		StreamGeometry streamGeometry = new StreamGeometry
		{
			FillRule = FillRule.Nonzero
		};
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(new Point(list_9[0].Item1, list_9[0].Item2), isFilled: true, isClosed: true);
			for (int i = 1; i < list_9.Count; i++)
			{
				streamGeometryContext.LineTo(new Point(list_9[i].Item1, list_9[i].Item2), isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry).Freeze();
		return streamGeometry;
	}

	[CompilerGenerated]
	internal static bool rG6HaZyTgGj((double, double) valueTuple_0, (double, double) valueTuple_1)
	{
		if (Math.Abs(valueTuple_0.Item1 - valueTuple_1.Item1) > 1.0)
		{
			return false;
		}
		return Math.Abs(valueTuple_0.Item2 - valueTuple_1.Item2) <= 1.0;
	}

	[CompilerGenerated]
	private double fscHaBwM4wl(SlabRebarSetItem slabRebarSetItem_0)
	{
		return vw8Hgq8c1mQ(slabRebarSetItem_0.Diameter).XyyndMBU1Rg();
	}

	[CompilerGenerated]
	private double cIFHaGs9KqE(SlabRebarSetItem slabRebarSetItem_0)
	{
		return vw8Hgq8c1mQ(slabRebarSetItem_0.Diameter).XyyndMBU1Rg();
	}

	[CompilerGenerated]
	internal static List<(double, double)> OyZHaQt4VQ9(double double_14, double double_15, List<(double, double)> list_9)
	{
		List<(double, double)> list = list_9.OrderBy(((double Min, double Max) range) => range.Min).Aggregate(new List<(double, double)>(), (List<(double Min, double Max)> result, (double Min, double Max) range) =>
		{
			if (result.Count == 0 || !(range.Min <= result[result.Count - 1].Max + 1.0))
			{
				result.Add(range);
			}
			else
			{
				(double, double) tuple = result[result.Count - 1];
				result[result.Count - 1] = (tuple.Item1, Math.Max(tuple.Item2, range.Max));
			}
			return result;
		});
		List<(double, double)> list2 = new List<(double, double)>();
		double num = double_14;
		foreach (var item in list)
		{
			double num2 = Math.Max(double_14, item.Item1);
			double val = Math.Min(double_15, item.Item2);
			if (!(num2 <= num))
			{
				list2.Add((num, num2));
			}
			num = Math.Max(num, val);
		}
		if (num < double_15)
		{
			list2.Add((num, double_15));
		}
		return list2;
	}

	[CompilerGenerated]
	internal static List<(double, double)> Jj0Ha6lEUBR(string string_2, double double_14, double double_15, double double_16, double double_17)
	{
		if (string_2 == "X")
		{
			return new List<(double, double)>
			{
				(double_14, double_16),
				(double_15, double_16),
				(double_15, double_17),
				(double_14, double_17)
			};
		}
		return new List<(double, double)>
		{
			(double_16, double_14),
			(double_17, double_14),
			(double_17, double_15),
			(double_16, double_15)
		};
	}

	internal static bool XSQ3EvwNaXQhQiuKn239()
	{
		return BOsatIwNgffLscZUXbQA == null;
	}
}
