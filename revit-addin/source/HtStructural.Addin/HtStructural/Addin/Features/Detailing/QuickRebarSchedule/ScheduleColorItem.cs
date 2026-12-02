using System.Windows.Media;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

public class ScheduleColorItem : ObservableObject
{
	private byte rtACNzLZnSV;

	private byte sq0CcVaVnVa;

	private byte ierCcnddjyh;

	private static object mQ7ZsTwKKZewpK8yMNTF;

	public byte R
	{
		get
		{
			return rtACNzLZnSV;
		}
		set
		{
			rtACNzLZnSV = value;
			OnPropertyChanged("R");
			OnPropertyChanged("WpfBrush");
		}
	}

	public byte G
	{
		get
		{
			return sq0CcVaVnVa;
		}
		set
		{
			sq0CcVaVnVa = value;
			OnPropertyChanged("G");
			OnPropertyChanged("WpfBrush");
		}
	}

	public byte B
	{
		get
		{
			return ierCcnddjyh;
		}
		set
		{
			ierCcnddjyh = value;
			OnPropertyChanged("B");
			OnPropertyChanged("WpfBrush");
		}
	}

	public SolidColorBrush WpfBrush => new SolidColorBrush(System.Windows.Media.Color.FromRgb(R, G, B));

	public Autodesk.Revit.DB.Color pBpCNtK0Nr8()
	{
		return new Autodesk.Revit.DB.Color(R, G, B);
	}

	public ScheduleColorItem(byte byte_2, byte byte_3, byte byte_4)
	{
		rtACNzLZnSV = byte_2;
		sq0CcVaVnVa = byte_3;
		ierCcnddjyh = byte_4;
	}

	internal static bool bl1qoKwKEEJ59dIW2qyB()
	{
		return mQ7ZsTwKKZewpK8yMNTF == null;
	}
}
