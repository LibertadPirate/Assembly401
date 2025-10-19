using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000497 RID: 1175
public class GClass530 : GClass429, IBotAiming
{
	// Token: 0x14000063 RID: 99
	// (add) Token: 0x0600276A RID: 10090 RVA: 0x00310AF4 File Offset: 0x0030ECF4
	// (remove) Token: 0x0600276B RID: 10091 RVA: 0x00310B2C File Offset: 0x0030ED2C
	public event Action<Vector3> OnSettingsTarget
	{
		[CompilerGenerated]
		add
		{
			Action<Vector3> action = this.action_0;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				Action<Vector3> value2 = (Action<Vector3>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Vector3> action = this.action_0;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				Action<Vector3> value2 = (Action<Vector3>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170006B5 RID: 1717
	// (get) Token: 0x0600276C RID: 10092 RVA: 0x0019102E File Offset: 0x0018F22E
	// (set) Token: 0x0600276D RID: 10093 RVA: 0x00191036 File Offset: 0x0018F236
	public bool HardAim { get; set; }

	// Token: 0x170006B6 RID: 1718
	// (get) Token: 0x0600276E RID: 10094 RVA: 0x0019103F File Offset: 0x0018F23F
	// (set) Token: 0x0600276F RID: 10095 RVA: 0x00191047 File Offset: 0x0018F247
	public Vector3 From { get; set; }

	// Token: 0x170006B7 RID: 1719
	// (get) Token: 0x06002770 RID: 10096 RVA: 0x00191050 File Offset: 0x0018F250
	// (set) Token: 0x06002771 RID: 10097 RVA: 0x00191058 File Offset: 0x0018F258
	public float SinDist { get; set; }

	// Token: 0x170006B8 RID: 1720
	// (get) Token: 0x06002772 RID: 10098 RVA: 0x00191061 File Offset: 0x0018F261
	// (set) Token: 0x06002773 RID: 10099 RVA: 0x00191069 File Offset: 0x0018F269
	public Vector3 To { get; set; }

	// Token: 0x170006B9 RID: 1721
	// (get) Token: 0x06002774 RID: 10100 RVA: 0x00191072 File Offset: 0x0018F272
	// (set) Token: 0x06002775 RID: 10101 RVA: 0x0019107A File Offset: 0x0018F27A
	public Vector3 TargetToLook { get; set; }

	// Token: 0x170006BA RID: 1722
	// (get) Token: 0x06002776 RID: 10102 RVA: 0x00191083 File Offset: 0x0018F283
	public BotScatteringDataClass ScatteringData { get; }

	// Token: 0x170006BB RID: 1723
	// (get) Token: 0x06002777 RID: 10103 RVA: 0x0019108B File Offset: 0x0018F28B
	public Vector3 EndTargetPoint
	{
		get
		{
			return this.TargetToLook;
		}
	}

	// Token: 0x170006BC RID: 1724
	// (get) Token: 0x06002778 RID: 10104 RVA: 0x00191093 File Offset: 0x0018F293
	public bool AlwaysTurnOnLight
	{
		get
		{
			return this._alwaysTurnOnLight;
		}
	}

	// Token: 0x170006BD RID: 1725
	// (get) Token: 0x06002779 RID: 10105 RVA: 0x00310B64 File Offset: 0x0030ED64
	public bool IsReady
	{
		get
		{
			if (this.Bool_0 || this.Bool_1)
			{
				return false;
			}
			if (this.ScatteringData.IsMinScattering)
			{
				return true;
			}
			float float_ = this.Float_0;
			return this.ScatteringData.CurScatering <= float_;
		}
	}

	// Token: 0x170006BE RID: 1726
	// (get) Token: 0x0600277A RID: 10106 RVA: 0x0019109B File Offset: 0x0018F29B
	// (set) Token: 0x0600277B RID: 10107 RVA: 0x001910A3 File Offset: 0x0018F2A3
	public Vector3 RealTargetPoint { get; set; }

	// Token: 0x170006BF RID: 1727
	// (get) Token: 0x0600277C RID: 10108 RVA: 0x001910AC File Offset: 0x0018F2AC
	// (set) Token: 0x0600277D RID: 10109 RVA: 0x001910B4 File Offset: 0x0018F2B4
	public float LastDist2Target { get; set; }

	// Token: 0x0600277E RID: 10110 RVA: 0x001910BD File Offset: 0x0018F2BD
	public GClass530([NotNull] BotOwner owner) : base(owner)
	{
		this.ScatteringData = new BotScatteringDataClass(owner);
	}

	// Token: 0x0600277F RID: 10111 RVA: 0x001910D9 File Offset: 0x0018F2D9
	public void GetHit(DamageInfoStruct damageInfo)
	{
		this.ScatteringData.GetHit(damageInfo);
	}

	// Token: 0x06002780 RID: 10112 RVA: 0x00310BAC File Offset: 0x0030EDAC
	public void Activate()
	{
		this.IfirearmHandsController_0 = (this.BotOwner_0.GetPlayer.HandsController as IFirearmHandsController);
		this.Bool_2 = (UnityEngine.Random.Range(0, 100) < 50);
		this.BotOwner_0.ShootData.OnTriggerPressed += this.method_3;
		this.BotOwner_0.Mover.OnPoseChange += this.method_2;
		this.BotOwner_0.BotLay.OnLay += this.method_1;
		this.ScatteringData.Activate();
		this.BotLastBlindEffectModifierClass = new BotLastBlindEffectModifierClass(1f, 1f, 1f, 1f, 1f, 1f, 1f, this.BotOwner_0.Settings.FileSettings.Scattering.ToCaution, 1f);
	}

	// Token: 0x06002781 RID: 10113 RVA: 0x001910E7 File Offset: 0x0018F2E7
	public void NodeUpdate()
	{
		this.AimStatus_0 = AimStatus.Aiming;
		this.method_6(this.RealTargetPoint, this.BotOwner_0.MyHead.position);
	}

	// Token: 0x06002782 RID: 10114 RVA: 0x0019110C File Offset: 0x0018F30C
	public void LoseTarget()
	{
		this.AimStatus_0 = AimStatus.NoTarget;
		if (this.HardAim)
		{
			this.HardAim = false;
			this.IfirearmHandsController_0.SetAim(this.HardAim);
		}
	}

	// Token: 0x06002783 RID: 10115 RVA: 0x00310C94 File Offset: 0x0030EE94
	public void SetTarget(Vector3 trg)
	{
		float sqrMagnitude = (trg - this.RealTargetPoint).sqrMagnitude;
		this.Bool_0 = (sqrMagnitude > this.BotOwner_0.Settings.FileSettings.Scattering.DIST_FROM_OLD_POINT_TO_NOT_AIM_SQRT);
		this.RealTargetPoint = trg;
	}

	// Token: 0x06002784 RID: 10116 RVA: 0x00191135 File Offset: 0x0018F335
	public void SetNextAimingDelay(float nextAimingDelay)
	{
	}

	// Token: 0x06002785 RID: 10117 RVA: 0x00191137 File Offset: 0x0018F337
	public void TriggerPressedDone()
	{
	}

	// Token: 0x06002786 RID: 10118 RVA: 0x00191139 File Offset: 0x0018F339
	public void ShootDone(Weapon weapon)
	{
		this.ScatteringData.ShootDone(weapon);
	}

	// Token: 0x06002787 RID: 10119 RVA: 0x00310CE0 File Offset: 0x0030EEE0
	public void DrawGizmosSelected()
	{
		this.ScatteringData.DrawGizmosSelected();
		Gizmos.color = new Color(0.3f, 0.3f, 0.9f, 1f);
		Gizmos.DrawSphere(this.To, 0.11f);
		Gizmos.color = new Color(0.3f, 0.3f, 0.9f, 1f);
		Gizmos.DrawSphere(this.From, 0.11f);
		float num = this.method_4(this.LastDist2Target);
		Gizmos.color = new Color(0f, 0.95f, 0f, 1f);
		Gizmos.DrawWireSphere(this.RealTargetPoint, this.ScatteringData.CurScatering * this.LastDist2Target);
		Gizmos.color = (this.IsReady ? new Color(0.2f, 0.8f, 0.2f, 0.9f) : new Color(0.8f, 0.2f, 0.2f, 0.9f));
		Gizmos.DrawWireSphere(this.RealTargetPoint, num * this.LastDist2Target);
		if (this.IsReady)
		{
			Gizmos.color = new Color(0.1f, 1f, 0.1f, 1f);
		}
		else
		{
			Gizmos.color = new Color(1f, 0.1f, 0.1f, 1f);
		}
		Gizmos.DrawLine(this.TargetToLook, this.TargetToLook + new Vector3(0f, this.ScatteringData.YRecoil, 0f));
		Gizmos.DrawSphere(this.TargetToLook, 0.21f);
	}

	// Token: 0x06002788 RID: 10120 RVA: 0x00191147 File Offset: 0x0018F347
	public void ManualUpdate()
	{
		this.method_0();
		this.ScatteringData.ManualUpdate(this.HardAim);
	}

	// Token: 0x06002789 RID: 10121 RVA: 0x00191160 File Offset: 0x0018F360
	public void RotateX(float angToRotate)
	{
		this.ScatteringData.RotateX(angToRotate);
	}

	// Token: 0x0600278A RID: 10122 RVA: 0x0019116E File Offset: 0x0018F36E
	public void RotateY(float deltaAngle)
	{
		this.ScatteringData.RotateY(deltaAngle);
	}

	// Token: 0x0600278B RID: 10123 RVA: 0x00310E78 File Offset: 0x0030F078
	public void SetWeapon(Weapon weapon)
	{
		MagazineItemClass currentMagazine = weapon.GetCurrentMagazine();
		bool tracers = false;
		if (currentMagazine != null && currentMagazine.Cartridges.Count > 0 && currentMagazine.Cartridges != null && currentMagazine.Cartridges.Last != null)
		{
			tracers = ((AmmoItemClass)currentMagazine.Cartridges.Last).Tracer;
		}
		this.SetTracers(tracers);
		this.BotOwner_0.Settings.CurrentScatteringSetting.SetWeapon(weapon);
	}

	// Token: 0x0600278C RID: 10124 RVA: 0x0019117C File Offset: 0x0018F37C
	public void SetTracers(bool isTracers)
	{
		this.ScatteringData.SetTracers(isTracers);
	}

	// Token: 0x0600278D RID: 10125 RVA: 0x0019118A File Offset: 0x0018F38A
	public void Move(float delta = 0f)
	{
	}

	// Token: 0x0600278E RID: 10126 RVA: 0x0019118C File Offset: 0x0018F38C
	public void NextShotMiss(int missCount)
	{
	}

	// Token: 0x0600278F RID: 10127 RVA: 0x0019118E File Offset: 0x0018F38E
	public void OnDrawGizmos()
	{
	}

	// Token: 0x06002790 RID: 10128 RVA: 0x00191190 File Offset: 0x0018F390
	public void DebugDraw()
	{
	}

	// Token: 0x06002791 RID: 10129 RVA: 0x00310EE8 File Offset: 0x0030F0E8
	public void method_0()
	{
		bool flag;
		if ((flag = (((this.Bool_2 && this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack)) || this.BotOwner_0.Memory.IsInCover) && this.AimStatus_0 != AimStatus.NoTarget)) != this.HardAim)
		{
			this.IfirearmHandsController_0.SetAim(flag);
		}
		this.HardAim = flag;
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x00191192 File Offset: 0x0018F392
	public void method_1(bool obj)
	{
		this.ScatteringData.Lay(obj);
	}

	// Token: 0x06002793 RID: 10131 RVA: 0x001911A0 File Offset: 0x0018F3A0
	public void method_2(float obj)
	{
		this.ScatteringData.PoseChange(obj);
	}

	// Token: 0x06002794 RID: 10132 RVA: 0x00310F50 File Offset: 0x0030F150
	public void method_3()
	{
		float bulletCount = (float)this.BotOwner_0.WeaponManager.Reload.BulletCount;
		int maxBulletCount = this.BotOwner_0.WeaponManager.Reload.MaxBulletCount;
		if (bulletCount / (float)maxBulletCount < this.BotOwner_0.Settings.FileSettings.Scattering.Caution)
		{
			this.BotOwner_0.Settings.Current.Apply(this.BotLastBlindEffectModifierClass, -1f);
			return;
		}
		this.BotOwner_0.Settings.Current.Dismiss(this.BotLastBlindEffectModifierClass);
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x00310FE4 File Offset: 0x0030F1E4
	public float method_4(float dist)
	{
		if (dist < this.BotOwner_0.Settings.Current.PriorityScatter1meter)
		{
			return this.BotOwner_0.Settings.Current.PriorityScatter1meter;
		}
		if (dist < this.BotOwner_0.Settings.Current.PriorityScatter10meter)
		{
			return this.method_5(dist, 1f, 10f, this.BotOwner_0.Settings.Current.PriorityScatter1meter, this.BotOwner_0.Settings.Current.PriorityScatter10meter);
		}
		if (dist < this.BotOwner_0.Settings.Current.PriorityScatter100meter)
		{
			return this.method_5(dist, 10f, 100f, this.BotOwner_0.Settings.Current.PriorityScatter1meter, this.BotOwner_0.Settings.Current.PriorityScatter10meter);
		}
		return this.BotOwner_0.Settings.Current.PriorityScatter100meter;
	}

	// Token: 0x06002796 RID: 10134 RVA: 0x003110DC File Offset: 0x0030F2DC
	public float method_5(float cur, float min, float max, float lowVal, float hightVal)
	{
		float num = (cur - min) / (max - min);
		return (hightVal - lowVal) * num + lowVal;
	}

	// Token: 0x06002797 RID: 10135 RVA: 0x003110FC File Offset: 0x0030F2FC
	public void method_6(Vector3 trg, Vector3 center)
	{
		Vector3 v = trg - center;
		this.LastDist2Target = v.magnitude;
		this.Bool_1 = (this.LastDist2Target < this.BotOwner_0.Settings.FileSettings.Scattering.DIST_NOT_TO_SHOOT);
		this.Vector3_0 = GClass855.NormalizeFastSelf(v);
		float num = v.magnitude * this.ScatteringData.CurScatering;
		Vector3 a = GClass855.Rotate90(this.Vector3_0, GClass855.SideTurn.left);
		Vector3 a2 = GClass855.Rotate90(this.Vector3_0, GClass855.SideTurn.right);
		this.SinDist = num * this.BotOwner_0.Settings.FileSettings.Scattering.AMPLITUDE_FACTOR;
		this.From = a * num + trg;
		this.To = a2 * num + trg;
		this.method_7();
		this.Float_0 = this.method_4(this.LastDist2Target);
		Vector3 a3 = new Vector3(this.TargetToLook.x, this.TargetToLook.y + this.ScatteringData.YRecoil, this.TargetToLook.z);
		this.method_8(a3 - center);
	}

	// Token: 0x06002798 RID: 10136 RVA: 0x00311224 File Offset: 0x0030F424
	public void method_7()
	{
		this.Float_1 += this.BotOwner_0.Settings.FileSettings.Scattering.AMPLITUDE_SPEED * Time.deltaTime;
		if (this.Float_1 > 1f)
		{
			this.Float_1 = 0f;
			this.Bool_3 = !this.Bool_3;
		}
		float num = this.Bool_3 ? (1f - this.Float_1) : this.Float_1;
		this.TargetToLook = Vector3.Lerp(this.From, this.To, num);
		float num2 = num * 6.2831855f;
		float num3 = this.Bool_3 ? Mathf.Sin(num2) : Mathf.Sin(num2 - 3.1415927f);
		float num4 = this.SinDist * num3;
		this.TargetToLook = new Vector3(this.TargetToLook.x, this.TargetToLook.y + num4, this.TargetToLook.z);
	}

	// Token: 0x06002799 RID: 10137 RVA: 0x001911AE File Offset: 0x0018F3AE
	public void method_8(Vector3 dir)
	{
		this.BotOwner_0.Steering.LookToDirection(dir, 500f);
		this.BotOwner_0.Steering.SetYByDir(dir);
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x00311318 File Offset: 0x0030F518
	public void Dispose()
	{
		this.ScatteringData.Dispose();
		this.BotOwner_0.Mover.OnPoseChange -= this.method_2;
		this.BotOwner_0.ShootData.OnTriggerPressed -= this.method_3;
		this.BotOwner_0.BotLay.OnLay -= this.method_1;
	}

	// Token: 0x04001B6B RID: 7019
	public bool _alwaysTurnOnLight;

	// Token: 0x04001B6C RID: 7020
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001B6D RID: 7021
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001B6E RID: 7022
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001B6F RID: 7023
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001B70 RID: 7024
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001B71 RID: 7025
	[NonSerialized]
	public BotLastBlindEffectModifierClass BotLastBlindEffectModifierClass;

	// Token: 0x04001B72 RID: 7026
	[NonSerialized]
	public IFirearmHandsController IfirearmHandsController_0;

	// Token: 0x04001B73 RID: 7027
	[NonSerialized]
	public AimStatus AimStatus_0 = AimStatus.NoTarget;

	// Token: 0x04001B74 RID: 7028
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001B75 RID: 7029
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001B76 RID: 7030
	[CompilerGenerated]
	private Action<Vector3> action_0;

	// Token: 0x04001B77 RID: 7031
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001B78 RID: 7032
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001B79 RID: 7033
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04001B7A RID: 7034
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04001B7B RID: 7035
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04001B7C RID: 7036
	[CompilerGenerated]
	[NonSerialized]
	public BotScatteringDataClass BotScatteringDataClass;

	// Token: 0x04001B7D RID: 7037
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x04001B7E RID: 7038
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;
}
