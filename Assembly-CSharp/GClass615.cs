using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020004AE RID: 1198
public class GClass615
{
	// Token: 0x170006EB RID: 1771
	// (get) Token: 0x0600288F RID: 10383 RVA: 0x00191AC2 File Offset: 0x0018FCC2
	public BotSettingsComponents BotSettingsComponents_0 { get; }

	// Token: 0x170006EC RID: 1772
	// (get) Token: 0x06002890 RID: 10384 RVA: 0x00191ACA File Offset: 0x0018FCCA
	public float PriorityScatter1meter
	{
		get
		{
			return this.ScatteringSettingsClass.CurrentScattering.PriorityScatter1meter * this._priorityScatteringCoef;
		}
	}

	// Token: 0x170006ED RID: 1773
	// (get) Token: 0x06002891 RID: 10385 RVA: 0x00191AE3 File Offset: 0x0018FCE3
	public float PriorityScatter10meter
	{
		get
		{
			return this.ScatteringSettingsClass.CurrentScattering.PriorityScatter10meter * this._priorityScatteringCoef;
		}
	}

	// Token: 0x170006EE RID: 1774
	// (get) Token: 0x06002892 RID: 10386 RVA: 0x00191AFC File Offset: 0x0018FCFC
	public float PriorityScatter100meter
	{
		get
		{
			return this.ScatteringSettingsClass.CurrentScattering.PriorityScatter100meter * this._priorityScatteringCoef;
		}
	}

	// Token: 0x170006EF RID: 1775
	// (get) Token: 0x06002893 RID: 10387 RVA: 0x00191B15 File Offset: 0x0018FD15
	public float CurrentMaxScatter
	{
		get
		{
			return this.BotSettingsComponents_0.Scattering.MaxScatter * this._scatteringCoef;
		}
	}

	// Token: 0x170006F0 RID: 1776
	// (get) Token: 0x06002894 RID: 10388 RVA: 0x00191B2E File Offset: 0x0018FD2E
	public float CurrentWorkingScatter
	{
		get
		{
			return this.BotSettingsComponents_0.Scattering.WorkingScatter * this._scatteringCoef;
		}
	}

	// Token: 0x170006F1 RID: 1777
	// (get) Token: 0x06002895 RID: 10389 RVA: 0x00191B47 File Offset: 0x0018FD47
	public float CurrentMinScatter
	{
		get
		{
			return this.BotSettingsComponents_0.Scattering.MinScatter * this._scatteringCoef;
		}
	}

	// Token: 0x170006F2 RID: 1778
	// (get) Token: 0x06002896 RID: 10390 RVA: 0x00191B60 File Offset: 0x0018FD60
	public float CurrentPrecicingSpeed
	{
		get
		{
			return this.BotSettingsComponents_0.Aiming.BETTER_PRECICING_COEF * this._precicingSpeedCoef;
		}
	}

	// Token: 0x170006F3 RID: 1779
	// (get) Token: 0x06002897 RID: 10391 RVA: 0x00191B79 File Offset: 0x0018FD79
	public float CurrentScatteringUp
	{
		get
		{
			return this.BotSettingsComponents_0.Scattering.SpeedUp * this._accuratySpeedCoef;
		}
	}

	// Token: 0x170006F4 RID: 1780
	// (get) Token: 0x06002898 RID: 10392 RVA: 0x00191B92 File Offset: 0x0018FD92
	public float CurrentAccuratySpeed
	{
		get
		{
			return this.BotSettingsComponents_0.Core.AccuratySpeed * this._accuratySpeedCoef;
		}
	}

	// Token: 0x170006F5 RID: 1781
	// (get) Token: 0x06002899 RID: 10393 RVA: 0x00191BAB File Offset: 0x0018FDAB
	public float CurrentLayChance
	{
		get
		{
			return this.BotSettingsComponents_0.Mind.PANIC_LAY_WEIGHT * this._layChanceDangerCoef;
		}
	}

	// Token: 0x170006F6 RID: 1782
	// (get) Token: 0x0600289A RID: 10394 RVA: 0x00191BC4 File Offset: 0x0018FDC4
	public float CurrentVisibleDistance
	{
		get
		{
			return this.BotSettingsComponents_0.Core.VisibleDistance * this._visibleDistCoef;
		}
	}

	// Token: 0x170006F7 RID: 1783
	// (get) Token: 0x0600289B RID: 10395 RVA: 0x00191BDD File Offset: 0x0018FDDD
	public float RuntimeVisionEffectsK
	{
		get
		{
			return this.BotSettingsComponents_0.Look.BASE_RUNTIME_EFFECT_K * this._runtimeVisionEffectK;
		}
	}

	// Token: 0x170006F8 RID: 1784
	// (get) Token: 0x0600289C RID: 10396 RVA: 0x00191BF6 File Offset: 0x0018FDF6
	public float CurrentScattering
	{
		get
		{
			return this.BotSettingsComponents_0.Core.ScatteringPerMeter * this._scatteringCoef;
		}
	}

	// Token: 0x170006F9 RID: 1785
	// (get) Token: 0x0600289D RID: 10397 RVA: 0x00191C0F File Offset: 0x0018FE0F
	public float CurrentScatteringClose
	{
		get
		{
			return this.BotSettingsComponents_0.Core.ScatteringClosePerMeter * this._scatteringCoef;
		}
	}

	// Token: 0x170006FA RID: 1786
	// (get) Token: 0x0600289E RID: 10398 RVA: 0x00191C28 File Offset: 0x0018FE28
	public float CurrentHearingSense
	{
		get
		{
			return this.BotSettingsComponents_0.Core.HearingSense * this._hearingDistCoef;
		}
	}

	// Token: 0x170006FB RID: 1787
	// (get) Token: 0x0600289F RID: 10399 RVA: 0x00191C41 File Offset: 0x0018FE41
	public float CurrentHoldDownAutoFire
	{
		get
		{
			return this.BotSettingsComponents_0.Shoot.BASE_AUTOMATIC_TIME * this._triggerDownDelay;
		}
	}

	// Token: 0x170006FC RID: 1788
	// (get) Token: 0x060028A0 RID: 10400 RVA: 0x00191C5A File Offset: 0x0018FE5A
	public float CurrentHoldDownSingleShot
	{
		get
		{
			return this.BotSettingsComponents_0.Shoot.FINGER_HOLD_SINGLE_SHOT * this._triggerDownDelay;
		}
	}

	// Token: 0x170006FD RID: 1789
	// (get) Token: 0x060028A1 RID: 10401 RVA: 0x00191C73 File Offset: 0x0018FE73
	public float CurrentHoldDownStationaryBullet
	{
		get
		{
			return this.BotSettingsComponents_0.Shoot.FINGER_HOLD_STATIONARY_BULLET * this._triggerDownDelay;
		}
	}

	// Token: 0x170006FE RID: 1790
	// (get) Token: 0x060028A2 RID: 10402 RVA: 0x00191C8C File Offset: 0x0018FE8C
	public float CurrentHoldDownStationaryGrenade
	{
		get
		{
			return this.BotSettingsComponents_0.Shoot.FINGER_HOLD_STATIONARY_GRENADE * this._triggerDownDelay;
		}
	}

	// Token: 0x170006FF RID: 1791
	// (get) Token: 0x060028A3 RID: 10403 RVA: 0x00191CA5 File Offset: 0x0018FEA5
	public float CloseHearingSense
	{
		get
		{
			return this.BotSettingsComponents_0.Hearing.CLOSE_DIST * this._hearingDistCoef;
		}
	}

	// Token: 0x17000700 RID: 1792
	// (get) Token: 0x060028A4 RID: 10404 RVA: 0x00191CBE File Offset: 0x0018FEBE
	public float FarHearingSense
	{
		get
		{
			return this.BotSettingsComponents_0.Hearing.FAR_DIST * this._hearingDistCoef;
		}
	}

	// Token: 0x17000701 RID: 1793
	// (get) Token: 0x060028A5 RID: 10405 RVA: 0x00191CD7 File Offset: 0x0018FED7
	public float WaitInCoverBetweenShotsSecCurrent
	{
		get
		{
			return this.BotSettingsComponents_0.Core.WaitInCoverBetweenShotsSec * this._waitInCoverCoef;
		}
	}

	// Token: 0x060028A6 RID: 10406 RVA: 0x00315034 File Offset: 0x00313234
	public GClass615(BotSettingsComponents mainSettings, ScatteringSettingsClass scatteringSettingSettings)
	{
		this.ScatteringSettingsClass = scatteringSettingSettings;
		this.BotSettingsComponents_0 = mainSettings;
	}

	// Token: 0x060028A7 RID: 10407 RVA: 0x003150C4 File Offset: 0x003132C4
	public void Apply(BotLastBlindEffectModifierClass modif, float duractionSec = -1f)
	{
		GClass615.Class288 @class = new GClass615.Class288();
		@class.gclass615_0 = this;
		@class.modif = modif;
		if (@class.modif.IsApplyed)
		{
			return;
		}
		@class.modif.IsApplyed = true;
		this._precicingSpeedCoef *= @class.modif.PrecicingSpeedCoef;
		this._accuratySpeedCoef *= @class.modif.AccuratySpeedCoef;
		this._layChanceDangerCoef *= @class.modif.LayChanceDangerCoef;
		this._visibleDistCoef *= @class.modif.VisibleDistCoef;
		this._runtimeVisionEffectK *= @class.modif.RuntimeVisionEffectK;
		this._scatteringCoef *= @class.modif.ScatteringCoef;
		this._priorityScatteringCoef *= @class.modif.PriorityScatteringCoef;
		this._hearingDistCoef *= @class.modif.HearingDistCoef;
		this._triggerDownDelay *= @class.modif.TriggerDownDelay;
		this._waitInCoverCoef *= @class.modif.WaitInCoverCoef;
		if (duractionSec > 0f)
		{
			StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)duractionSec), false).OnTimer += @class.method_0;
		}
	}

	// Token: 0x060028A8 RID: 10408 RVA: 0x00315220 File Offset: 0x00313420
	public void Dismiss(BotLastBlindEffectModifierClass modif)
	{
		if (!modif.IsApplyed)
		{
			return;
		}
		modif.IsApplyed = false;
		this._precicingSpeedCoef /= modif.PrecicingSpeedCoef;
		this._accuratySpeedCoef /= modif.AccuratySpeedCoef;
		this._layChanceDangerCoef /= modif.LayChanceDangerCoef;
		this._visibleDistCoef /= modif.VisibleDistCoef;
		this._runtimeVisionEffectK /= modif.RuntimeVisionEffectK;
		this._priorityScatteringCoef /= modif.PriorityScatteringCoef;
		this._scatteringCoef /= modif.ScatteringCoef;
		this._hearingDistCoef /= modif.HearingDistCoef;
		this._triggerDownDelay /= modif.TriggerDownDelay;
		this._waitInCoverCoef /= modif.WaitInCoverCoef;
	}

	// Token: 0x060028A9 RID: 10409 RVA: 0x003152FC File Offset: 0x003134FC
	public bool IsParametersChanged()
	{
		float num = this._precicingSpeedCoef * this._accuratySpeedCoef * this._layChanceDangerCoef * this._visibleDistCoef * this._runtimeVisionEffectK * this._scatteringCoef * this._priorityScatteringCoef * this._hearingDistCoef * this._triggerDownDelay * this._waitInCoverCoef;
		return num > 1.01f || num < 0.99f;
	}

	// Token: 0x04001C42 RID: 7234
	public float _precicingSpeedCoef = 1f;

	// Token: 0x04001C43 RID: 7235
	public float _accuratySpeedCoef = 1f;

	// Token: 0x04001C44 RID: 7236
	public float _layChanceDangerCoef = 1f;

	// Token: 0x04001C45 RID: 7237
	public float _visibleDistCoef = 1f;

	// Token: 0x04001C46 RID: 7238
	public float _runtimeVisionEffectK = 1f;

	// Token: 0x04001C47 RID: 7239
	public float _scatteringCoef = 1f;

	// Token: 0x04001C48 RID: 7240
	public float _priorityScatteringCoef = 1f;

	// Token: 0x04001C49 RID: 7241
	public float _hearingDistCoef = 1f;

	// Token: 0x04001C4A RID: 7242
	public float _waitInCoverCoef = 1f;

	// Token: 0x04001C4B RID: 7243
	public float _triggerDownDelay = 1f;

	// Token: 0x04001C4C RID: 7244
	[NonSerialized]
	public ScatteringSettingsClass ScatteringSettingsClass;

	// Token: 0x04001C4D RID: 7245
	[CompilerGenerated]
	[NonSerialized]
	public BotSettingsComponents BotSettingsComponents_0_1;

	// Token: 0x020022E7 RID: 8935
	[CompilerGenerated]
	public class Class288
	{
		// Token: 0x06010F5F RID: 69471 RVA: 0x0023086C File Offset: 0x0022EA6C
		public void method_0()
		{
			this.gclass615_0.Dismiss(this.modif);
		}

		// Token: 0x0400D1FB RID: 53755
		public GClass615 gclass615_0;

		// Token: 0x0400D1FC RID: 53756
		public BotLastBlindEffectModifierClass modif;
	}
}
