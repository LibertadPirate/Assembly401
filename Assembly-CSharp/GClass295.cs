using System;
using EFT;
using UnityEngine;

// Token: 0x020001AD RID: 429
public class GClass295 : GClass177<GClass26>
{
	// Token: 0x060009FF RID: 2559 RVA: 0x0017C35E File Offset: 0x0017A55E
	public GClass295(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x0017C367 File Offset: 0x0017A567
	public override void Awake()
	{
		this.Float_0 = Time.time + 20f;
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x0028F1BC File Offset: 0x0028D3BC
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 10f;
			if (this.Bool_0)
			{
				Debug.LogError("ChangeToMain");
				this.BotOwner_0.WeaponManager.Selector.ChangeToMain();
			}
			else
			{
				Debug.LogError("Melee");
				this.BotOwner_0.WeaponManager.Selector.ChangeToMelee();
			}
			this.Bool_0 = !this.Bool_0;
		}
		this.BotOwner_0.StopMove();
	}

	// Token: 0x04000846 RID: 2118
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000847 RID: 2119
	[NonSerialized]
	public bool Bool_0;
}
