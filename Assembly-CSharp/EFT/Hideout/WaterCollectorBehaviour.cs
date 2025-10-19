using System;
using System.Collections.Generic;
using Comfort.Common;

namespace EFT.Hideout
{
	// Token: 0x02001405 RID: 5125
	public class WaterCollectorBehaviour : GClass2447, GInterface253
	{
		// Token: 0x1700187C RID: 6268
		// (get) Token: 0x0600A48E RID: 42126 RVA: 0x004EEA34 File Offset: 0x004ECC34
		public GClass2418 ResourceConsumer
		{
			get
			{
				List<GClass2431> areaProducers = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(base.Data);
				if (areaProducers.IsNullOrEmpty<GClass2431>())
				{
					return null;
				}
				foreach (GClass2431 gclass in areaProducers)
				{
					GClass2434 gclass2 = gclass as GClass2434;
					if (gclass2 != null)
					{
						return gclass2.ResourceConsumer;
					}
				}
				return null;
			}
		}
	}
}
