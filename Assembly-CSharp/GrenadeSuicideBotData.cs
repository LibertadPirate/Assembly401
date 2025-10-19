using System;
using EFT;
using UnityEngine;

// Token: 0x020003C4 RID: 964
public class GrenadeSuicideBotData : GClass429
{
	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x06001F08 RID: 7944 RVA: 0x0018B873 File Offset: 0x00189A73
	// (set) Token: 0x06001F09 RID: 7945 RVA: 0x0018B87B File Offset: 0x00189A7B
	public bool Stay { get; set; }

	// Token: 0x06001F0A RID: 7946 RVA: 0x0018B884 File Offset: 0x00189A84
	public GrenadeSuicideBotData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001F0B RID: 7947 RVA: 0x002F2580 File Offset: 0x002F0780
	public void UpdateByNode()
	{
		if (this.Data == null || Time.time - this.LastSetData > 20f)
		{
			this.Data = GClass577.GetSuicideData(this.BotOwner_0.Position, this.BotOwner_0.LookDirection);
			this.BotOwner_0.WeaponManager.Grenades.SetThrowData(this.Data);
			if (this.BotOwner_0.WeaponManager.Grenades.GetGrenadeCount() <= 1)
			{
				this.Stay = true;
				this.BotOwner_0.BewareGrenade.IgnoreGrenadesForSec(20f);
			}
		}
		this.BotOwner_0.WeaponManager.Grenades.DoThrow();
	}

	// Token: 0x0400165C RID: 5724
	[NonSerialized]
	public AIGreanageThrowData Data;

	// Token: 0x0400165D RID: 5725
	[NonSerialized]
	public float LastSetData;
}
