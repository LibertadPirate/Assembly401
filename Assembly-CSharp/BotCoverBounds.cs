using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000219 RID: 537
public class BotCoverBounds : MonoBehaviour
{
	// Token: 0x06000CD7 RID: 3287 RVA: 0x0029B42C File Offset: 0x0029962C
	public static List<BoxCollider> GetBoundsAsColliders(bool wall, bool foliage, bool snipe)
	{
		List<BotCoverBounds> bounds = BotCoverBounds.GetBounds(wall, foliage, snipe);
		List<BoxCollider> list = new List<BoxCollider>();
		foreach (BotCoverBounds botCoverBounds in bounds)
		{
			list.Add(botCoverBounds.Collider);
		}
		return list;
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x0017E25A File Offset: 0x0017C45A
	public static List<BotCoverBounds> GetAllBounds()
	{
		return GClass870.FindObjectsOfTypeAll<BotCoverBounds>().ToList<BotCoverBounds>();
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x0017E266 File Offset: 0x0017C466
	public static List<BotCoverBounds> GetBoundsExclude()
	{
		return GClass870.FindObjectsOfTypeAll<BotCoverBounds>().Where(new Func<BotCoverBounds, bool>(BotCoverBounds.Class149.class149_0.method_0)).ToList<BotCoverBounds>();
	}

	// Token: 0x06000CDA RID: 3290 RVA: 0x0029B490 File Offset: 0x00299690
	public static List<BotCoverBounds> GetBounds(bool wall, bool foliage, bool snipe)
	{
		BotCoverBounds.Class150 @class = new BotCoverBounds.Class150();
		@class.wall = wall;
		@class.foliage = foliage;
		@class.snipe = snipe;
		List<BotCoverBounds> list = GClass870.FindObjectsOfTypeAll<BotCoverBounds>().Where(new Func<BotCoverBounds, bool>(@class.method_0)).ToList<BotCoverBounds>();
		int count = list.Count;
		return list;
	}

	// Token: 0x06000CDB RID: 3291 RVA: 0x0029B4DC File Offset: 0x002996DC
	public static void DisableAllCoilliders()
	{
		foreach (BotCoverBounds botCoverBounds in BotCoverBounds.GetAllBounds())
		{
			botCoverBounds.Collider.enabled = false;
		}
	}

	// Token: 0x04000B40 RID: 2880
	public BoxCollider Collider;

	// Token: 0x04000B41 RID: 2881
	public bool WallCovers = true;

	// Token: 0x04000B42 RID: 2882
	public bool FoliageCovers = true;

	// Token: 0x04000B43 RID: 2883
	public bool SnipeCovers;

	// Token: 0x04000B44 RID: 2884
	public bool ExcludeCovers;

	// Token: 0x04000B45 RID: 2885
	public int Id;

	// Token: 0x02002246 RID: 8774
	[CompilerGenerated]
	[Serializable]
	public class Class149
	{
		// Token: 0x06010DEA RID: 69098 RVA: 0x0022F707 File Offset: 0x0022D907
		public bool method_0(BotCoverBounds x)
		{
			return x.ExcludeCovers;
		}

		// Token: 0x0400D04F RID: 53327
		public static readonly BotCoverBounds.Class149 class149_0 = new BotCoverBounds.Class149();

		// Token: 0x0400D050 RID: 53328
		public static Func<BotCoverBounds, bool> func_0;
	}

	// Token: 0x02002247 RID: 8775
	[CompilerGenerated]
	public class Class150
	{
		// Token: 0x06010DEC RID: 69100 RVA: 0x00644B34 File Offset: 0x00642D34
		public bool method_0(BotCoverBounds x)
		{
			return x.gameObject.activeInHierarchy && ((this.wall && x.WallCovers) || (this.foliage && x.FoliageCovers) || (this.snipe && x.SnipeCovers));
		}

		// Token: 0x0400D051 RID: 53329
		public bool wall;

		// Token: 0x0400D052 RID: 53330
		public bool foliage;

		// Token: 0x0400D053 RID: 53331
		public bool snipe;
	}
}
