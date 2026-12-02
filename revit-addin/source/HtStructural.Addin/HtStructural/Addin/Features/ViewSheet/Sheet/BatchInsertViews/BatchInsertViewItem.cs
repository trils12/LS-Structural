using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.BatchInsertViews;

using View = Autodesk.Revit.DB.View;

public class BatchInsertViewItem : INotifyPropertyChanged
{
	private bool kWgnVPd9fje;

	[CompilerGenerated]
	private readonly View iijnVRFKEYs;

	[CompilerGenerated]
	private string RNVnVJnePGx = "";

	internal static object Bxh6v8hgWL8KyLHOtA8K;

	public bool IsSelected
	{
		get
		{
			return kWgnVPd9fje;
		}
		set
		{
			kWgnVPd9fje = value;
			UFInVZbavrN("IsSelected");
		}
	}

	public View View
	{
		[CompilerGenerated]
		get
		{
			return iijnVRFKEYs;
		}
	}

	public string ViewName => View.Name;

	public string ViewTypeStr
	{
		get
		{
			if (View.ViewType == ViewType.FloorPlan)
			{
				return "Floor Plan";
			}
			if (View.ViewType == ViewType.EngineeringPlan)
			{
				return "Structural Plan";
			}
			return View.ViewType.ToString();
		}
	}

	public string LevelName
	{
		get
		{
			Level genLevel = View.GenLevel;
			object obj;
			if (genLevel == null)
			{
				obj = null;
			}
			else
			{
				obj = genLevel.Name;
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			obj = "N/A";
			goto IL_0021;
			IL_0021:
			return (string)obj;
		}
	}

	public double LevelElevation => View.GenLevel?.Elevation ?? 0.0;

	public string PlacedSheetNumber
	{
		[CompilerGenerated]
		get
		{
			return RNVnVJnePGx;
		}
		[CompilerGenerated]
		set
		{
			RNVnVJnePGx = value;
		}
	}

	public string PlacedSheetInfo
	{
		get
		{
			if (!string.IsNullOrEmpty(PlacedSheetNumber))
			{
				return PlacedSheetNumber;
			}
			return "";
		}
	}

	public bool IsPlacedOnSheet => !string.IsNullOrEmpty(PlacedSheetNumber);

	public event PropertyChangedEventHandler PropertyChanged;

	public BatchInsertViewItem(View view_1)
	{
		iijnVRFKEYs = view_1;
		kWgnVPd9fje = false;
	}

	protected void UFInVZbavrN(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool FFKmSvhg8Ff3FQwjibfq()
	{
		return Bxh6v8hgWL8KyLHOtA8K == null;
	}
}
