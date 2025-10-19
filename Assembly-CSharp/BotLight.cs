using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200029D RID: 669
public class BotLight : GClass429
{
	// Token: 0x1700043A RID: 1082
	// (get) Token: 0x06001259 RID: 4697 RVA: 0x00181F40 File Offset: 0x00180140
	public BotStroboscopeLight Stroboscope
	{
		get
		{
			return this.Stroboscope_1;
		}
	}

	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x0600125A RID: 4698 RVA: 0x00181F48 File Offset: 0x00180148
	public bool IsEnable
	{
		get
		{
			if (this.LightMod == null)
			{
				this.HaveLight = false;
				return false;
			}
			return this.LightMod.IsActive;
		}
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x00181F66 File Offset: 0x00180166
	public void UpdateStrope()
	{
		this.Stroboscope_1.ManualUpdate();
	}

	// Token: 0x1700043C RID: 1084
	// (get) Token: 0x0600125C RID: 4700 RVA: 0x00181F73 File Offset: 0x00180173
	public Player.FirearmController FirearmController_0
	{
		get
		{
			if (this.FirearmController == null)
			{
				this.FirearmController = (this.BotOwner_0.GetPlayer.HandsController as Player.FirearmController);
			}
			return this.FirearmController;
		}
	}

	// Token: 0x1700043D RID: 1085
	// (set) Token: 0x0600125D RID: 4701 RVA: 0x00181FA4 File Offset: 0x001801A4
	public bool IsInDarkPlace
	{
		set
		{
			this.IsInDarkPlace_1 = value;
			if (this.IsInDarkPlace_1)
			{
				this.TurnOn(true);
				return;
			}
			this.method_0();
		}
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x00181FC3 File Offset: 0x001801C3
	public BotLight(BotOwner owner) : base(owner)
	{
		this.Stroboscope_1 = new BotStroboscopeLight(owner, this);
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x002B21A4 File Offset: 0x002B03A4
	public float UpdateLightEnable(float curLightDist)
	{
		if (this.BotOwner_0.FlashGrenade.IsFlashed)
		{
			return curLightDist;
		}
		if (!this.HaveLight)
		{
			return curLightDist;
		}
		this.CurLightDist = curLightDist;
		bool canUseNow;
		if ((canUseNow = (this.BotOwner_0.Settings.FileSettings.Look.LightOnVisionDistance > curLightDist)) != this.CanUseNow && !this.BotOwner_0.FlashGrenade.IsFlashed)
		{
			this.CanUseNow = canUseNow;
			if (this.IsEnable && !this.CanUseNow)
			{
				this.TurnOff(true, false);
			}
			if (this.CanUseNow && this.BotOwner_0.Memory.IsPeace)
			{
				this.TurnOn(false);
			}
		}
		return this.method_1(curLightDist);
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x002B2258 File Offset: 0x002B0458
	public void FindLight()
	{
		this.HaveLight = false;
		if (this.BotOwner_0.WeaponManager.CurrentWeapon == null)
		{
			return;
		}
		List<LightComponent> list = this.BotOwner_0.WeaponManager.CurrentWeapon.Mods.GetComponents<LightComponent>().ToList<LightComponent>();
		this.HaveLight = (list.Count > 0);
		if (!this.HaveLight)
		{
			return;
		}
		this.LightMod = list.First<LightComponent>();
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x002B22C4 File Offset: 0x002B04C4
	public void TurnOff(bool dependceOnEnemy = true, bool anyTime = false)
	{
		if (this.IsInDarkPlace_1)
		{
			return;
		}
		if (this.BotOwner_0.Memory.GoalEnemy == null || !this.BotOwner_0.Memory.GoalEnemy.IsVisible || !dependceOnEnemy)
		{
			if (!this.HaveLight)
			{
				return;
			}
			if (this.IsEnable && (this.NextCanToggleTime < Time.time || anyTime))
			{
				this.NextCanToggleTime = Time.time + 3f;
				if (this.FirearmController_0 != null)
				{
					this.FirearmController_0.SetLightsState(new FirearmLightStateStruct[]
					{
						new FirearmLightStateStruct
						{
							Id = this.LightMod.Item.Id,
							IsActive = false,
							LightMode = this.LightMod.SelectedMode
						}
					}, false, true);
				}
			}
		}
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x002B23A4 File Offset: 0x002B05A4
	public void TurnOn(bool anyTime = false)
	{
		if (!this.CanUseBySettings)
		{
			return;
		}
		if (!anyTime && !this.CanUseNow)
		{
			return;
		}
		if (!this.HaveLight)
		{
			return;
		}
		if (!this.IsEnable && (this.NextCanToggleTime < Time.time || anyTime))
		{
			this.NextCanToggleTime = Time.time + 3f;
			if (this.FirearmController_0 != null)
			{
				this.FirearmController_0.SetLightsState(new FirearmLightStateStruct[]
				{
					new FirearmLightStateStruct
					{
						Id = this.LightMod.Item.Id,
						IsActive = true,
						LightMode = this.LightMod.SelectedMode
					}
				}, false, true);
			}
		}
	}

	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x06001263 RID: 4707 RVA: 0x00181FD9 File Offset: 0x001801D9
	public bool CanUseBySettings
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Look.CAN_USE_LIGHT;
		}
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x00181FF5 File Offset: 0x001801F5
	public void method_0()
	{
		if (this.IsEnable && this.BotOwner_0.Settings.FileSettings.Look.LightOnVisionDistance < this.CurLightDist)
		{
			this.TurnOff(false, true);
		}
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x0018202B File Offset: 0x0018022B
	public float method_1(float botVisibleDist)
	{
		if (this.IsEnable)
		{
			return this.BotOwner_0.Settings.FileSettings.Look.VISIBLE_DISNACE_WITH_LIGHT;
		}
		return botVisibleDist;
	}

	// Token: 0x04000E53 RID: 3667
	[NonSerialized]
	public const float DELAY = 3f;

	// Token: 0x04000E54 RID: 3668
	[NonSerialized]
	public bool HaveLight;

	// Token: 0x04000E55 RID: 3669
	[NonSerialized]
	public bool CanUseNow;

	// Token: 0x04000E56 RID: 3670
	[NonSerialized]
	public bool IsInDarkPlace_1;

	// Token: 0x04000E57 RID: 3671
	[NonSerialized]
	public float CurLightDist;

	// Token: 0x04000E58 RID: 3672
	[NonSerialized]
	public Player.FirearmController FirearmController;

	// Token: 0x04000E59 RID: 3673
	[NonSerialized]
	public float NextTimeUpdaDist;

	// Token: 0x04000E5A RID: 3674
	[NonSerialized]
	public LightComponent LightMod;

	// Token: 0x04000E5B RID: 3675
	[NonSerialized]
	public float NextCanToggleTime;

	// Token: 0x04000E5C RID: 3676
	[NonSerialized]
	public BotStroboscopeLight Stroboscope_1;
}
