using System;

// Token: 0x020004AD RID: 1197
public class BotLastBlindEffectModifierClass
{
	// Token: 0x0600288D RID: 10381 RVA: 0x00314EE8 File Offset: 0x003130E8
	public BotLastBlindEffectModifierClass()
	{
	}

	// Token: 0x0600288E RID: 10382 RVA: 0x00314F6C File Offset: 0x0031316C
	public BotLastBlindEffectModifierClass(float precicingSpeedCoef, float accuratySpeedCoef, float layChanceDangerCoef, float visibleDistCoef, float runtimeVisionEffectK, float scatteringCoef, float hearingDistCoef, float priorityScatteringCoef, float triggerDownDelay)
	{
		this.PriorityScatteringCoef = priorityScatteringCoef;
		this.PrecicingSpeedCoef = precicingSpeedCoef;
		this.AccuratySpeedCoef = accuratySpeedCoef;
		this.LayChanceDangerCoef = layChanceDangerCoef;
		this.VisibleDistCoef = visibleDistCoef;
		this.RuntimeVisionEffectK = runtimeVisionEffectK;
		this.ScatteringCoef = scatteringCoef;
		this.HearingDistCoef = hearingDistCoef;
		this.TriggerDownDelay = triggerDownDelay;
	}

	// Token: 0x04001C37 RID: 7223
	public float PrecicingSpeedCoef = 1f;

	// Token: 0x04001C38 RID: 7224
	public float AccuratySpeedCoef = 1f;

	// Token: 0x04001C39 RID: 7225
	public float LayChanceDangerCoef = 1f;

	// Token: 0x04001C3A RID: 7226
	public float VisibleDistCoef = 1f;

	// Token: 0x04001C3B RID: 7227
	public float RuntimeVisionEffectK = 1f;

	// Token: 0x04001C3C RID: 7228
	public float ScatteringCoef = 1f;

	// Token: 0x04001C3D RID: 7229
	public float PriorityScatteringCoef = 1f;

	// Token: 0x04001C3E RID: 7230
	public float HearingDistCoef = 1f;

	// Token: 0x04001C3F RID: 7231
	public float TriggerDownDelay = 1f;

	// Token: 0x04001C40 RID: 7232
	public float WaitInCoverCoef = 1f;

	// Token: 0x04001C41 RID: 7233
	public bool IsApplyed;
}
