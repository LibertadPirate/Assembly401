using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020001F0 RID: 496
public class GClass409
{
	// Token: 0x06000BAA RID: 2986 RVA: 0x0017D6BD File Offset: 0x0017B8BD
	public GClass409(BotOwner owner)
	{
		this.BotOwner_0 = owner;
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x002958F8 File Offset: 0x00293AF8
	public CustomNavigationPoint GetPoint(bool closest, bool withRemove)
	{
		if (this.List_0 == null || this.List_0.Count == 0)
		{
			this.List_0 = this.BotOwner_0.VoxelesPersonalData.Points(new Func<CustomNavigationPoint, bool>(GClass409.Class132.class132_0.method_0)).ToList<CustomNavigationPoint>();
		}
		CustomNavigationPoint customNavigationPoint;
		if (closest)
		{
			customNavigationPoint = this.List_0.OrderBy(new Func<CustomNavigationPoint, float>(this.method_0)).FirstOrDefault<CustomNavigationPoint>();
		}
		else
		{
			customNavigationPoint = this.List_0.RandomElement<CustomNavigationPoint>();
		}
		if (withRemove)
		{
			this.List_0.Remove(customNavigationPoint);
		}
		return customNavigationPoint;
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x0017D6CC File Offset: 0x0017B8CC
	public void Stuck()
	{
		this.IsStuck = true;
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x00295994 File Offset: 0x00293B94
	public void SetNewPoint()
	{
		CustomNavigationPoint point = this.GetPoint(false, false);
		if (point != null)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(point, true);
		}
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x0017D6D5 File Offset: 0x0017B8D5
	public void Dispose()
	{
		this.CustomNavigationPoint_0 = null;
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x002959C4 File Offset: 0x00293BC4
	[CompilerGenerated]
	public float method_0(CustomNavigationPoint point)
	{
		return (point.Position - this.BotOwner_0.Transform.position).sqrMagnitude;
	}

	// Token: 0x04000A3E RID: 2622
	public bool IsStuck;

	// Token: 0x04000A3F RID: 2623
	public bool InEdnCompete;

	// Token: 0x04000A40 RID: 2624
	[NonSerialized]
	public List<CustomNavigationPoint> List_0;

	// Token: 0x04000A41 RID: 2625
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04000A42 RID: 2626
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x02002234 RID: 8756
	[CompilerGenerated]
	[Serializable]
	public class Class132
	{
		// Token: 0x06010DAF RID: 69039 RVA: 0x0022F439 File Offset: 0x0022D639
		public bool method_0(CustomNavigationPoint x)
		{
			return true;
		}

		// Token: 0x0400D01E RID: 53278
		public static readonly GClass409.Class132 class132_0 = new GClass409.Class132();

		// Token: 0x0400D01F RID: 53279
		public static Func<CustomNavigationPoint, bool> func_0;
	}
}
