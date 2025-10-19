using System;
using EFT;
using UnityEngine;

// Token: 0x02000137 RID: 311
public abstract class GClass178 : GClass177<GClass27>
{
	// Token: 0x17000242 RID: 578
	// (get) Token: 0x0600085E RID: 2142 RVA: 0x0017AE93 File Offset: 0x00179093
	public virtual bool _checkIsReady
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x0600085F RID: 2143 RVA: 0x002878C4 File Offset: 0x00285AC4
	public bool IsReady
	{
		get
		{
			return this.GetTarget() != null && this.BotOwner_0.AimingManager.CurrentAiming.IsReady;
		}
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x0017AE96 File Offset: 0x00179096
	public GClass178(BotOwner bot) : base(bot)
	{
		this.Gclass275_0 = new GClass275(bot);
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x002878F8 File Offset: 0x00285AF8
	public override void UpdateNodeByBrain(GClass27 data)
	{
		IBotAiming currentAiming = this.BotOwner_0.AimingManager.CurrentAiming;
		Vector3? trg;
		if (data != null)
		{
			trg = data.PointToShoot;
		}
		else
		{
			trg = this.GetTarget();
		}
		trg = this.method_0(trg);
		this.BotOwner_0.BotLight.TurnOn(currentAiming.AlwaysTurnOnLight);
		if (trg != null)
		{
			this.Vector3_0 = trg.Value;
			bool flag = true;
			if (this._checkIsReady)
			{
				flag = currentAiming.IsReady;
			}
			if (flag)
			{
				this.ReadyToShoot();
				this.Gclass275_0.UpdateNodeByBrain(data);
			}
		}
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x0017AEAB File Offset: 0x001790AB
	public virtual void ReadyToShoot()
	{
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00287988 File Offset: 0x00285B88
	public virtual Vector3? GetTarget()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && ((goalEnemy.CanShoot && goalEnemy.IsVisible) || this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive))
		{
			Vector3 value;
			if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Aiming.DIST_TO_SHOOT_TO_CENTER)
			{
				value = goalEnemy.GetBodyPartPosition();
			}
			else
			{
				value = goalEnemy.GetPartToShoot();
			}
			return new Vector3?(value);
		}
		Vector3? result = null;
		if (this.BotOwner_0.Memory.LastEnemy != null)
		{
			result = new Vector3?(this.BotOwner_0.Memory.LastEnemy.CurrPosition + Vector3.up * this.BotOwner_0.Settings.FileSettings.Aiming.DANGER_UP_POINT);
		}
		return result;
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x00287A6C File Offset: 0x00285C6C
	public Vector3? method_0(Vector3? trg)
	{
		if (trg != null)
		{
			this.Vector3_0 = trg.Value;
			if (this.Float_0 < Time.time)
			{
				this.Float_0 = Time.time + GClass856.Random(5f, 8f);
				this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnFight, true);
			}
			if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
			{
				this.Vector3_0 -= (this.Vector3_0 - this.BotOwner_0.Position).normalized;
			}
			this.BotOwner_0.AimingManager.CurrentAiming.SetTarget(this.Vector3_0);
			this.BotOwner_0.AimingManager.NodeUpdate();
			return new Vector3?(this.Vector3_0);
		}
		return null;
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x0017AEAD File Offset: 0x001790AD
	public Vector3 method_1(Vector3 part, Player player)
	{
		return part;
	}

	// Token: 0x04000771 RID: 1905
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000772 RID: 1906
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000773 RID: 1907
	[NonSerialized]
	public GClass275 Gclass275_0;
}
