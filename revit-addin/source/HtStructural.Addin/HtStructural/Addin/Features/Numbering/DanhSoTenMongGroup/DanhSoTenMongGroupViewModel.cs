using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

public class DanhSoTenMongGroupViewModel : ObservableObject
{
	private Document BvYUQxMyIGq;

	private List<Element> d3lUQmmvTox;

	private string qecUQj84A6A;

	private string BbkUQN1c6fG;

	private int NJRUQcPtUgS;

	private string OUIUQT0sAjp;

	private string Ty6UQ3MRWEP;

	private bool jMWUQZ4WJkR;

	private bool oS3UQPGHi8J;

	private bool l5PUQRQqD5e;

	private bool nQLUQJCma9v;

	private double j11UQDaatEK;

	private double I1xUQbDXVvv;

	private double yJxUQvylCfN;

	private ObservableCollection<MongMarkPreviewItem> Lo1UQBc39dH;

	[CompilerGenerated]
	private readonly ICommand LseUQGFTG3Y;

	[CompilerGenerated]
	private readonly ICommand yCKUQhLOMwb;

	[CompilerGenerated]
	private Action TY1UQwLxuJF;

	[CompilerGenerated]
	private bool V5aUQQqR6Xf;

	internal static object DXRg2QwBsiZ5hjSsxOF0;

	public string Prefix
	{
		get
		{
			return qecUQj84A6A;
		}
		set
		{
			if (qecUQj84A6A != value)
			{
				qecUQj84A6A = value;
				OnPropertyChanged("Prefix");
				B40UQMej51a();
			}
		}
	}

	public string Suffix
	{
		get
		{
			return BbkUQN1c6fG;
		}
		set
		{
			if (BbkUQN1c6fG != value)
			{
				BbkUQN1c6fG = value;
				OnPropertyChanged("Suffix");
				B40UQMej51a();
			}
		}
	}

	public int StartNumber
	{
		get
		{
			return NJRUQcPtUgS;
		}
		set
		{
			if (NJRUQcPtUgS != value)
			{
				NJRUQcPtUgS = value;
				OnPropertyChanged("StartNumber");
				B40UQMej51a();
			}
		}
	}

	public string LevelPrefix
	{
		get
		{
			return OUIUQT0sAjp;
		}
		set
		{
			if (OUIUQT0sAjp != value)
			{
				OUIUQT0sAjp = value;
				OnPropertyChanged("LevelPrefix");
				B40UQMej51a();
			}
		}
	}

	public string NameFormat
	{
		get
		{
			return Ty6UQ3MRWEP;
		}
		set
		{
			if (Ty6UQ3MRWEP != value)
			{
				Ty6UQ3MRWEP = value;
				OnPropertyChanged("NameFormat");
				B40UQMej51a();
			}
		}
	}

	public bool GroupByVolume
	{
		get
		{
			return jMWUQZ4WJkR;
		}
		set
		{
			if (jMWUQZ4WJkR != value)
			{
				jMWUQZ4WJkR = value;
				OnPropertyChanged("GroupByVolume");
				B40UQMej51a();
			}
		}
	}

	public bool GroupByArea
	{
		get
		{
			return oS3UQPGHi8J;
		}
		set
		{
			if (oS3UQPGHi8J != value)
			{
				oS3UQPGHi8J = value;
				OnPropertyChanged("GroupByArea");
				B40UQMej51a();
			}
		}
	}

	public bool GroupByThickness
	{
		get
		{
			return l5PUQRQqD5e;
		}
		set
		{
			if (l5PUQRQqD5e != value)
			{
				l5PUQRQqD5e = value;
				OnPropertyChanged("GroupByThickness");
				B40UQMej51a();
			}
		}
	}

	public bool GroupByType
	{
		get
		{
			return nQLUQJCma9v;
		}
		set
		{
			if (nQLUQJCma9v != value)
			{
				nQLUQJCma9v = value;
				OnPropertyChanged("GroupByType");
				B40UQMej51a();
			}
		}
	}

	public double VolumeTolerance
	{
		get
		{
			return j11UQDaatEK;
		}
		set
		{
			if (j11UQDaatEK != value)
			{
				j11UQDaatEK = value;
				OnPropertyChanged("VolumeTolerance");
				B40UQMej51a();
			}
		}
	}

	public double AreaTolerance
	{
		get
		{
			return I1xUQbDXVvv;
		}
		set
		{
			if (I1xUQbDXVvv != value)
			{
				I1xUQbDXVvv = value;
				OnPropertyChanged("AreaTolerance");
				B40UQMej51a();
			}
		}
	}

	public double ThicknessTolerance
	{
		get
		{
			return yJxUQvylCfN;
		}
		set
		{
			if (yJxUQvylCfN != value)
			{
				yJxUQvylCfN = value;
				OnPropertyChanged("ThicknessTolerance");
				B40UQMej51a();
			}
		}
	}

	public ObservableCollection<MongMarkPreviewItem> Previews
	{
		get
		{
			return Lo1UQBc39dH;
		}
		set
		{
			if (Lo1UQBc39dH != value)
			{
				Lo1UQBc39dH = value;
				OnPropertyChanged("Previews");
			}
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return LseUQGFTG3Y;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return yCKUQhLOMwb;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return TY1UQwLxuJF;
		}
		[CompilerGenerated]
		set
		{
			TY1UQwLxuJF = value;
		}
	}

	public bool DialogResult
	{
		[CompilerGenerated]
		get
		{
			return V5aUQQqR6Xf;
		}
		[CompilerGenerated]
		private set
		{
			V5aUQQqR6Xf = value;
		}
	}

	public DanhSoTenMongGroupViewModel(Document document_1, List<Element> list_1)
	{
		BvYUQxMyIGq = document_1;
		d3lUQmmvTox = list_1;
		Previews = new ObservableCollection<MongMarkPreviewItem>();
		LseUQGFTG3Y = new DanhSoTenMongRelayCommand(ExecuteApply);
		yCKUQhLOMwb = new DanhSoTenMongRelayCommand(bh0UQ9He2pS);
		Prefix = "M";
		Suffix = "";
		StartNumber = 1;
		LevelPrefix = "";
		NameFormat = "{T}{P}{N}{S}";
		GroupByVolume = true;
		GroupByArea = true;
		GroupByThickness = true;
		GroupByType = true;
		VolumeTolerance = 0.05;
		AreaTolerance = 0.05;
		ThicknessTolerance = 10.0;
		B40UQMej51a();
	}

	private void B40UQMej51a()
	{
		List<MongMarkPreviewItem> list = new DanhSoTenMongGroupService(BvYUQxMyIGq, d3lUQmmvTox, this).dNtUwFbDrDQ();
		Previews.Clear();
		foreach (MongMarkPreviewItem item in list)
		{
			Previews.Add(item);
		}
	}

	private void ExecuteApply(object obj)
	{
		DialogResult = true;
		CloseAction?.Invoke();
	}

	private void bh0UQ9He2pS(object object_2)
	{
		DialogResult = false;
		CloseAction?.Invoke();
	}

	internal static bool NeJunxwBHLIMmnPlbesa()
	{
		return DXRg2QwBsiZ5hjSsxOF0 == null;
	}
}
