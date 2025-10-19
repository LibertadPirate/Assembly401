using System;
using UnityEngine;

// Token: 0x020004B5 RID: 1205
[Serializable]
public class BotLocationModifier
{
	// Token: 0x060028C6 RID: 10438 RVA: 0x00316B60 File Offset: 0x00314D60
	public void Validate()
	{
		this.method_0(ref this.AccuracySpeed);
		this.method_0(ref this.Scattering);
		this.method_0(ref this.GainSight);
		this.method_0(ref this.MarksmanAccuratyCoef);
		this.method_0(ref this.VisibleDistance);
		this.method_0(ref this.DistToSleep);
		this.method_0(ref this.DistToActivate);
	}

	// Token: 0x060028C7 RID: 10439 RVA: 0x00191D99 File Offset: 0x0018FF99
	public void method_0(ref float val)
	{
		if (val <= 0.001f)
		{
			Debug.LogError("Wrong location map modification parameter in taxonomy. fix it manually!");
			val = 1f;
		}
	}

	// Token: 0x04001D0E RID: 7438
	public float AccuracySpeed = 1f;

	// Token: 0x04001D0F RID: 7439
	public float Scattering = 1f;

	// Token: 0x04001D10 RID: 7440
	public float GainSight = 1f;

	// Token: 0x04001D11 RID: 7441
	public float MarksmanAccuratyCoef = 1f;

	// Token: 0x04001D12 RID: 7442
	public float VisibleDistance = 1f;

	// Token: 0x04001D13 RID: 7443
	public float DistToSleep = 240f;

	// Token: 0x04001D14 RID: 7444
	public float DistToActivate = 220f;

	// Token: 0x04001D15 RID: 7445
	public float LeaveDist = 300f;

	// Token: 0x04001D16 RID: 7446
	public float DistToPersueAxemanCoef = 1f;

	// Token: 0x04001D17 RID: 7447
	public float MinExfiltrationTime;

	// Token: 0x04001D18 RID: 7448
	public float MaxExfiltrationTime;

	// Token: 0x04001D19 RID: 7449
	public AdditionalHostilitySettings[] AdditionalHostilitySettings;

	// Token: 0x04001D1A RID: 7450
	public float LockSpawnStartTime = 10f;

	// Token: 0x04001D1B RID: 7451
	public float LockSpawnStartTimePvE = 10f;

	// Token: 0x04001D1C RID: 7452
	public float LockSpawnStepTime = 50f;

	// Token: 0x04001D1D RID: 7453
	public float LockSpawnStepTimePvE = 50f;

	// Token: 0x04001D1E RID: 7454
	public float LockSpawnCheckRadius = 150f;

	// Token: 0x04001D1F RID: 7455
	public float LockSpawnCheckRadiusPvE = 150f;

	// Token: 0x04001D20 RID: 7456
	public int NonWaveSpawnBotsLimitPerPlayer = 10;

	// Token: 0x04001D21 RID: 7457
	public int NonWaveSpawnBotsLimitPerPlayerPvE = 15;

	// Token: 0x04001D22 RID: 7458
	public float FogVisibilitySpeedCoef;

	// Token: 0x04001D23 RID: 7459
	public float FogVisibilityDistanceCoef;

	// Token: 0x04001D24 RID: 7460
	public float RainVisibilitySpeedCoef;

	// Token: 0x04001D25 RID: 7461
	public float RainVisibilityDistanceCoef;
}
