using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

using View = Autodesk.Revit.DB.View;

public class BeamViewItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId EJOLn70sajn;

	[CompilerGenerated]
	private string XNdLnObp4Ph;

	[CompilerGenerated]
	private string banLnqNU7ci;

	private BeamViewRole WcgLngvqK5o;

	private bool iwPLnaCsOtK;

	private static object IjfwK5wrpdS5SUouYq6c;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return EJOLn70sajn;
		}
		[CompilerGenerated]
		set
		{
			EJOLn70sajn = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return XNdLnObp4Ph;
		}
		[CompilerGenerated]
		set
		{
			XNdLnObp4Ph = value;
		}
	}

	public string RevitViewType
	{
		[CompilerGenerated]
		get
		{
			return banLnqNU7ci;
		}
		[CompilerGenerated]
		set
		{
			banLnqNU7ci = value;
		}
	}

	public BeamViewRole Role
	{
		get
		{
			return WcgLngvqK5o;
		}
		set
		{
			if (WcgLngvqK5o != value)
			{
				WcgLngvqK5o = value;
				oRhLn1quX8X("Role");
				oRhLn1quX8X("IsMcd");
				oRhLn1quX8X("IsMcn");
				oRhLn1quX8X("IsMcnNamedBeamDetail");
			}
		}
	}

	public bool IsArrangeOnSheet
	{
		get
		{
			return iwPLnaCsOtK;
		}
		set
		{
			if (iwPLnaCsOtK != value)
			{
				iwPLnaCsOtK = value;
				oRhLn1quX8X("IsArrangeOnSheet");
			}
		}
	}

	public bool IsMcd
	{
		get
		{
			return Role == BeamViewRole.Mcd;
		}
		set
		{
			if (!value)
			{
				if (IsMcd)
				{
					Role = BeamViewRole.None;
				}
			}
			else
			{
				Role = BeamViewRole.Mcd;
			}
		}
	}

	public bool IsMcn
	{
		get
		{
			return Role == BeamViewRole.Mcn;
		}
		set
		{
			if (!value)
			{
				if (IsMcn)
				{
					Role = BeamViewRole.None;
				}
			}
			else
			{
				Role = BeamViewRole.Mcn;
			}
		}
	}

	public bool IsMcnNamedBeamDetail
	{
		get
		{
			return Role == BeamViewRole.McnNamedBeamDetail;
		}
		set
		{
			if (!value)
			{
				if (IsMcnNamedBeamDetail)
				{
					Role = BeamViewRole.None;
				}
			}
			else
			{
				Role = BeamViewRole.McnNamedBeamDetail;
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamViewItem(View view_0)
	{
		Id = view_0.Id;
		Name = view_0.Name;
		RevitViewType = view_0.ViewType.ToString();
		Role = ((view_0.ViewType == ViewType.Section) ? BeamViewRole.Mcd : ((view_0.Name.IndexOf("CHI TIẾT DẦM", StringComparison.OrdinalIgnoreCase) < 0 && view_0.Name.IndexOf("CHI TIET DAM", StringComparison.OrdinalIgnoreCase) < 0) ? BeamViewRole.Mcn : BeamViewRole.McnNamedBeamDetail));
	}

	protected void oRhLn1quX8X([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool nWEuxGwrtr9XdgGbON97()
	{
		return IjfwK5wrpdS5SUouYq6c == null;
	}
}
