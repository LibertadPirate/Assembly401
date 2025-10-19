using System;
using EFT;
using UnityEngine;

// Token: 0x020001B2 RID: 434
public class GClass298 : GClass177<GClass26>
{
	// Token: 0x06000A0B RID: 2571 RVA: 0x0017C403 File Offset: 0x0017A603
	public GClass298(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x0017C40C File Offset: 0x0017A60C
	public override void Awake()
	{
		base.Awake();
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x0028F6F0 File Offset: 0x0028D8F0
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			if (this.BotOwner_0.Memory.GoalEnemy.Distance > 10f)
			{
				if (this.Float_1 < Time.time)
				{
					this.Float_1 = Time.time + 5f;
					this.BotOwner_0.GoToPoint(this.BotOwner_0.Position, true, -1f, false, true, true, false, false);
				}
			}
			else
			{
				this.BotOwner_0.StopMove();
			}
		}
		else
		{
			this.BotOwner_0.StopMove();
		}
		this.BotOwner_0.SetPose(1f);
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 10f;
			this.BotOwner_0.Medecine.FirstAid.SetRandomPartToHeal();
			this.BotOwner_0.Medecine.FirstAid.TryApplyToCurrentPart(null, null);
		}
	}

	// Token: 0x0400085A RID: 2138
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400085B RID: 2139
	[NonSerialized]
	public float Float_1;
}
