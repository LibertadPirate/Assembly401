using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020002B4 RID: 692
public class BotSmokeGrenade : GClass429
{
	// Token: 0x17000455 RID: 1109
	// (get) Token: 0x06001348 RID: 4936 RVA: 0x00182B02 File Offset: 0x00180D02
	// (set) Token: 0x06001349 RID: 4937 RVA: 0x00182B0A File Offset: 0x00180D0A
	public bool IsInSmoke { get; set; }

	// Token: 0x17000456 RID: 1110
	// (get) Token: 0x0600134A RID: 4938 RVA: 0x00182B13 File Offset: 0x00180D13
	public Vector3 PlaceToShoot
	{
		get
		{
			return this.LastPlace.Position + Vector3.up * 1.3f;
		}
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x00182B34 File Offset: 0x00180D34
	public BotSmokeGrenade(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x00182B48 File Offset: 0x00180D48
	public void SmokeEnter(int throwableId)
	{
		this.AffectedSmokes.Add(throwableId);
		this.method_0();
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x00182B5D File Offset: 0x00180D5D
	public void SmokeExit(int throwableId)
	{
		this.AffectedSmokes.Remove(throwableId);
		this.method_0();
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x002B6C50 File Offset: 0x002B4E50
	public bool ShallShoot()
	{
		if (!this.WillShootToSmoke)
		{
			return false;
		}
		if (this.NextCheckTime > Time.time)
		{
			return this.WillShootToSmoke;
		}
		this.NextCheckTime = Time.time + this.BotOwner_0.Settings.FileSettings.Grenade.SMOKE_CHECK_DELTA;
		if (this.LastPlace == null)
		{
			this.WillShootToSmoke = false;
			return this.WillShootToSmoke;
		}
		Vector3 placeToShoot = this.PlaceToShoot;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy != null)
		{
			bool flag2 = (goalEnemy.EnemyLastPosition - placeToShoot).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Grenade.CLOSE_TO_SMOKE_TO_SHOOT_SQRT;
			flag = (Time.time - goalEnemy.TimeLastSeen < this.BotOwner_0.Settings.FileSettings.Grenade.CLOSE_TO_SMOKE_TIME_DELTA && flag2);
		}
		if (!flag)
		{
			PlaceForCheck placeForCheck = this.BotOwner_0.BotsGroup.YoungestFastPlace(this.BotOwner_0, 50f, 15f);
			if (placeForCheck != null)
			{
				bool flag3 = (placeForCheck.Position - placeToShoot).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Grenade.CLOSE_TO_SMOKE_TO_SHOOT_SQRT;
				flag = (Time.time - placeForCheck.CreatedTime < this.BotOwner_0.Settings.FileSettings.Grenade.CLOSE_TO_SMOKE_TIME_DELTA && flag3);
			}
		}
		if (!flag)
		{
			this.WillShootToSmoke = false;
			return this.WillShootToSmoke;
		}
		Vector3 direction = placeToShoot - this.BotOwner_0.WeaponRoot.position;
		float num = direction.magnitude * 0.9f;
		Ray ray = new Ray(this.BotOwner_0.WeaponRoot.position, direction);
		if (Physics.Raycast(ray, num, LayerMaskClass.HighPolyWithTerrainMask))
		{
			Debug.DrawRay(ray.origin, ray.direction * num, Color.red, 0.1f);
			this.WillShootToSmoke = false;
			return this.WillShootToSmoke;
		}
		Debug.DrawRay(ray.origin, ray.direction * num, Color.green, 0.1f);
		this.WillShootToSmoke = true;
		return this.WillShootToSmoke;
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x002B6E88 File Offset: 0x002B5088
	public void AddSmokeGrenadeData(GClass578 place)
	{
		if (GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Grenade.AMBUSH_IF_SMOKE_IN_ZONE_100))
		{
			this.BotOwner_0.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Ambush, true, this.BotOwner_0.Settings.FileSettings.Grenade.AMBUSH_IF_SMOKE_RETURN_TO_ATTACK_SEC);
		}
		this.LastPlace = place;
		this.WillShootToSmoke = GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Grenade.SHOOT_TO_SMOKE_CHANCE_100);
		float radius = place.Radius;
		float duration = place.Duration;
		BotOwner botOwner_ = this.BotOwner_0;
		if ((place.Position - botOwner_.Position).magnitude < radius * this.BotOwner_0.Settings.FileSettings.Grenade.BE_ATTENTION_COEF)
		{
			List<CustomNavigationPoint> closePoints = botOwner_.BotsGroup.CoverPointMaster.GetClosePoints(place.Position, botOwner_, radius * this.BotOwner_0.Settings.FileSettings.Grenade.SIZE_SPOTTED_COEF);
			for (int i = 0; i < closePoints.Count; i++)
			{
				closePoints[i].Spotted(duration);
			}
		}
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x002B6FB4 File Offset: 0x002B51B4
	public void method_0()
	{
		bool isInSmoke = this.IsInSmoke;
		this.IsInSmoke = (this.AffectedSmokes.Count > 0);
		if (isInSmoke == this.IsInSmoke)
		{
			return;
		}
		if (this.IsInSmoke)
		{
			if (this.SmokeModif != null)
			{
				this.BotOwner_0.Settings.Current.Dismiss(this.SmokeModif);
			}
			this.SmokeModif = new BotLastBlindEffectModifierClass(this.BotOwner_0.Settings.FileSettings.Change.SMOKE_PRECICING, this.BotOwner_0.Settings.FileSettings.Change.SMOKE_ACCURATY, this.BotOwner_0.Settings.FileSettings.Change.SMOKE_LAY_CHANCE, this.BotOwner_0.Settings.FileSettings.Change.SMOKE_VISION_DIST, this.BotOwner_0.Settings.FileSettings.Change.SMOKE_GAIN_SIGHT, this.BotOwner_0.Settings.FileSettings.Change.SMOKE_SCATTERING, this.BotOwner_0.Settings.FileSettings.Change.SMOKE_HEARING, this.BotOwner_0.Settings.FileSettings.Change.SMOKE_SCATTERING, 1f);
			this.BotOwner_0.Settings.Current.Apply(this.SmokeModif, -1f);
			return;
		}
		this.BotOwner_0.Settings.Current.Dismiss(this.SmokeModif);
	}

	// Token: 0x04000ED8 RID: 3800
	[NonSerialized]
	public HashSet<int> AffectedSmokes = new HashSet<int>();

	// Token: 0x04000ED9 RID: 3801
	[NonSerialized]
	public BotLastBlindEffectModifierClass SmokeModif;

	// Token: 0x04000EDA RID: 3802
	[NonSerialized]
	public GClass578 LastPlace;

	// Token: 0x04000EDB RID: 3803
	[NonSerialized]
	public bool WillShootToSmoke;

	// Token: 0x04000EDC RID: 3804
	[NonSerialized]
	public float NextCheckTime;

	// Token: 0x04000EDD RID: 3805
	[NonSerialized]
	public float SmokeEndTime;
}
