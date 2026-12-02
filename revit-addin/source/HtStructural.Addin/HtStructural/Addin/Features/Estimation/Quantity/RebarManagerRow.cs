using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarManagerRow : INotifyPropertyChanged
{
	private string mS7Qew96uC = string.Empty;

	private int YYeQlc4ABA = 1;

	private int P3eQM9Vt7X = 1;

	private int jQFQ9GuCFt = 1;

	private string FCqQx0ol9a = "0.0";

	private ImageSource? oJoQmFNpEy;

	private double linQjP1TFN;

	private double I7PQNN18RR;

	private object UsIQc8QlB5 = Brushes.Transparent;

	[CompilerGenerated]
	private string R2wQTeaSJy = string.Empty;

	[CompilerGenerated]
	private string s0IQ3XK5Dj = string.Empty;

	[CompilerGenerated]
	private string pk8QZo7XQ6 = string.Empty;

	[CompilerGenerated]
	private string qPvQP9fDff = string.Empty;

	[CompilerGenerated]
	private string IdVQRoHdgA = string.Empty;

	[CompilerGenerated]
	private string BYEQJPjnx8 = string.Empty;

	[CompilerGenerated]
	private string Vl7QDnSt4e = string.Empty;

	[CompilerGenerated]
	private string fUMQb6avgG = string.Empty;

	[CompilerGenerated]
	private string tOOQvkdKg9 = string.Empty;

	[CompilerGenerated]
	private string MH2QBPJTQS = "0.0";

	[CompilerGenerated]
	private string kqGQGbVhqR = "0.0";

	[CompilerGenerated]
	private string qwXQhAegab = "0.0";

	[CompilerGenerated]
	private string iqxQwLCeHJ = "0.0";

	[CompilerGenerated]
	private string BpfQQnK5wX = "0.0";

	[CompilerGenerated]
	private string lpWQ6EKnF9 = "0.0";

	[CompilerGenerated]
	private string eOxQrfynco = "0.0";

	[CompilerGenerated]
	private string kGDQXd4ewF = "0.0";

	[CompilerGenerated]
	private string WGSQ0Yia8q = "0.0";

	[CompilerGenerated]
	private string DmaQ2QHfnS = "0.0";

	[CompilerGenerated]
	private string Y0yQfajgov = "0.0";

	[CompilerGenerated]
	private string gavQIT8Ktx = "0.0";

	[CompilerGenerated]
	private int NYhQyIUpWw = 1;

	[CompilerGenerated]
	private double kZSQSXYcUk;

	[CompilerGenerated]
	private double QALQWdH8QS;

	[CompilerGenerated]
	private ElementId ykVQ8pBllV = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId wdgQ5y2UUW = ElementId.InvalidElementId;

	[CompilerGenerated]
	private Rebar? lAFQu4jTxO;

	[CompilerGenerated]
	private List<Rebar> i3WQ1KLOTy = new List<Rebar>();

	private static object x0lNWRhuPJSc8NPVqQ6P;

	public Brush RowBackground
	{
		get
		{
			return (Brush)UsIQc8QlB5;
		}
		set
		{
			if (UsIQc8QlB5 != value)
			{
				UsIQc8QlB5 = value;
				OnPropertyChanged("RowBackground");
			}
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return R2wQTeaSJy;
		}
		[CompilerGenerated]
		set
		{
			R2wQTeaSJy = value;
		}
	}

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return s0IQ3XK5Dj;
		}
		[CompilerGenerated]
		set
		{
			s0IQ3XK5Dj = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return pk8QZo7XQ6;
		}
		[CompilerGenerated]
		set
		{
			pk8QZo7XQ6 = value;
		}
	}

	public double Weight1Caukien
	{
		get
		{
			return linQjP1TFN;
		}
		set
		{
			if (Math.Abs(linQjP1TFN - value) > 0.001)
			{
				linQjP1TFN = value;
				OnPropertyChanged("Weight1Caukien");
			}
		}
	}

	public double WeightTotal
	{
		get
		{
			return I7PQNN18RR;
		}
		set
		{
			if (Math.Abs(I7PQNN18RR - value) > 0.001)
			{
				I7PQNN18RR = value;
				OnPropertyChanged("WeightTotal");
			}
		}
	}

	public string RebarNumber
	{
		get
		{
			return mS7Qew96uC;
		}
		set
		{
			if (mS7Qew96uC != value)
			{
				mS7Qew96uC = value;
				OnPropertyChanged("RebarNumber");
			}
		}
	}

	public int NumOfCaukien
	{
		get
		{
			return YYeQlc4ABA;
		}
		set
		{
			if (YYeQlc4ABA != value)
			{
				YYeQlc4ABA = value;
				OnPropertyChanged("NumOfCaukien");
			}
		}
	}

	public int QtyPerCaukien
	{
		get
		{
			return P3eQM9Vt7X;
		}
		set
		{
			if (P3eQM9Vt7X != value)
			{
				P3eQM9Vt7X = value;
				OnPropertyChanged("QtyPerCaukien");
			}
		}
	}

	public int Quantity
	{
		get
		{
			return jQFQ9GuCFt;
		}
		set
		{
			if (jQFQ9GuCFt != value)
			{
				jQFQ9GuCFt = value;
				OnPropertyChanged("Quantity");
			}
		}
	}

	public string TotalBarLength
	{
		get
		{
			return FCqQx0ol9a;
		}
		set
		{
			if (FCqQx0ol9a != value)
			{
				FCqQx0ol9a = value;
				OnPropertyChanged("TotalBarLength");
			}
		}
	}

	public ImageSource? ShapeImage
	{
		get
		{
			return oJoQmFNpEy;
		}
		set
		{
			oJoQmFNpEy = value;
			OnPropertyChanged("ShapeImage");
		}
	}

	public string Diameter
	{
		[CompilerGenerated]
		get
		{
			return qPvQP9fDff;
		}
		[CompilerGenerated]
		set
		{
			qPvQP9fDff = value;
		}
	}

	public string Shape
	{
		[CompilerGenerated]
		get
		{
			return IdVQRoHdgA;
		}
		[CompilerGenerated]
		set
		{
			IdVQRoHdgA = value;
		}
	}

	public string HookAtStart
	{
		[CompilerGenerated]
		get
		{
			return BYEQJPjnx8;
		}
		[CompilerGenerated]
		set
		{
			BYEQJPjnx8 = value;
		}
	}

	public string HookAtEnd
	{
		[CompilerGenerated]
		get
		{
			return Vl7QDnSt4e;
		}
		[CompilerGenerated]
		set
		{
			Vl7QDnSt4e = value;
		}
	}

	public string Spacing
	{
		[CompilerGenerated]
		get
		{
			return fUMQb6avgG;
		}
		[CompilerGenerated]
		set
		{
			fUMQb6avgG = value;
		}
	}

	public string BarLength
	{
		[CompilerGenerated]
		get
		{
			return tOOQvkdKg9;
		}
		[CompilerGenerated]
		set
		{
			tOOQvkdKg9 = value;
		}
	}

	public string A
	{
		[CompilerGenerated]
		get
		{
			return MH2QBPJTQS;
		}
		[CompilerGenerated]
		set
		{
			MH2QBPJTQS = value;
		}
	}

	public string B
	{
		[CompilerGenerated]
		get
		{
			return kqGQGbVhqR;
		}
		[CompilerGenerated]
		set
		{
			kqGQGbVhqR = value;
		}
	}

	public string C
	{
		[CompilerGenerated]
		get
		{
			return qwXQhAegab;
		}
		[CompilerGenerated]
		set
		{
			qwXQhAegab = value;
		}
	}

	public string D
	{
		[CompilerGenerated]
		get
		{
			return iqxQwLCeHJ;
		}
		[CompilerGenerated]
		set
		{
			iqxQwLCeHJ = value;
		}
	}

	public string E
	{
		[CompilerGenerated]
		get
		{
			return BpfQQnK5wX;
		}
		[CompilerGenerated]
		set
		{
			BpfQQnK5wX = value;
		}
	}

	public string F
	{
		[CompilerGenerated]
		get
		{
			return lpWQ6EKnF9;
		}
		[CompilerGenerated]
		set
		{
			lpWQ6EKnF9 = value;
		}
	}

	public string G
	{
		[CompilerGenerated]
		get
		{
			return eOxQrfynco;
		}
		[CompilerGenerated]
		set
		{
			eOxQrfynco = value;
		}
	}

	public string H
	{
		[CompilerGenerated]
		get
		{
			return kGDQXd4ewF;
		}
		[CompilerGenerated]
		set
		{
			kGDQXd4ewF = value;
		}
	}

	public string J
	{
		[CompilerGenerated]
		get
		{
			return WGSQ0Yia8q;
		}
		[CompilerGenerated]
		set
		{
			WGSQ0Yia8q = value;
		}
	}

	public string K
	{
		[CompilerGenerated]
		get
		{
			return DmaQ2QHfnS;
		}
		[CompilerGenerated]
		set
		{
			DmaQ2QHfnS = value;
		}
	}

	public string O
	{
		[CompilerGenerated]
		get
		{
			return Y0yQfajgov;
		}
		[CompilerGenerated]
		set
		{
			Y0yQfajgov = value;
		}
	}

	public string R
	{
		[CompilerGenerated]
		get
		{
			return gavQIT8Ktx;
		}
		[CompilerGenerated]
		set
		{
			gavQIT8Ktx = value;
		}
	}

	public int RawQuantity
	{
		[CompilerGenerated]
		get
		{
			return NYhQyIUpWw;
		}
		[CompilerGenerated]
		set
		{
			NYhQyIUpWw = value;
		}
	}

	public double RawLength
	{
		[CompilerGenerated]
		get
		{
			return kZSQSXYcUk;
		}
		[CompilerGenerated]
		set
		{
			kZSQSXYcUk = value;
		}
	}

	public double RawTotalLength
	{
		[CompilerGenerated]
		get
		{
			return QALQWdH8QS;
		}
		[CompilerGenerated]
		set
		{
			QALQWdH8QS = value;
		}
	}

	public ElementId RebarElementId
	{
		[CompilerGenerated]
		get
		{
			return ykVQ8pBllV;
		}
		[CompilerGenerated]
		set
		{
			ykVQ8pBllV = value;
		}
	}

	public ElementId HostElementId
	{
		[CompilerGenerated]
		get
		{
			return wdgQ5y2UUW;
		}
		[CompilerGenerated]
		set
		{
			wdgQ5y2UUW = value;
		}
	}

	public Rebar? RebarElement
	{
		[CompilerGenerated]
		get
		{
			return lAFQu4jTxO;
		}
		[CompilerGenerated]
		set
		{
			lAFQu4jTxO = value;
		}
	}

	public List<Rebar> GroupedRebarElements
	{
		[CompilerGenerated]
		get
		{
			return i3WQ1KLOTy;
		}
		[CompilerGenerated]
		set
		{
			i3WQ1KLOTy = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged(string string_22)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_22));
	}

	internal static bool Yhvj1OhuR3UVA1pXmbnm()
	{
		return x0lNWRhuPJSc8NPVqQ6P == null;
	}
}
