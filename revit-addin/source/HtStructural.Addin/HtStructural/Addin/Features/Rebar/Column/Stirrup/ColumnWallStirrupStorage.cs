using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using HtStructural.Addin.Models;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Column.Stirrup;

internal static class ColumnWallStirrupStorage
{
	private class dUNQJs3CnyR2iDLD4qD9
	{
		[CompilerGenerated]
		private double TZn3Cs7ED0E;

		[CompilerGenerated]
		private double XZo3CHTWsPR;

		[CompilerGenerated]
		private double acP3CU1dCOL;

		[CompilerGenerated]
		private double Ifg3CLrheMb;

		[CompilerGenerated]
		private double SSd3CCSU0jX;

		[CompilerGenerated]
		private double SNb3Ci2HJBw;

		[CompilerGenerated]
		private double uiJ3CeMZgRG;

		[CompilerGenerated]
		private double RSE3ClsRtti;

		[CompilerGenerated]
		private double xqT3CMCZ7Sc;

		[CompilerGenerated]
		private double CVf3C960Ecq;

		[CompilerGenerated]
		private Dictionary<string, ColumnWallSpacingData> ldc3CxHE3mQ;

		internal static object XiUtsrr7Xt3GQgJBRn73;

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return TZn3Cs7ED0E;
			}
			[CompilerGenerated]
			set
			{
				TZn3Cs7ED0E = value;
			}
		}

		public double StartX
		{
			[CompilerGenerated]
			get
			{
				return XZo3CHTWsPR;
			}
			[CompilerGenerated]
			set
			{
				XZo3CHTWsPR = value;
			}
		}

		public double StartY
		{
			[CompilerGenerated]
			get
			{
				return acP3CU1dCOL;
			}
			[CompilerGenerated]
			set
			{
				acP3CU1dCOL = value;
			}
		}

		public double StartZ
		{
			[CompilerGenerated]
			get
			{
				return Ifg3CLrheMb;
			}
			[CompilerGenerated]
			set
			{
				Ifg3CLrheMb = value;
			}
		}

		public double EndX
		{
			[CompilerGenerated]
			get
			{
				return SSd3CCSU0jX;
			}
			[CompilerGenerated]
			set
			{
				SSd3CCSU0jX = value;
			}
		}

		public double EndY
		{
			[CompilerGenerated]
			get
			{
				return SNb3Ci2HJBw;
			}
			[CompilerGenerated]
			set
			{
				SNb3Ci2HJBw = value;
			}
		}

		public double EndZ
		{
			[CompilerGenerated]
			get
			{
				return uiJ3CeMZgRG;
			}
			[CompilerGenerated]
			set
			{
				uiJ3CeMZgRG = value;
			}
		}

		public double ZoneDivisor
		{
			[CompilerGenerated]
			get
			{
				return RSE3ClsRtti;
			}
			[CompilerGenerated]
			set
			{
				RSE3ClsRtti = value;
			}
		}

		public double EndOffset
		{
			[CompilerGenerated]
			get
			{
				return xqT3CMCZ7Sc;
			}
			[CompilerGenerated]
			set
			{
				xqT3CMCZ7Sc = value;
			}
		}

		public double SupportRounding
		{
			[CompilerGenerated]
			get
			{
				return CVf3C960Ecq;
			}
			[CompilerGenerated]
			set
			{
				CVf3C960Ecq = value;
			}
		}

		public Dictionary<string, ColumnWallSpacingData> ValidGroups
		{
			[CompilerGenerated]
			get
			{
				return ldc3CxHE3mQ;
			}
			[CompilerGenerated]
			set
			{
				ldc3CxHE3mQ = value;
			}
		}

		internal static bool BuRIBAr70jfPB0mFy5Bu()
		{
			return XiUtsrr7Xt3GQgJBRn73 == null;
		}
	}

	private static readonly Guid yFgsLKusEMK;

	private static object c23dlKwUm1mA9PY4CZru;

	private static Schema NursLOiUnXM()
	{
		Schema schema = Schema.Lookup(yFgsLKusEMK);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(yFgsLKusEMK);
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.SetSchemaName("ColumnWallStirrupData");
			schemaBuilder.AddSimpleField("JsonData", typeof(string));
			schema = schemaBuilder.Finish();
		}
		return schema;
	}

	public static bool feAsLqEvfMn(Element element_0)
	{
		Schema schema = NursLOiUnXM();
		Entity entity = element_0.GetEntity(schema);
		if (!entity.IsValid())
		{
			return false;
		}
		return !string.IsNullOrEmpty(entity.Get<string>(schema.GetField("JsonData")));
	}

	public static void WjNsLgrScPe(Element element_0, List<ColumnWallStirrupSpan> list_0)
	{
		if (element_0 != null && list_0 != null)
		{
			string value = JsonConvert.SerializeObject(list_0.Select((ColumnWallStirrupSpan s) => new
			{
				Length = s.Length,
				StartX = s.StartPoint.X,
				StartY = s.StartPoint.Y,
				StartZ = s.StartPoint.Z,
				EndX = s.EndPoint.X,
				EndY = s.EndPoint.Y,
				EndZ = s.EndPoint.Z,
				ZoneDivisor = s.ZoneDivisor,
				EndOffset = s.EndOffset,
				SupportRounding = s.SupportRounding,
				ValidGroups = s.ValidGroups
			}).ToList());
			Entity entity = new Entity(NursLOiUnXM());
			entity.Set("JsonData", value);
			element_0.SetEntity(entity);
		}
	}

	public static List<ColumnWallStirrupSpan> LiXsLaj3WLB(Element element_0)
	{
		List<ColumnWallStirrupSpan> list = new List<ColumnWallStirrupSpan>();
		if (feAsLqEvfMn(element_0))
		{
			try
			{
				Schema schema = NursLOiUnXM();
				List<dUNQJs3CnyR2iDLD4qD9> list2 = JsonConvert.DeserializeObject<List<dUNQJs3CnyR2iDLD4qD9>>(element_0.GetEntity(schema).Get<string>(schema.GetField("JsonData")));
				if (list2 != null)
				{
					int num = 0;
					foreach (dUNQJs3CnyR2iDLD4qD9 item in list2)
					{
						ColumnWallStirrupSpan columnWallStirrupSpan = new ColumnWallStirrupSpan
						{
							Index = num++,
							Length = item.Length,
							StartPoint = new XYZ(item.StartX, item.StartY, item.StartZ),
							EndPoint = new XYZ(item.EndX, item.EndY, item.EndZ),
							ZoneDivisor = item.ZoneDivisor,
							EndOffset = item.EndOffset,
							SupportRounding = item.SupportRounding,
							ValidGroups = (item.ValidGroups ?? new Dictionary<string, ColumnWallSpacingData>())
						};
						if (!columnWallStirrupSpan.ValidGroups.ContainsKey("All"))
						{
							columnWallStirrupSpan.ValidGroups["All"] = new ColumnWallSpacingData();
						}
						columnWallStirrupSpan.XhQn0QjDTHh("All");
						list.Add(columnWallStirrupSpan);
					}
				}
			}
			catch (Exception)
			{
			}
			return list;
		}
		return list;
	}

	static ColumnWallStirrupStorage()
	{
		yFgsLKusEMK = new Guid("A32D6E9C-1B4F-4C8D-9E5A-7F1B2C3D4E5F");
	}

	internal static bool j9Qok0wUj6aQoMrTssYI()
	{
		return c23dlKwUm1mA9PY4CZru == null;
	}
}
