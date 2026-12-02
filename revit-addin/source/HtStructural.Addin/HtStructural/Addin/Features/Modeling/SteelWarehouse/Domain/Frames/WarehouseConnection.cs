using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Connections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WarehouseConnection
{
	[CompilerGenerated]
	private readonly string BAoM7qN3OiT;

	[CompilerGenerated]
	private readonly string AbKM7gQgq9l;

	[CompilerGenerated]
	private readonly WarehouseConnectionType JNFM7a3fgX3;

	[CompilerGenerated]
	private readonly ConnectionDetailLevel YqeM7KymZmR;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> ghIM7EkI8YE;

	[CompilerGenerated]
	private readonly IReadOnlyList<ConnectionPlate> DuEM74TrWMj;

	[CompilerGenerated]
	private readonly ConnectionBoltGroup? ESjM7on4LWQ;

	[CompilerGenerated]
	private readonly IReadOnlyList<ConnectionWeld> axKM7kGqqFk;

	[CompilerGenerated]
	private readonly string SUCM7AtVYS6;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return BAoM7qN3OiT;
		}
	}

	public string NodeSignature
	{
		[CompilerGenerated]
		get
		{
			return AbKM7gQgq9l;
		}
	}

	public WarehouseConnectionType Type
	{
		[CompilerGenerated]
		get
		{
			return JNFM7a3fgX3;
		}
	}

	public ConnectionDetailLevel Level
	{
		[CompilerGenerated]
		get
		{
			return YqeM7KymZmR;
		}
	}

	public IReadOnlyList<string> MemberKeys
	{
		[CompilerGenerated]
		get
		{
			return ghIM7EkI8YE;
		}
	}

	public IReadOnlyList<ConnectionPlate> Plates
	{
		[CompilerGenerated]
		get
		{
			return DuEM74TrWMj;
		}
	}

	public ConnectionBoltGroup? Bolts
	{
		[CompilerGenerated]
		get
		{
			return ESjM7on4LWQ;
		}
	}

	public IReadOnlyList<ConnectionWeld> Welds
	{
		[CompilerGenerated]
		get
		{
			return axKM7kGqqFk;
		}
	}

	public string AdapterKey
	{
		[CompilerGenerated]
		get
		{
			return SUCM7AtVYS6;
		}
	}

	public WarehouseConnection(string string_3, string string_4, WarehouseConnectionType warehouseConnectionType_1, ConnectionDetailLevel connectionDetailLevel_1, IEnumerable<string> ienumerable_0, IEnumerable<ConnectionPlate> ienumerable_1, ConnectionBoltGroup? bolts, IEnumerable<ConnectionWeld> ienumerable_2, string string_5)
	{
		BAoM7qN3OiT = string_3;
		AbKM7gQgq9l = string_4;
		JNFM7a3fgX3 = warehouseConnectionType_1;
		YqeM7KymZmR = connectionDetailLevel_1;
		ghIM7EkI8YE = new ReadOnlyCollection<string>(ienumerable_0.ToList());
		DuEM74TrWMj = new ReadOnlyCollection<ConnectionPlate>(ienumerable_1.ToList());
		ESjM7on4LWQ = bolts;
		axKM7kGqqFk = new ReadOnlyCollection<ConnectionWeld>(ienumerable_2.ToList());
		SUCM7AtVYS6 = string_5;
	}
}
