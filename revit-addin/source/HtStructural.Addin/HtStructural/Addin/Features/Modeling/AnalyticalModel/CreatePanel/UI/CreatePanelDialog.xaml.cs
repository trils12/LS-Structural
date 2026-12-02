using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreatePanel.UI;

public partial class CreatePanelDialog : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private bool gicjdAZhGA5 = true;

	private bool jwfjdFySEpm;

	private double LYPjdYtUuhw = 100.0;

	[CompilerGenerated]
	private List<Material> r04jddDhWdn;

	private Material OcijdprtCUK;

	private int IlGjdtcFdhD;

	private bool C1rjdzgtDDy;

	private static object UgTVRo67hiCwE8lI25ui;

	public bool IsNodesMode
	{
		get
		{
			return gicjdAZhGA5;
		}
		set
		{
			if (gicjdAZhGA5 != value)
			{
				gicjdAZhGA5 = value;
				OnPropertyChanged("IsNodesMode");
				if (value)
				{
					IsFacesMode = false;
				}
			}
		}
	}

	public bool IsFacesMode
	{
		get
		{
			return jwfjdFySEpm;
		}
		set
		{
			if (jwfjdFySEpm != value)
			{
				jwfjdFySEpm = value;
				OnPropertyChanged("IsFacesMode");
				if (value)
				{
					IsNodesMode = false;
				}
			}
		}
	}

	public double ThicknessMm
	{
		get
		{
			return LYPjdYtUuhw;
		}
		set
		{
			if (LYPjdYtUuhw != value)
			{
				LYPjdYtUuhw = value;
				OnPropertyChanged("ThicknessMm");
			}
		}
	}

	public List<Material> Materials
	{
		[CompilerGenerated]
		get
		{
			return r04jddDhWdn;
		}
		[CompilerGenerated]
		set
		{
			r04jddDhWdn = value;
		}
	}

	public Material SelectedMaterial
	{
		get
		{
			return OcijdprtCUK;
		}
		set
		{
			if (OcijdprtCUK != value)
			{
				OcijdprtCUK = value;
				OnPropertyChanged("SelectedMaterial");
			}
		}
	}

	public int SelectedRoleIndex
	{
		get
		{
			return IlGjdtcFdhD;
		}
		set
		{
			if (IlGjdtcFdhD != value)
			{
				IlGjdtcFdhD = value;
				OnPropertyChanged("SelectedRoleIndex");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CreatePanelDialog(List<Material> list_1, Material material_1)
	{
		InitializeComponent();
		Materials = list_1;
		SelectedMaterial = material_1;
		DataContext = this;
	}

	private void bPmjdoHXgAQ(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void kf7jdkw4PqA(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}


	internal static bool YF36Bb67wmOktOldOpgA()
	{
		return UgTVRo67hiCwE8lI25ui == null;
	}
}
