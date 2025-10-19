using System;
using EFT;
using UnityEngine;

// Token: 0x0200042A RID: 1066
public class GClass512 : GClass511
{
	// Token: 0x060022C2 RID: 8898 RVA: 0x0018DDB8 File Offset: 0x0018BFB8
	public GClass512(BotOwner owner, PatrollingData data) : base(owner, data)
	{
	}

	// Token: 0x060022C3 RID: 8899 RVA: 0x0018DDC2 File Offset: 0x0018BFC2
	public override void Update()
	{
		base.method_2(new Action(this.method_6));
	}

	// Token: 0x060022C4 RID: 8900 RVA: 0x003032B4 File Offset: 0x003014B4
	public void method_6()
	{
		if (base.method_0())
		{
			this.PatrollingData_0.ComeToPoint();
			return;
		}
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 2.5f;
			this.PatrollingData_0.PatrolPathControl.RefreshGoToPoint();
		}
	}
}
