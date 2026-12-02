using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamSpanSummaryRow : INotifyPropertyChanged
{
	private string L0mjw1a91Ij;

	private BeamBatchItem fEjjw7hFXwe;

	private BeamBatchItem J74jwONwPYi;

	private BeamBatchItem rGJjwqkwA7k;

	private double MGCjwg7Doq3;

	private double bdnjwayKlgd;

	private bool QvbjwKGWUym = true;

	private static object V8biXF6S6bGvaPYIKZHj;

	public string SpanHeader
	{
		get
		{
			return L0mjw1a91Ij;
		}
		set
		{
			L0mjw1a91Ij = value;
			OnPropertyChanged("SpanHeader");
		}
	}

	public double SpanLength
	{
		get
		{
			if (StartItem == null)
			{
				return 0.0;
			}
			return StartItem.SpanLength;
		}
	}

	public BeamBatchItem StartItem
	{
		get
		{
			return fEjjw7hFXwe;
		}
		set
		{
			fEjjw7hFXwe = value;
			OnPropertyChanged("StartItem");
			OnPropertyChanged("SpanLength");
		}
	}

	public BeamBatchItem MidItem
	{
		get
		{
			return J74jwONwPYi;
		}
		set
		{
			J74jwONwPYi = value;
			OnPropertyChanged("MidItem");
		}
	}

	public BeamBatchItem EndItem
	{
		get
		{
			return rGJjwqkwA7k;
		}
		set
		{
			rGJjwqkwA7k = value;
			OnPropertyChanged("EndItem");
		}
	}

	public double Deflection
	{
		get
		{
			return MGCjwg7Doq3;
		}
		set
		{
			MGCjwg7Doq3 = value;
			OnPropertyChanged("Deflection");
			OnPropertyChanged("DeflectionText");
			OnPropertyChanged("DeflectionSummary");
		}
	}

	public double DeflectionLimit
	{
		get
		{
			return bdnjwayKlgd;
		}
		set
		{
			bdnjwayKlgd = value;
			OnPropertyChanged("DeflectionLimit");
			OnPropertyChanged("DeflectionLimitText");
			OnPropertyChanged("DeflectionSummary");
		}
	}

	public bool IsPassDeflection
	{
		get
		{
			return QvbjwKGWUym;
		}
		set
		{
			QvbjwKGWUym = value;
			OnPropertyChanged("IsPassDeflection");
			OnPropertyChanged("DeflectionSummary");
		}
	}

	public string DeflectionText
	{
		get
		{
			if (!(Deflection <= 0.0))
			{
				return $"{Deflection:F2} mm";
			}
			return "0.00 mm";
		}
	}

	public string DeflectionLimitText
	{
		get
		{
			if (!(DeflectionLimit <= 0.0))
			{
				return $"{DeflectionLimit:F2} mm (L/{((Deflection <= 0.0) ? 0.0 : Math.Round(StartItem.SpanLength / Deflection)):F0})";
			}
			return "0.00 mm";
		}
	}

	public string DeflectionSummary
	{
		get
		{
			if (!(Deflection <= 0.0))
			{
				return $"{Deflection:F2} / {DeflectionLimit:F2} mm ({(IsPassDeflection ? "Đạt" : "Không Đạt")})";
			}
			return "0.00 / 0.00 mm (Đạt)";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool Fv1Zl36SrinyhSY1AJof()
	{
		return V8biXF6S6bGvaPYIKZHj == null;
	}
}
