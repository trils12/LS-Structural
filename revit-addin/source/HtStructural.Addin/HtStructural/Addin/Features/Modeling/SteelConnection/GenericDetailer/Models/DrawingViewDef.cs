using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class DrawingViewDef : INotifyPropertyChanged
{
	private string _name = "MẶT ĐỨNG";

	private DrawingViewKind _kind;

	private double _yaw = -45.0;

	private double _pitch = 30.0;

	private int _scale = 10;

	private bool _showHidden = true;

	private bool _isSection;

	private double _sectionPos;

	private double _sectionDepth;

	private string _parentViewName = string.Empty;

	private bool _showDims = true;

	private bool _showTags = true;

	private static object rljE0jr9eEBiBBMFe2h0;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			Set(ref _name, value, "Name");
		}
	}

	public DrawingViewKind Kind
	{
		get
		{
			return _kind;
		}
		set
		{
			if (Set(ref _kind, value, "Kind"))
			{
				OnPropertyChanged("CanSection");
			}
		}
	}

	public double Yaw
	{
		get
		{
			return _yaw;
		}
		set
		{
			Set(ref _yaw, value, "Yaw");
		}
	}

	public double Pitch
	{
		get
		{
			return _pitch;
		}
		set
		{
			Set(ref _pitch, value, "Pitch");
		}
	}

	public int Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			Set(ref _scale, (value < 1) ? 1 : value, "Scale");
		}
	}

	public bool ShowHidden
	{
		get
		{
			return _showHidden;
		}
		set
		{
			Set(ref _showHidden, value, "ShowHidden");
		}
	}

	public bool IsSection
	{
		get
		{
			return _isSection;
		}
		set
		{
			Set(ref _isSection, value, "IsSection");
		}
	}

	public double SectionPos
	{
		get
		{
			return _sectionPos;
		}
		set
		{
			Set(ref _sectionPos, value, "SectionPos");
		}
	}

	public double SectionDepth
	{
		get
		{
			return _sectionDepth;
		}
		set
		{
			Set(ref _sectionDepth, (value >= 0.0) ? value : 0.0, "SectionDepth");
		}
	}

	public string ParentViewName
	{
		get
		{
			return _parentViewName;
		}
		set
		{
			Set(ref _parentViewName, value ?? string.Empty, "ParentViewName");
		}
	}

	public bool ShowDims
	{
		get
		{
			return _showDims;
		}
		set
		{
			Set(ref _showDims, value, "ShowDims");
		}
	}

	public bool ShowTags
	{
		get
		{
			return _showTags;
		}
		set
		{
			Set(ref _showTags, value, "ShowTags");
		}
	}

	[JsonIgnore]
	public bool CanSection
	{
		get
		{
			if (Kind == DrawingViewKind.Iso)
			{
				return false;
			}
			return Kind != DrawingViewKind.Custom;
		}
	}

	public List<TagOverride> TagOverrides { get; set; } = new List<TagOverride>();

	public List<DimOverride> DimOverrides { get; set; } = new List<DimOverride>();

	public List<ManualDim> ManualDims { get; set; } = new List<ManualDim>();

	public List<ManualTag> ManualTags { get; set; } = new List<ManualTag>();

	public bool HasManualEdits
	{
		get
		{
			if (TagOverrides.Count > 0 || DimOverrides.Count > 0 || ManualDims.Count > 0)
			{
				return true;
			}
			return ManualTags.Count > 0;
		}
	}

	[JsonIgnore]
	public string DisplayText => $"{Name}   (1:{Scale}{((!IsSection || !CanSection) ? "" : ", cắt")})";

	public event PropertyChangedEventHandler? PropertyChanged;

	public TagOverride? FindTag(string key)
	{
		foreach (TagOverride tagOverride in TagOverrides)
		{
			if (tagOverride.Key == key)
			{
				return tagOverride;
			}
		}
		return null;
	}

	public DimOverride? FindDim(string key)
	{
		foreach (DimOverride dimOverride in DimOverrides)
		{
			if (dimOverride.Key == key)
			{
				return dimOverride;
			}
		}
		return null;
	}

	public TagOverride GetOrAddTag(string key)
	{
		TagOverride tagOverride = FindTag(key);
		if (tagOverride == null)
		{
			tagOverride = new TagOverride
			{
				Key = key
			};
			TagOverrides.Add(tagOverride);
		}
		return tagOverride;
	}

	public DimOverride GetOrAddDim(string key)
	{
		DimOverride dimOverride = FindDim(key);
		if (dimOverride == null)
		{
			dimOverride = new DimOverride
			{
				Key = key
			};
			DimOverrides.Add(dimOverride);
		}
		return dimOverride;
	}

	public ViewProjectionFrame GetFrame()
	{
		return Kind switch
		{
			DrawingViewKind.Bottom => new ViewProjectionFrame(V3.UnitX, -V3.UnitY, V3.UnitZ), 
			DrawingViewKind.Front => new ViewProjectionFrame(V3.UnitX, V3.UnitZ, V3.UnitY), 
			DrawingViewKind.Back => new ViewProjectionFrame(-V3.UnitX, V3.UnitZ, -V3.UnitY), 
			DrawingViewKind.Right => new ViewProjectionFrame(V3.UnitY, V3.UnitZ, -V3.UnitX), 
			DrawingViewKind.Left => new ViewProjectionFrame(-V3.UnitY, V3.UnitZ, V3.UnitX), 
			DrawingViewKind.Top => new ViewProjectionFrame(V3.UnitX, V3.UnitY, -V3.UnitZ), 
			_ => ViewProjectionFrame.RI3TD0Xx5id(Yaw, Pitch), 
		};
	}

	public V3 SectionAxis()
	{
		switch (Kind)
		{
		case DrawingViewKind.Front:
		case DrawingViewKind.Back:
			return V3.UnitY;
		case DrawingViewKind.Right:
		case DrawingViewKind.Left:
			return V3.UnitX;
		default:
			return V3.UnitZ;
		}
	}

	protected void OnPropertyChanged([CallerMemberName] string? n = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
	}

	private bool Set<T>(ref T field, T value, [CallerMemberName] string? n = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			OnPropertyChanged(n);
			OnPropertyChanged("DisplayText");
			return true;
		}
		return false;
	}

	internal static bool GpD7Bjr9lZCBrc50rtvi()
	{
		return rljE0jr9eEBiBBMFe2h0 == null;
	}
}
