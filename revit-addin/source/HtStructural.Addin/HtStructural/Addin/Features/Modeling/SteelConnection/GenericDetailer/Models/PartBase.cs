using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public abstract class PartBase : INotifyPropertyChanged
{
	private string _name = string.Empty;

	private string _id = Guid.NewGuid().ToString("N");

	internal static object tkCXl6r9K8nqjeUihbtr;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
			OnPropertyChanged("Id");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				OnPropertyChanged("Name");
				OnPropertyChanged("DisplayText");
			}
		}
	}

	[JsonIgnore]
	public abstract PartKind Kind { get; }

	[JsonIgnore]
	public abstract string KindLabel { get; }

	[JsonIgnore]
	public virtual string DisplayText => KindLabel + "  " + Name;

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			OnPropertyChanged(propertyName);
			OnPropertyChanged("DisplayText");
			return true;
		}
		return false;
	}

	public virtual void NotifyGeometryChanged()
	{
		OnPropertyChanged("Geometry");
	}

	public abstract PartBase CloneWithNewName(string newName);

	public abstract void Translate(V3 deltaMm);

	public abstract void Mirror(int axis);

	protected static V3 MirrorV3(V3 p, int axis)
	{
		return axis switch
		{
			0 => new V3(0.0 - p.X, p.Y, p.Z), 
			1 => new V3(p.X, 0.0 - p.Y, p.Z), 
			_ => new V3(p.X, p.Y, 0.0 - p.Z), 
		};
	}

	internal static bool vD0plqr9E24J4eZDiSJF()
	{
		return tkCXl6r9K8nqjeUihbtr == null;
	}
}
