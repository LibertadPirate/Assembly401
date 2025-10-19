using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BF6 RID: 3062
	public class BakedLodPreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06005EE8 RID: 24296 RVA: 0x001B76D7 File Offset: 0x001B58D7
		public GuidReference[] CullingGroups
		{
			get
			{
				return this._cullingGroups;
			}
		}

		// Token: 0x06005EE9 RID: 24297 RVA: 0x001B76DF File Offset: 0x001B58DF
		public override int GetBakeHash()
		{
			return this._bakeHash;
		}

		// Token: 0x06005EEA RID: 24298 RVA: 0x001B76E7 File Offset: 0x001B58E7
		public override PerfectCullingBakeGroup[] PrepareRuntimeContent()
		{
			return this.GetBakeGroups();
		}

		// Token: 0x06005EEB RID: 24299 RVA: 0x003FB964 File Offset: 0x003F9B64
		public PerfectCullingBakeGroup[] GetBakeGroups()
		{
			List<BakedLodContent> list = new List<BakedLodContent>();
			foreach (GuidReference guidReference in this._cullingGroups)
			{
				list.Add(guidReference.gameObject.GetComponent<BakedLodContent>());
			}
			list.Sort(new Comparison<BakedLodContent>(BakedLodPreProcess.Class844.class844_0.method_0));
			List<PerfectCullingBakeGroup> list2 = new List<PerfectCullingBakeGroup>();
			foreach (BakedLodContent bakedLodContent in list)
			{
				list2.AddRange(bakedLodContent.BakeGroups);
			}
			return list2.ToArray();
		}

		// Token: 0x040053F3 RID: 21491
		[SerializeField]
		private GuidReference[] _cullingGroups;

		// Token: 0x040053F4 RID: 21492
		[SerializeField]
		private int _bakeHash;

		// Token: 0x020026FD RID: 9981
		[CompilerGenerated]
		[Serializable]
		public class Class844
		{
			// Token: 0x06011B12 RID: 72466 RVA: 0x0023824E File Offset: 0x0023644E
			public int method_0(BakedLodContent x, BakedLodContent y)
			{
				if (x.ContentGroupId >= y.ContentGroupId)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x0400E2BE RID: 58046
			public static readonly BakedLodPreProcess.Class844 class844_0 = new BakedLodPreProcess.Class844();

			// Token: 0x0400E2BF RID: 58047
			public static Comparison<BakedLodContent> comparison_0;
		}
	}
}
