using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020001BD RID: 445
public class GClass303 : GClass177<GClass26>
{
	// Token: 0x06000A2E RID: 2606 RVA: 0x0017C551 File Offset: 0x0017A751
	public GClass303(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x002907B8 File Offset: 0x0028E9B8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return;
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			this.method_0();
			return;
		}
		this.BotOwner_0.GoToPoint(this.CustomNavigationPoint_0);
		if ((this.BotOwner_0.Destination - this.BotOwner_0.Transform.position).Value.magnitude < this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST)
		{
			this.BotOwner_0.StopMove();
			this.BotOwner_0.Memory.ComeToPoint();
		}
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x00290884 File Offset: 0x0028EA84
	public void method_0()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 2f;
			this.CustomNavigationPoint_0 = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, new Func<GroupPoint, bool>(GClass303.Class121.class121_0.method_0), false, 1000);
		}
	}

	// Token: 0x04000890 RID: 2192
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04000891 RID: 2193
	[NonSerialized]
	public float Float_0;

	// Token: 0x02002224 RID: 8740
	[CompilerGenerated]
	[Serializable]
	public class Class121
	{
		// Token: 0x06010D90 RID: 69008 RVA: 0x0022F265 File Offset: 0x0022D465
		public bool method_0(GroupPoint x)
		{
			return x.PointWithNeighborType == PointWithNeighborType.cover && x.CoverLevel == CoverLevel.Stay;
		}

		// Token: 0x0400D00B RID: 53259
		public static readonly GClass303.Class121 class121_0 = new GClass303.Class121();

		// Token: 0x0400D00C RID: 53260
		public static Func<GroupPoint, bool> func_0;
	}
}
