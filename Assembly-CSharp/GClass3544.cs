using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02001B82 RID: 7042
public class GClass3544 : GClass3542
{
	// Token: 0x1700247E RID: 9342
	// (get) Token: 0x0600D613 RID: 54803 RVA: 0x00205A9B File Offset: 0x00203C9B
	// (set) Token: 0x0600D614 RID: 54804 RVA: 0x00205AA3 File Offset: 0x00203CA3
	public EPlayerSide PlayerSide { get; set; }

	// Token: 0x0600D615 RID: 54805 RVA: 0x00205AAC File Offset: 0x00203CAC
	public void Invoke(EPlayerSide playerSide)
	{
		this.PlayerSide = playerSide;
		base.Invoke();
	}

	// Token: 0x0600D616 RID: 54806 RVA: 0x00205ABB File Offset: 0x00203CBB
	public override void Reset()
	{
		this.PlayerSide = (EPlayerSide)0;
	}

	// Token: 0x0400A519 RID: 42265
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerSide EplayerSide_0;
}
