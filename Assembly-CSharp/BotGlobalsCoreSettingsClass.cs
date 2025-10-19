using System;

// Token: 0x020004AA RID: 1194
public class BotGlobalsCoreSettingsClass
{
	// Token: 0x06002884 RID: 10372 RVA: 0x00314A24 File Offset: 0x00312C24
	public BotGlobalsCoreSettingsClass()
	{
	}

	// Token: 0x06002885 RID: 10373 RVA: 0x00314AC0 File Offset: 0x00312CC0
	public BotGlobalsCoreSettingsClass(BotGlobalsCoreSettingsClass core)
	{
		this.VisibleAngle = core.VisibleAngle;
		this.VisibleDistance = core.VisibleDistance;
		this.ScatteringPerMeter = core.ScatteringPerMeter;
		this.DamageCoeff = core.DamageCoeff;
		this.HearingSense = core.HearingSense;
		this.CanRun = core.CanRun;
		this.CanGrenade = core.CanGrenade;
		this.AimingType = core.AimingType;
		this.PistolFireDistancePref = core.PistolFireDistancePref;
		this.ShotgunFireDistancePref = core.ShotgunFireDistancePref;
		this.RifleFireDistancePref = core.RifleFireDistancePref;
		this.AccuratySpeed = core.AccuratySpeed;
	}

	// Token: 0x04001C23 RID: 7203
	public float VisibleAngle = 110f;

	// Token: 0x04001C24 RID: 7204
	public float VisibleDistance = 137f;

	// Token: 0x04001C25 RID: 7205
	public float ScatteringPerMeter = 0.08f;

	// Token: 0x04001C26 RID: 7206
	public float ScatteringClosePerMeter = 0.12f;

	// Token: 0x04001C27 RID: 7207
	public float DamageCoeff = 1.2f;

	// Token: 0x04001C28 RID: 7208
	public float HearingSense = 0.65f;

	// Token: 0x04001C29 RID: 7209
	public bool CanRun = true;

	// Token: 0x04001C2A RID: 7210
	public bool CanGrenade = true;

	// Token: 0x04001C2B RID: 7211
	public AimingType AimingType;

	// Token: 0x04001C2C RID: 7212
	public float PistolFireDistancePref = 35f;

	// Token: 0x04001C2D RID: 7213
	public float ShotgunFireDistancePref = 50f;

	// Token: 0x04001C2E RID: 7214
	public float RifleFireDistancePref = 100f;

	// Token: 0x04001C2F RID: 7215
	public float AccuratySpeed = 0.3f;

	// Token: 0x04001C30 RID: 7216
	public float WaitInCoverBetweenShotsSec = 2f;
}
