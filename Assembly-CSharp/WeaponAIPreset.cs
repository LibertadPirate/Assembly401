using System;

// Token: 0x020002CC RID: 716
public class WeaponAIPreset
{
	// Token: 0x06001489 RID: 5257 RVA: 0x001838BC File Offset: 0x00181ABC
	public WeaponAIPreset(float baseShift, float xzCoef, Func<float> triggerDownTime, Func<float> holdTriggerUpTime, EWeaponAIPresetType weaponAIPresetType)
	{
		this.BaseShift = baseShift;
		this.XZ_COEF = xzCoef;
		this.TriggerDownTime = triggerDownTime;
		this.HoldTriggerUpTime = holdTriggerUpTime;
		this.WeaponAIPresetType = weaponAIPresetType;
	}

	// Token: 0x04000FA0 RID: 4000
	public float BaseShift;

	// Token: 0x04000FA1 RID: 4001
	public float XZ_COEF;

	// Token: 0x04000FA2 RID: 4002
	public Func<float> TriggerDownTime;

	// Token: 0x04000FA3 RID: 4003
	public Func<float> HoldTriggerUpTime;

	// Token: 0x04000FA4 RID: 4004
	public EWeaponAIPresetType WeaponAIPresetType;
}
