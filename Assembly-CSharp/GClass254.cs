using System;
using EFT;
using UnityEngine;

// Token: 0x020001BA RID: 442
public class GClass254 : GClass200<GClass26>
{
	// Token: 0x06000A22 RID: 2594 RVA: 0x0017C4C9 File Offset: 0x0017A6C9
	public GClass254(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A23 RID: 2595 RVA: 0x0029010C File Offset: 0x0028E30C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		bool val = base.method_0(true) == DoorInteractionStatus.CanRun;
		if (this.TargetPosition == null)
		{
			BotEventDebug botEventDebug = UnityEngine.Object.FindObjectOfType<BotEventDebug>();
			if (botEventDebug != null)
			{
				this.TargetPosition = botEventDebug;
			}
			return;
		}
		this.method_5();
		if (!this.TargetPosition.CanBeUsed)
		{
			this.CustomNavigationPoint_0 = null;
			this.BotOwner_0.StopMove();
			return;
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			return;
		}
		GClass369.DebugDrawArc(this.CustomNavigationPoint_0.Position, this.BotOwner_0.Position, 1f, 0.1f, Color.green);
		if (!this.WithRestart && this.BotOwner_0.Memory.IsInCover)
		{
			return;
		}
		this.BotOwner_0.Sprint(val, true);
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover && this.BotOwner_0.Mover.IsComeTo(-1f, true, null))
		{
			this.BotOwner_0.Sprint(false, false);
			this.BotOwner_0.Memory.ComeToPoint();
			this.BotOwner_0.StopMove();
			return;
		}
		this.BotOwner_0.GoToPoint(this.CustomNavigationPoint_0.Position, false, -1f, false, false, true, false, false);
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x00290248 File Offset: 0x0028E448
	public void method_5()
	{
		if (this.Float_0 > Time.time)
		{
			return;
		}
		this.Float_0 = Time.time + 3f;
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, null, false, 1000);
		this.CustomNavigationPoint_0 = closestPoint;
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x0017C4D9 File Offset: 0x0017A6D9
	public void method_6()
	{
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.StopMove();
	}

	// Token: 0x04000882 RID: 2178
	public bool WithRestart = true;

	// Token: 0x04000883 RID: 2179
	public BotEventDebug TargetPosition;

	// Token: 0x04000884 RID: 2180
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04000885 RID: 2181
	[NonSerialized]
	public float Float_0;
}
