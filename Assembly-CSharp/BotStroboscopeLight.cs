using System;
using EFT;
using UnityEngine;

// Token: 0x0200029E RID: 670
public class BotStroboscopeLight : GClass429
{
	// Token: 0x06001266 RID: 4710 RVA: 0x00182051 File Offset: 0x00180251
	public BotStroboscopeLight(BotOwner owner, BotLight light) : base(owner)
	{
		this.Light = light;
		this.CanUse = GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Look.CAN_USE_STRIBOSCOPE);
		this.CanUse = false;
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x0018208D File Offset: 0x0018028D
	public void EnableFor(float period)
	{
		if (!this.CanUse)
		{
			return;
		}
		this.Enabled = true;
		this.EndTotal = Time.time + period;
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x002B2460 File Offset: 0x002B0660
	public void ManualUpdate()
	{
		if (!this.Enabled)
		{
			return;
		}
		if (this.EndTotal < Time.time)
		{
			this.Enabled = false;
			return;
		}
		if (this.NextSwitch < Time.time)
		{
			this.NextSwitch = Time.time + 0.1f;
			this.Switcher = !this.Switcher;
			if (this.Switcher)
			{
				this.Light.TurnOn(true);
				return;
			}
			this.Light.TurnOff(false, true);
		}
	}

	// Token: 0x04000E5D RID: 3677
	[NonSerialized]
	public bool CanUse;

	// Token: 0x04000E5E RID: 3678
	[NonSerialized]
	public bool Switcher;

	// Token: 0x04000E5F RID: 3679
	[NonSerialized]
	public bool Enabled;

	// Token: 0x04000E60 RID: 3680
	[NonSerialized]
	public float NextSwitch;

	// Token: 0x04000E61 RID: 3681
	[NonSerialized]
	public float EndTotal;

	// Token: 0x04000E62 RID: 3682
	[NonSerialized]
	public BotLight Light;

	// Token: 0x04000E63 RID: 3683
	[NonSerialized]
	public const float SWITCH_PERIOD = 0.1f;
}
