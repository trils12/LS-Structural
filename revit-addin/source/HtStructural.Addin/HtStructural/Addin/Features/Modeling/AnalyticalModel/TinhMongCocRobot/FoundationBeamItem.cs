using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongCocRobot;

public class FoundationBeamItem : INotifyPropertyChanged
{
	private object G6k9kAwVxly;

	private object woP9kFSsIKm;

	private object cMb9kYg7Crk;

	private double haH9kdZVA82;

	private double ERJ9kp2VXxS;

	private double CKD9ktjrkxb;

	private double Erd9kz5lf8V;

	private bool fI49AVJ3A2G;

	private string qsn9AnCeu3y = "DAM MONG";

	internal static object Lbrvmx6HWAS1ZLsSZkA3;

	public string Id
	{
		get
		{
			return (string)G6k9kAwVxly;
		}
		set
		{
			ITe9k4veujm(ref Unsafe.As<object, string>(ref G6k9kAwVxly), value, "Id");
		}
	}

	public string StartNodeLabel
	{
		get
		{
			return (string)woP9kFSsIKm;
		}
		set
		{
			ITe9k4veujm(ref Unsafe.As<object, string>(ref woP9kFSsIKm), value, "StartNodeLabel");
		}
	}

	public string EndNodeLabel
	{
		get
		{
			return (string)cMb9kYg7Crk;
		}
		set
		{
			ITe9k4veujm(ref Unsafe.As<object, string>(ref cMb9kYg7Crk), value, "EndNodeLabel");
		}
	}

	public double StartX
	{
		get
		{
			return haH9kdZVA82;
		}
		set
		{
			ITe9k4veujm(ref haH9kdZVA82, value, "StartX");
		}
	}

	public double StartY
	{
		get
		{
			return ERJ9kp2VXxS;
		}
		set
		{
			ITe9k4veujm(ref ERJ9kp2VXxS, value, "StartY");
		}
	}

	public double EndX
	{
		get
		{
			return CKD9ktjrkxb;
		}
		set
		{
			ITe9k4veujm(ref CKD9ktjrkxb, value, "EndX");
		}
	}

	public double EndY
	{
		get
		{
			return Erd9kz5lf8V;
		}
		set
		{
			ITe9k4veujm(ref Erd9kz5lf8V, value, "EndY");
		}
	}

	public bool IsSelected
	{
		get
		{
			return fI49AVJ3A2G;
		}
		set
		{
			ITe9k4veujm(ref fI49AVJ3A2G, value, "IsSelected");
		}
	}

	public string SectionName
	{
		get
		{
			return qsn9AnCeu3y;
		}
		set
		{
			ITe9k4veujm(ref qsn9AnCeu3y, value, "SectionName");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected bool ITe9k4veujm<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			OnPropertyChanged(propertyName);
			return true;
		}
		return false;
	}

	internal static bool GOq2kP6H8KrchCD9Ua3P()
	{
		return Lbrvmx6HWAS1ZLsSZkA3 == null;
	}
}
