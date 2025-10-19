using System;
using EFT;
using UnityEngine;

// Token: 0x020001C2 RID: 450
public class GClass305 : GClass177<GClass26>
{
	// Token: 0x06000A38 RID: 2616 RVA: 0x0017C5AE File Offset: 0x0017A7AE
	public GClass305(BotOwner bot) : base(bot)
	{
		this.Gclass178_0 = new GClass183(bot);
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x0017C5C3 File Offset: 0x0017A7C3
	public override void Awake()
	{
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x00290C38 File Offset: 0x0028EE38
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.Nullable_0 == null)
		{
			this.Nullable_0 = new Vector3?(this.BotOwner_0.Position);
			return;
		}
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			this.method_0();
			return;
		}
		if (this.BotOwner_0.WeaponManager.Stationary.Taken)
		{
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
		}
		else
		{
			this.GoToStationary();
		}
		this.BotOwner_0.Sprint(this.Bool_0, true);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
	}

	// Token: 0x06000A3B RID: 2619 RVA: 0x00290CE0 File Offset: 0x0028EEE0
	public void method_0()
	{
		StationaryWeaponLink stationaryWeaponLink = this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, true, -1f, false);
		if (stationaryWeaponLink != null)
		{
			this.BotOwner_0.WeaponManager.Stationary.SetTargetStationary(stationaryWeaponLink);
		}
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x00290D44 File Offset: 0x0028EF44
	public void method_1()
	{
		if (this.Float_1 < Time.time)
		{
			this.Bool_1 = !this.Bool_1;
			this.BotOwner_0.ShootData.ShootController.SetTriggerPressed(this.Bool_1);
			this.Float_1 = Time.time + (this.Bool_1 ? 20f : 30f);
		}
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x00290DA8 File Offset: 0x0028EFA8
	public void method_2()
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			StationaryWeaponLink stationaryWeaponLink = this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, true, -1f, false);
			if (stationaryWeaponLink != null)
			{
				this.BotOwner_0.WeaponManager.Stationary.SetTargetStationary(stationaryWeaponLink);
			}
			return;
		}
		if (!this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.IsOperator(this.BotOwner_0.Profile.Id))
		{
			this.BotOwner_0.WeaponManager.Stationary.DropCurWeapon(false, true);
		}
		this.BotOwner_0.GoToPoint(this.Nullable_0.Value, true, -1f, false, true, true, false, false);
		float magnitude = (this.Nullable_0.Value - this.BotOwner_0.Position).magnitude;
		this.BotOwner_0.Steering.LookToMovingDirection();
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.Mover.SetTargetMoveSpeed(Mathf.Clamp(magnitude, 0.1f, 1f));
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink != null && magnitude < 0.8f)
		{
			this.BotOwner_0.WeaponManager.Stationary.Take();
		}
	}

	// Token: 0x06000A3E RID: 2622 RVA: 0x00290F34 File Offset: 0x0028F134
	public void method_3()
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink != null && this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.IsOperator(this.BotOwner_0.Profile.Id))
		{
			this.BotOwner_0.WeaponManager.Stationary.DropCurWeapon(false, true);
		}
		this.Float_2 = Time.time + 1f;
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x00290FB8 File Offset: 0x0028F1B8
	public void method_4()
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			StationaryWeaponLink stationaryWeaponLink = this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, true, -1f, false);
			if (stationaryWeaponLink != null)
			{
				this.BotOwner_0.WeaponManager.Stationary.SetTargetStationary(stationaryWeaponLink);
			}
			return;
		}
		this.BotOwner_0.StopMove();
		bool locked = this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.Locked;
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.IsAvailable(this.BotOwner_0.Profile.Id) && !locked && this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			this.BotOwner_0.WeaponManager.Stationary.Take();
		}
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x002910CC File Offset: 0x0028F2CC
	public virtual void GoToStationary()
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			StationaryWeaponLink stationaryWeaponLink = this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, true, -1f, false);
			if (stationaryWeaponLink != null)
			{
				this.BotOwner_0.WeaponManager.Stationary.SetTargetStationary(stationaryWeaponLink);
			}
			return;
		}
		float magnitude = (this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.OperatorPosition - this.BotOwner_0.Position).magnitude;
		this.BotOwner_0.Steering.LookToMovingDirection();
		this.BotOwner_0.Mover.SetTargetMoveSpeed(Mathf.Clamp(magnitude, 0.1f, 1f));
		if (magnitude < 0.3f)
		{
			this.BotOwner_0.WeaponManager.Stationary.Take();
			return;
		}
		this.BotOwner_0.GoToPoint(this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.OperatorPosition, true, -1f, false, true, true, false, false);
	}

	// Token: 0x0400089F RID: 2207
	[NonSerialized]
	public float Float_0;

	// Token: 0x040008A0 RID: 2208
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040008A1 RID: 2209
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x040008A2 RID: 2210
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040008A3 RID: 2211
	[NonSerialized]
	public float Float_1;

	// Token: 0x040008A4 RID: 2212
	[NonSerialized]
	public float Float_2;

	// Token: 0x040008A5 RID: 2213
	[NonSerialized]
	public GClass178 Gclass178_0;
}
