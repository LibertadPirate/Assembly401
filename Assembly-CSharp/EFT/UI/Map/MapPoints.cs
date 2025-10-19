using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using UnityEngine;

namespace EFT.UI.Map
{
	// Token: 0x020020CC RID: 8396
	public class MapPoints : ScriptableObject
	{
		// Token: 0x060106A3 RID: 67235 RVA: 0x0022AB2D File Offset: 0x00228D2D
		public static MapPoints Load(string locationId)
		{
			if (!MapPoints.dictionary_0.ContainsKey(locationId))
			{
				MapPoints.dictionary_0.Add(locationId, GClass861.Load<MapPoints>("MapPointConfigs/" + locationId));
			}
			return MapPoints.dictionary_0[locationId];
		}

		// Token: 0x060106A4 RID: 67236 RVA: 0x0062B098 File Offset: 0x00629298
		public static void FillEligablePoints(ExfiltrationPoint point, string locationId)
		{
			MapPoints.Class3503 @class = new MapPoints.Class3503();
			@class.point = point;
			MapPoints mapPoints = MapPoints.Load(locationId);
			if (mapPoints == null)
			{
				Debug.LogError("MapPoints is absent");
				return;
			}
			@class.point.EligibleEntryPoints = mapPoints.EntryPoints.Where(new Func<EntryPoint, bool>(@class.method_0)).Select(new Func<EntryPoint, string>(MapPoints.Class3502.class3502_0.method_0)).ToArray<string>();
		}

		// Token: 0x0400CA53 RID: 51795
		public List<EntryPoint> EntryPoints;

		// Token: 0x0400CA54 RID: 51796
		public List<ExtractionPoint> ExtractionPoints;

		// Token: 0x0400CA55 RID: 51797
		private const string string_0 = "MapPointConfigs/";

		// Token: 0x0400CA56 RID: 51798
		private static readonly Dictionary<string, MapPoints> dictionary_0 = new Dictionary<string, MapPoints>();

		// Token: 0x02003842 RID: 14402
		[CompilerGenerated]
		[Serializable]
		public class Class3502
		{
			// Token: 0x0601575B RID: 87899 RVA: 0x002618BD File Offset: 0x0025FABD
			public string method_0(EntryPoint x)
			{
				return x.Name;
			}

			// Token: 0x0401235D RID: 74589
			public static readonly MapPoints.Class3502 class3502_0 = new MapPoints.Class3502();

			// Token: 0x0401235E RID: 74590
			public static Func<EntryPoint, string> func_0;
		}

		// Token: 0x02003843 RID: 14403
		[CompilerGenerated]
		public class Class3503
		{
			// Token: 0x0601575D RID: 87901 RVA: 0x002618CD File Offset: 0x0025FACD
			public bool method_0(EntryPoint x)
			{
				return x.OpenExtractionPoints.Contains(this.point.Settings.Name);
			}

			// Token: 0x0401235F RID: 74591
			public ExfiltrationPoint point;
		}
	}
}
