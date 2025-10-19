using System;
using EFT;
using UnityEngine;

// Token: 0x020001B9 RID: 441
public class GClass301 : GClass177<GClass26>
{
	// Token: 0x06000A20 RID: 2592 RVA: 0x0017C4B5 File Offset: 0x0017A6B5
	public GClass301(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x00290054 File Offset: 0x0028E254
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 5f;
			if (this.Bool_0)
			{
				this.Vector3_0 = Vector3.right;
			}
			else
			{
				this.Vector3_0 = Vector3.left;
			}
			this.Vector3_0 = GClass855.RotateOnAngUp(this.Vector3_0, GClass856.Random(-20f, 20f));
			this.Bool_0 = !this.Bool_0;
		}
		GClass810.DebugArrow(this.BotOwner_0.Position, this.Vector3_0, Color.yellow, 4f, true);
		this.BotOwner_0.Steering.LookToDirection(this.Vector3_0, 100f);
	}

	// Token: 0x0400087F RID: 2175
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000880 RID: 2176
	[NonSerialized]
	public Vector3 Vector3_0 = Vector3.right;

	// Token: 0x04000881 RID: 2177
	[NonSerialized]
	public float Float_0;
}
