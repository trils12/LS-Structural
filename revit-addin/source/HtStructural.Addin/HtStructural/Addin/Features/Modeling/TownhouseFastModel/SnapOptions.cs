using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SnapOptions : INotifyPropertyChanged
{
	private bool VRAl44eZavM = true;

	private bool Oy7l4oRFUpD = true;

	private bool HD2l4ky2KaI = true;

	private bool Cbol4AnVgCj = true;

	private bool fiil4FY4mMG = true;

	private bool TW3l4YipGOE = true;

	private bool DOTl4dTMQJE = true;

	private bool neQl4pUHEgC = true;

	private bool tULl4tY83Gs = true;

	private bool gKAl4zUJhTn = true;

	private bool beKloVhveLG = true;

	private bool QEMlony1LEe;

	private double CoglosIoamu = 15.0;

	private static object? paxDNQQ0tEx2g3rvPHgn;

	public bool SnapEnabled
	{
		get
		{
			return VRAl44eZavM;
		}
		set
		{
			if (VRAl44eZavM != value)
			{
				VRAl44eZavM = value;
				VGjl4E7XxQ3("SnapEnabled");
			}
		}
	}

	public bool GridIntersections
	{
		get
		{
			return Oy7l4oRFUpD;
		}
		set
		{
			if (Oy7l4oRFUpD != value)
			{
				Oy7l4oRFUpD = value;
				VGjl4E7XxQ3("GridIntersections");
			}
		}
	}

	public bool GridLines
	{
		get
		{
			return HD2l4ky2KaI;
		}
		set
		{
			if (HD2l4ky2KaI != value)
			{
				HD2l4ky2KaI = value;
				VGjl4E7XxQ3("GridLines");
			}
		}
	}

	public bool Endpoints
	{
		get
		{
			return Cbol4AnVgCj;
		}
		set
		{
			if (Cbol4AnVgCj != value)
			{
				Cbol4AnVgCj = value;
				VGjl4E7XxQ3("Endpoints");
			}
		}
	}

	public bool Midpoints
	{
		get
		{
			return fiil4FY4mMG;
		}
		set
		{
			if (fiil4FY4mMG != value)
			{
				fiil4FY4mMG = value;
				VGjl4E7XxQ3("Midpoints");
			}
		}
	}

	public bool Centers
	{
		get
		{
			return TW3l4YipGOE;
		}
		set
		{
			if (TW3l4YipGOE != value)
			{
				TW3l4YipGOE = value;
				VGjl4E7XxQ3("Centers");
			}
		}
	}

	public bool Corners
	{
		get
		{
			return DOTl4dTMQJE;
		}
		set
		{
			if (DOTl4dTMQJE != value)
			{
				DOTl4dTMQJE = value;
				VGjl4E7XxQ3("Corners");
			}
		}
	}

	public bool Edges
	{
		get
		{
			return neQl4pUHEgC;
		}
		set
		{
			if (neQl4pUHEgC != value)
			{
				neQl4pUHEgC = value;
				VGjl4E7XxQ3("Edges");
			}
		}
	}

	public bool NearestOnBeam
	{
		get
		{
			return tULl4tY83Gs;
		}
		set
		{
			if (tULl4tY83Gs != value)
			{
				tULl4tY83Gs = value;
				VGjl4E7XxQ3("NearestOnBeam");
			}
		}
	}

	public bool Intersections
	{
		get
		{
			return gKAl4zUJhTn;
		}
		set
		{
			if (gKAl4zUJhTn != value)
			{
				gKAl4zUJhTn = value;
				VGjl4E7XxQ3("Intersections");
			}
		}
	}

	public bool Perpendicular
	{
		get
		{
			return beKloVhveLG;
		}
		set
		{
			if (beKloVhveLG != value)
			{
				beKloVhveLG = value;
				VGjl4E7XxQ3("Perpendicular");
			}
		}
	}

	public bool Ortho
	{
		get
		{
			return QEMlony1LEe;
		}
		set
		{
			if (QEMlony1LEe != value)
			{
				QEMlony1LEe = value;
				VGjl4E7XxQ3("Ortho");
			}
		}
	}

	public double TolerancePixels
	{
		get
		{
			return CoglosIoamu;
		}
		set
		{
			if (Math.Abs(CoglosIoamu - value) > 0.001)
			{
				CoglosIoamu = value;
				VGjl4E7XxQ3("TolerancePixels");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void VGjl4E7XxQ3([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool qb5SneQ0z2rkifuMJbPi()
	{
		return paxDNQQ0tEx2g3rvPHgn == null;
	}
}
