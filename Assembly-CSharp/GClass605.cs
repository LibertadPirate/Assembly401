using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200049C RID: 1180
public class GClass605 : IBotAiming
{
	// Token: 0x14000066 RID: 102
	// (add) Token: 0x060027DC RID: 10204 RVA: 0x00311D6C File Offset: 0x0030FF6C
	// (remove) Token: 0x060027DD RID: 10205 RVA: 0x00311DA4 File Offset: 0x0030FFA4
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

	// Token: 0x170006CD RID: 1741
	// (get) Token: 0x060027DE RID: 10206 RVA: 0x001913E7 File Offset: 0x0018F5E7
	// (set) Token: 0x060027DF RID: 10207 RVA: 0x001913EF File Offset: 0x0018F5EF
	public float LastSpreadCount { get; set; }

	// Token: 0x170006CE RID: 1742
	// (get) Token: 0x060027E0 RID: 10208 RVA: 0x001913F8 File Offset: 0x0018F5F8
	// (set) Token: 0x060027E1 RID: 10209 RVA: 0x00191400 File Offset: 0x0018F600
	public float LastAimTime { get; set; }

	// Token: 0x170006CF RID: 1743
	// (get) Token: 0x060027E2 RID: 10210 RVA: 0x00191409 File Offset: 0x0018F609
	// (set) Token: 0x060027E3 RID: 10211 RVA: 0x00191411 File Offset: 0x0018F611
	public bool HardAim { get; set; }

	// Token: 0x170006D0 RID: 1744
	// (get) Token: 0x060027E4 RID: 10212 RVA: 0x0019141A File Offset: 0x0018F61A
	public bool Boolean_0
	{
		get
		{
			return this.Float_12 > Time.time;
		}
	}

	// Token: 0x170006D1 RID: 1745
	// (get) Token: 0x060027E6 RID: 10214 RVA: 0x00191429 File Offset: 0x0018F629
	// (set) Token: 0x060027E5 RID: 10213 RVA: 0x00311DDC File Offset: 0x0030FFDC
	public AimStatus Status
	{
		get
		{
			return this.AimStatus_0;
		}
		set
		{
			if (this.AimStatus_0 != value && this.BotOwner_0.BotState == EBotState.Active)
			{
				this.AimStatus_0 = value;
				bool flag;
				if ((flag = ((this.Bool_0 || this.BotOwner_0.Memory.IsInCover || this.method_1()) && this.AimStatus_0 != AimStatus.NoTarget && this.method_0())) != this.BotOwner_0.WeaponManager.ShootController.IsAiming)
				{
					this.BotOwner_0.WeaponManager.ShootController.SetAim(flag);
				}
				this.HardAim = flag;
				if (this.AimStatus_0 == AimStatus.AimComplete)
				{
					this.BotOwner_0.BotPersonalStats.Aim(this.EndTargetPoint, this.Float_7);
				}
			}
		}
	}

	// Token: 0x170006D2 RID: 1746
	// (get) Token: 0x060027E7 RID: 10215 RVA: 0x00191431 File Offset: 0x0018F631
	// (set) Token: 0x060027E8 RID: 10216 RVA: 0x00191439 File Offset: 0x0018F639
	public Vector3 EndTargetPoint
	{
		get
		{
			return this.Vector3_1;
		}
		set
		{
			this.Vector3_1 = value;
			this.method_2();
		}
	}

	// Token: 0x170006D3 RID: 1747
	// (get) Token: 0x060027E9 RID: 10217 RVA: 0x00191448 File Offset: 0x0018F648
	public bool IsReady
	{
		get
		{
			return this.AimStatus_0 == AimStatus.AimComplete;
		}
	}

	// Token: 0x170006D4 RID: 1748
	// (get) Token: 0x060027EA RID: 10218 RVA: 0x00191453 File Offset: 0x0018F653
	// (set) Token: 0x060027EB RID: 10219 RVA: 0x0019145B File Offset: 0x0018F65B
	public bool AlwaysTurnOnLight { get; set; }

	// Token: 0x170006D5 RID: 1749
	// (get) Token: 0x060027EC RID: 10220 RVA: 0x00191464 File Offset: 0x0018F664
	// (set) Token: 0x060027ED RID: 10221 RVA: 0x0019146C File Offset: 0x0018F66C
	public Vector3 RealTargetPoint { get; set; }

	// Token: 0x170006D6 RID: 1750
	// (get) Token: 0x060027EE RID: 10222 RVA: 0x00191475 File Offset: 0x0018F675
	// (set) Token: 0x060027EF RID: 10223 RVA: 0x0019147D File Offset: 0x0018F67D
	public float LastDist2Target { get; set; }

	// Token: 0x060027F0 RID: 10224 RVA: 0x00311E9C File Offset: 0x0031009C
	public GClass605(BotOwner owner)
	{
		this.AlwaysTurnOnLight = false;
		this.BotHitAffectClass = new BotHitAffectClass(owner);
		this.BotOwner_0 = owner;
		this.BifacialTransform_0 = this.BotOwner_0.WeaponRoot;
		this.BotDifficultySettingsClass = this.BotOwner_0.Settings;
	}

	// Token: 0x060027F1 RID: 10225 RVA: 0x00311F08 File Offset: 0x00310108
	public void Activate()
	{
		this.AimingSettings = this.BotOwner_0.Settings.FileSettings.Aiming.UnderbarrelLauncherAiming;
		this.Bool_0 = GClass856.IsTrue100(this.AimingSettings.AIMING_ON_WAY);
		this.AlwaysTurnOnLight = GClass856.IsTrue100(this.AimingSettings.ANYTIME_LIGHT_WHEN_AIM_100);
		this.Int_4 = GClass856.RandomInclude(this.AimingSettings.BAD_SHOOTS_MIN, this.AimingSettings.BAD_SHOOTS_MAX);
		this.Float_13 = this.AimingSettings.START_TIME_COEF;
	}

	// Token: 0x060027F2 RID: 10226 RVA: 0x00311F94 File Offset: 0x00310194
	public void GetHit(DamageInfoStruct damageInfo)
	{
		if (GClass856.Random(0f, 100f) < this.AimingSettings.DAMAGE_TO_DISCARD_AIM_0_100)
		{
			this.BotHitAffectClass.DoAffection();
			return;
		}
		this.Float_7 += GClass856.Random(this.AimingSettings.MIN_TIME_DISCARD_AIM_SEC, this.AimingSettings.MAX_TIME_DISCARD_AIM_SEC);
	}

	// Token: 0x060027F3 RID: 10227 RVA: 0x00311FF4 File Offset: 0x003101F4
	public void DrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this.RealTargetPoint, this.GetCurRadius());
		Gizmos.color = Color.green;
		Gizmos.DrawLine(this.BotOwner_0.MyHead.position, this.EndTargetPoint);
	}

	// Token: 0x060027F4 RID: 10228 RVA: 0x00191486 File Offset: 0x0018F686
	public void ManualUpdate()
	{
	}

	// Token: 0x060027F5 RID: 10229 RVA: 0x00191488 File Offset: 0x0018F688
	public void RotateX(float angToRotate)
	{
	}

	// Token: 0x060027F6 RID: 10230 RVA: 0x0019148A File Offset: 0x0018F68A
	public void RotateY(float deltaAngle)
	{
	}

	// Token: 0x060027F7 RID: 10231 RVA: 0x0019148C File Offset: 0x0018F68C
	public void SetWeapon(Weapon weapon)
	{
	}

	// Token: 0x060027F8 RID: 10232 RVA: 0x0019148E File Offset: 0x0018F68E
	public void SetTracers(bool isTracers)
	{
	}

	// Token: 0x060027F9 RID: 10233 RVA: 0x00191490 File Offset: 0x0018F690
	public void LoseTarget()
	{
		this.Status = AimStatus.NoTarget;
		this.HardAim = false;
		BotWeaponManager weaponManager = this.BotOwner_0.WeaponManager;
		if (weaponManager == null)
		{
			return;
		}
		IFirearmHandsController shootController = weaponManager.ShootController;
		if (shootController == null)
		{
			return;
		}
		shootController.SetAim(this.HardAim);
	}

	// Token: 0x060027FA RID: 10234 RVA: 0x00312044 File Offset: 0x00310244
	public void SetTarget(Vector3 trg)
	{
		if ((this.RealTargetPoint - trg).sqrMagnitude > 0f)
		{
			Action<Vector3> action = this.action_0;
			if (action != null)
			{
				action(trg);
			}
		}
		switch (this.AimStatus_0)
		{
		case AimStatus.Aiming:
		case AimStatus.AimComplete:
			this.method_4(trg);
			return;
		case AimStatus.NoTarget:
			this.method_5(trg);
			return;
		default:
			return;
		}
	}

	// Token: 0x060027FB RID: 10235 RVA: 0x001914C5 File Offset: 0x0018F6C5
	public void SetNextAimingDelay(float nextAimingDelay)
	{
		if (this.Float_10 < nextAimingDelay)
		{
			this.Float_10 = nextAimingDelay;
		}
	}

	// Token: 0x060027FC RID: 10236 RVA: 0x003120A8 File Offset: 0x003102A8
	public void ShootDone(Weapon weapon)
	{
		float magnitude = (this.EndTargetPoint - this.BifacialTransform_0.position).magnitude;
		Debug.DrawRay(this.BifacialTransform_0.position, GClass855.NormalizeFastSelf(this.BotOwner_0.LookDirection) * magnitude, Color.green, 2f);
		Debug.DrawLine(this.BifacialTransform_0.position, this.EndTargetPoint, Color.red, 2f);
		this.EndTargetPoint - this.RealTargetPoint;
	}

	// Token: 0x060027FD RID: 10237 RVA: 0x00312138 File Offset: 0x00310338
	public void NodeUpdate()
	{
		this.Float_5 += Time.deltaTime;
		this.method_2();
		if (this.Float_5 > this.Float_7)
		{
			float value = (this.AimingSettings.MAX_AIM_PRECICING - this.Float_5 * this.BotOwner_0.Settings.Current.CurrentPrecicingSpeed) / this.AimingSettings.MAX_AIM_PRECICING;
			this.Float_13 = Mathf.Clamp(value, this.AimingSettings.MAX_AIMING_UPGRADE_BY_TIME, 1f);
			this.Status = AimStatus.AimComplete;
			Vector3 dir = this.BotHitAffectClass.Affect(this.Vector3_0);
			this.method_11(dir);
			return;
		}
		this.Status = AimStatus.Aiming;
		float num = this.Float_5 / this.Float_7;
		float t = num * num;
		Vector3 dir2 = Vector3.Lerp(this.Vector3_6, this.Vector3_0, t);
		Vector3 dir3 = this.BotHitAffectClass.Affect(dir2);
		this.method_11(dir3);
	}

	// Token: 0x060027FE RID: 10238 RVA: 0x001914D7 File Offset: 0x0018F6D7
	public void Panic()
	{
		this.Float_12 = Time.time + this.AimingSettings.PANIC_TIME;
	}

	// Token: 0x060027FF RID: 10239 RVA: 0x001914F0 File Offset: 0x0018F6F0
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawRay(this.Vector3_3, this.Vector3_2);
	}

	// Token: 0x06002800 RID: 10240 RVA: 0x0019150D File Offset: 0x0018F70D
	public void DebugDraw()
	{
		Debug.DrawLine(this.BifacialTransform_0.position, this.EndTargetPoint, Color.yellow);
		Debug.DrawLine(this.BifacialTransform_0.position, this.RealTargetPoint, Color.red);
	}

	// Token: 0x06002801 RID: 10241 RVA: 0x00312220 File Offset: 0x00310420
	public void Move(float speed = 0f)
	{
		float a = speed * Time.deltaTime;
		this.Float_8 = Mathf.Lerp(a, this.Float_8, 0.1f);
		this.Bool_1 = (this.Float_8 > this.AimingSettings.BOT_MOVE_IF_DELTA);
	}

	// Token: 0x06002802 RID: 10242 RVA: 0x00191545 File Offset: 0x0018F745
	public void NextShotMiss(int missCount)
	{
		this.Int_0 = missCount;
	}

	// Token: 0x06002803 RID: 10243 RVA: 0x00312268 File Offset: 0x00310468
	public void TriggerPressedDone()
	{
		this.Int_1++;
		if (this.Int_1 > this.Int_3)
		{
			this.Int_3 = GClass856.RandomInclude(this.AimingSettings.RECALC_MUST_TIME_MIN, this.AimingSettings.RECALC_MUST_TIME_MAX);
			this.Bool_2 = true;
		}
	}

	// Token: 0x06002804 RID: 10244 RVA: 0x0019154E File Offset: 0x0018F74E
	public float GetCurRadius()
	{
		return this.Float_13 * this.LastSpreadCount;
	}

	// Token: 0x06002805 RID: 10245 RVA: 0x003122BC File Offset: 0x003104BC
	public override string ToString()
	{
		return (this.Float_5 / this.Float_7).ToString("0.00") + " %  " + this.AimStatus_0.ToString();
	}

	// Token: 0x06002806 RID: 10246 RVA: 0x00312300 File Offset: 0x00310500
	public bool method_0()
	{
		if (this.BotOwner_0.Settings.FileSettings.Aiming.HARD_AIM_CHANCE_100 > 100)
		{
			this.Bool_3 = true;
			return this.Bool_3;
		}
		if (Time.time > this.Float_11)
		{
			this.Bool_3 = GClass856.IsTrue100((float)this.BotOwner_0.Settings.FileSettings.Aiming.HARD_AIM_CHANCE_100);
			this.Float_11 = Time.time + 10f;
		}
		return this.Bool_3;
	}

	// Token: 0x06002807 RID: 10247 RVA: 0x00312384 File Offset: 0x00310584
	public bool method_1()
	{
		if (this.BotOwner_0.Brain != null && this.BotOwner_0.Brain.LastDecision != null)
		{
			BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
			if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.shootFromPlace & lastDecision != null))
			{
				lastDecision = this.BotOwner_0.Brain.LastDecision;
				if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.dogFight & lastDecision != null))
				{
					lastDecision = this.BotOwner_0.Brain.LastDecision;
					return lastDecision.GetValueOrDefault() == BotLogicDecision.lay & lastDecision != null;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06002808 RID: 10248 RVA: 0x00312430 File Offset: 0x00310630
	public void method_2()
	{
		Vector3 vector = this.Vector3_1 - this.BifacialTransform_0.position;
		if (vector.sqrMagnitude > 2.25f)
		{
			this.Vector3_3 = this.BifacialTransform_0.position;
			this.Vector3_0 = vector;
			return;
		}
		float num = this.method_3(vector);
		float num2 = 1.5f;
		if (this.BotOwner_0.GetPlayer.PoseLevel < 0.9f)
		{
			num2 = 0.9f;
		}
		Vector3 vector2 = this.BotOwner_0.LookDirection;
		vector2.y = 0f;
		vector2 = GClass855.NormalizeFastSelf(vector2);
		Vector3 vector3 = new Vector3(this.BotOwner_0.Position.x, this.BotOwner_0.Position.y + num2, this.BotOwner_0.Position.z);
		if (num > 0.25f)
		{
			Vector3 vector4 = GClass855.Rotate90(vector2, GClass855.SideTurn.right);
			vector4 *= 0.4f;
			vector3 += vector4;
		}
		Vector3 vector3_ = this.Vector3_1 - vector3;
		this.Vector3_3 = vector3;
		this.Vector3_0 = vector3_;
	}

	// Token: 0x06002809 RID: 10249 RVA: 0x0019155D File Offset: 0x0018F75D
	public float method_3(Vector3 v)
	{
		return v.x * v.x + v.z * v.z;
	}

	// Token: 0x0600280A RID: 10250 RVA: 0x00312544 File Offset: 0x00310744
	public void method_4(Vector3 target)
	{
		if (this.Bool_2)
		{
			this.method_5(target);
			return;
		}
		Vector3 vector = target - this.RealTargetPoint;
		bool flag = Mathf.Abs(vector.y) > this.AimingSettings.RECLC_Y_DIST;
		vector.y = 0f;
		if (flag | vector.sqrMagnitude > this.AimingSettings.RECALC_SQR_DIST)
		{
			this.method_5(target);
		}
		else
		{
			this.method_12(target);
		}
		this.method_13();
	}

	// Token: 0x0600280B RID: 10251 RVA: 0x003125C0 File Offset: 0x003107C0
	public void method_5(Vector3 v)
	{
		this.Bool_2 = false;
		this.BotOwner_0.Mover.Sprint(false, true);
		this.Int_1 = 0;
		this.Status = AimStatus.Aiming;
		this.Vector3_6 = this.BotOwner_0.LookDirection;
		this.RealTargetPoint = v;
		this.method_6(true);
		this.Float_5 = 0f;
	}

	// Token: 0x0600280C RID: 10252 RVA: 0x00312620 File Offset: 0x00310820
	public void method_6(bool withTimeRecalc)
	{
		Vector3 to = this.RealTargetPoint - this.BifacialTransform_0.position;
		float num = Vector3.Angle(this.Vector3_6, to);
		this.LastDist2Target = to.magnitude;
		this.Float_9 = Time.time;
		this.Vector3_4 = this.method_9(this.LastDist2Target, num, 1f);
		if (withTimeRecalc)
		{
			this.Float_7 = this.method_7(this.LastDist2Target, num);
		}
	}

	// Token: 0x0600280D RID: 10253 RVA: 0x00312698 File Offset: 0x00310898
	public float method_7(float dist, float ang)
	{
		float num = 1f;
		if (this.Bool_1)
		{
			num *= this.AimingSettings.TIME_COEF_IF_MOVE;
		}
		float num2 = this.Boolean_0 ? this.AimingSettings.PANIC_COEF : 1f;
		float num3 = this.BotDifficultySettingsClass.Curv.AimAngCoef.Evaluate(ang);
		float num4 = this.BotDifficultySettingsClass.Curv.AimTime2Dist.Evaluate(dist);
		float num5 = 1f;
		if (this.BotOwner_0.Memory.IsInCover)
		{
			num5 = this.AimingSettings.COEF_FROM_COVER;
		}
		float num6 = num5 * this.AimingSettings.BOTTOM_COEF;
		float num7 = num3 * num4 * this.BotDifficultySettingsClass.Current.CurrentAccuratySpeed * num2;
		float num8 = (num6 + num7 + this.Float_10) * num;
		float max_AIM_TIME = this.AimingSettings.MAX_AIM_TIME;
		if (num8 > max_AIM_TIME)
		{
			num8 = max_AIM_TIME;
		}
		this.Float_10 = 0f;
		this.LastAimTime = num8;
		return num8;
	}

	// Token: 0x0600280E RID: 10254 RVA: 0x00312790 File Offset: 0x00310990
	public float method_8(float dist)
	{
		float f = this.BotOwner_0.WeaponManager.WeaponAIPreset.BaseShift + dist;
		float p = this.BotOwner_0.WeaponManager.IsCloseWeapon ? this.AimingSettings.SCATTERING_DIST_MODIF_CLOSE : this.AimingSettings.SCATTERING_DIST_MODIF;
		float num = Mathf.Pow(f, p);
		float num2 = this.BotOwner_0.WeaponManager.IsCloseWeapon ? this.BotDifficultySettingsClass.Current.CurrentScatteringClose : this.BotDifficultySettingsClass.Current.CurrentScattering;
		return num * num2;
	}

	// Token: 0x0600280F RID: 10255 RVA: 0x0031281C File Offset: 0x00310A1C
	public Vector3 method_9(float dist, float angCoef, float additionCoef = 1f)
	{
		if (this.AimingSettings.DIST_TO_SHOOT_NO_OFFSET > dist)
		{
			return Vector3.zero;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy != null)
		{
			int shootByTarget = this.BotOwner_0.BotPersonalStats.GetShootByTarget(goalEnemy);
			int num = this.method_10(dist);
			if (shootByTarget < num)
			{
				flag = true;
			}
		}
		this.LastSpreadCount = this.method_8(dist) * additionCoef;
		if (this.Boolean_0)
		{
			this.LastSpreadCount *= this.AimingSettings.PANIC_ACCURATY_COEF;
		}
		if (this.HardAim)
		{
			this.LastSpreadCount *= this.AimingSettings.HARD_AIM;
		}
		if (this.BotOwner_0.BotLay.IsLay)
		{
			this.LastSpreadCount *= this.BotOwner_0.Settings.FileSettings.Lay.LAY_AIM;
		}
		if (this.Bool_1)
		{
			this.LastSpreadCount *= this.AimingSettings.COEF_IF_MOVE;
		}
		float num2 = 0f;
		float y = 0f;
		float num3 = 0f;
		float xz_COEF = this.BotOwner_0.WeaponManager.WeaponAIPreset.XZ_COEF;
		float num4 = Mathf.Clamp(angCoef, 0f, 60f);
		float num5 = 2f * dist * Mathf.Sin(0.017453292f * num4 / 2f) * xz_COEF + this.LastSpreadCount;
		float num6 = this.LastSpreadCount * this.AimingSettings.Y_TOP_OFFSET_COEF;
		float num7 = -this.LastSpreadCount * this.AimingSettings.Y_BOTTOM_OFFSET_COEF;
		AimingType aimingType = this.BotOwner_0.Settings.FileSettings.Core.AimingType;
		if (aimingType != AimingType.normal)
		{
			if (aimingType == AimingType.regular)
			{
				num2 = GClass856.Random(-num5, num5);
				y = GClass856.Random(num7, num6);
				num3 = GClass856.Random(-num5, num5);
			}
		}
		else
		{
			num2 = GClass855.RandomNormal(-num5, num5);
			y = GClass855.RandomNormal(num7, num6);
			num3 = GClass855.RandomNormal(-num5, num5);
		}
		if (this.Int_0 > 0)
		{
			this.Int_0--;
			y = this.AimingSettings.NEXT_SHOT_MISS_Y_OFFSET * 2f;
		}
		if (flag)
		{
			float x = (num2 > 0f) ? this.AimingSettings.BAD_SHOOTS_OFFSET : (-this.AimingSettings.BAD_SHOOTS_OFFSET);
			float z = (num3 > 0f) ? this.AimingSettings.BAD_SHOOTS_OFFSET : (-this.AimingSettings.BAD_SHOOTS_OFFSET);
			this.Vector3_5 = new Vector3(x, 0f, z);
		}
		else
		{
			this.Vector3_5 = Vector3.zero;
		}
		return new Vector3(num2, y, num3);
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x0019157A File Offset: 0x0018F77A
	public int method_10(float dist)
	{
		return this.Int_4 + (int)(this.AimingSettings.BAD_SHOOTS_MAIN_COEF * Mathf.Log(1.2f + dist * 0.2f));
	}

	// Token: 0x06002811 RID: 10257 RVA: 0x001915A2 File Offset: 0x0018F7A2
	public void method_11(Vector3 dir)
	{
		this.Vector3_2 = dir;
		this.BotOwner_0.Steering.LookToDirection(dir, 500f);
		this.BotOwner_0.Steering.SetYByDir(this.Vector3_0);
	}

	// Token: 0x06002812 RID: 10258 RVA: 0x001915D7 File Offset: 0x0018F7D7
	public void method_12(Vector3 v)
	{
		if (Time.time - this.Float_9 > this.AimingSettings.OFFSET_RECAL_ANYWAY_TIME)
		{
			this.method_6(false);
		}
		this.RealTargetPoint = v;
	}

	// Token: 0x06002813 RID: 10259 RVA: 0x00312AB0 File Offset: 0x00310CB0
	public void method_13()
	{
		if (DebugBotData.UseDebugData && DebugBotData.Instance.TrueAim)
		{
			this.EndTargetPoint = this.RealTargetPoint;
			return;
		}
		this.EndTargetPoint = this.RealTargetPoint + this.Vector3_5 + this.Float_13 * (this.Vector3_4 + this.BotOwner_0.RecoilData.RecoilOffset);
	}

	// Token: 0x06002814 RID: 10260 RVA: 0x00191600 File Offset: 0x0018F800
	public void Dispose()
	{
	}

	// Token: 0x04001B9A RID: 7066
	[NonSerialized]
	public const float Float_0 = 60f;

	// Token: 0x04001B9B RID: 7067
	[NonSerialized]
	public const float Float_1 = 0.4f;

	// Token: 0x04001B9C RID: 7068
	[NonSerialized]
	public const float Float_2 = 0.9f;

	// Token: 0x04001B9D RID: 7069
	[NonSerialized]
	public const float Float_3 = 2.25f;

	// Token: 0x04001B9E RID: 7070
	[NonSerialized]
	public const float Float_4 = 1.5f;

	// Token: 0x04001B9F RID: 7071
	public bool CanChangePart;

	// Token: 0x04001BA0 RID: 7072
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001BA1 RID: 7073
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001BA2 RID: 7074
	[NonSerialized]
	public float Float_6;

	// Token: 0x04001BA3 RID: 7075
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001BA4 RID: 7076
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001BA5 RID: 7077
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001BA6 RID: 7078
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001BA7 RID: 7079
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001BA8 RID: 7080
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04001BA9 RID: 7081
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001BAA RID: 7082
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04001BAB RID: 7083
	[NonSerialized]
	public BifacialTransform BifacialTransform_0;

	// Token: 0x04001BAC RID: 7084
	[NonSerialized]
	public float Float_10;

	// Token: 0x04001BAD RID: 7085
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001BAE RID: 7086
	[NonSerialized]
	public int Int_0;

	// Token: 0x04001BAF RID: 7087
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x04001BB0 RID: 7088
	[NonSerialized]
	public Vector3 Vector3_5;

	// Token: 0x04001BB1 RID: 7089
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001BB2 RID: 7090
	[NonSerialized]
	public float Float_11 = -1f;

	// Token: 0x04001BB3 RID: 7091
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001BB4 RID: 7092
	[NonSerialized]
	public float Float_12;

	// Token: 0x04001BB5 RID: 7093
	[NonSerialized]
	public BotDifficultySettingsClass BotDifficultySettingsClass;

	// Token: 0x04001BB6 RID: 7094
	[NonSerialized]
	public int Int_1;

	// Token: 0x04001BB7 RID: 7095
	[NonSerialized]
	public Vector3 Vector3_6;

	// Token: 0x04001BB8 RID: 7096
	[NonSerialized]
	public AimStatus AimStatus_0;

	// Token: 0x04001BB9 RID: 7097
	[NonSerialized]
	public float Float_13 = 1f;

	// Token: 0x04001BBA RID: 7098
	[NonSerialized]
	public BotHitAffectClass BotHitAffectClass;

	// Token: 0x04001BBB RID: 7099
	[NonSerialized]
	public int Int_2;

	// Token: 0x04001BBC RID: 7100
	[NonSerialized]
	public int Int_3 = 2;

	// Token: 0x04001BBD RID: 7101
	[NonSerialized]
	public int Int_4;

	// Token: 0x04001BBE RID: 7102
	[CompilerGenerated]
	private Action<Vector3> action_0;

	// Token: 0x04001BBF RID: 7103
	[CompilerGenerated]
	[NonSerialized]
	public float Float_14;

	// Token: 0x04001BC0 RID: 7104
	[CompilerGenerated]
	[NonSerialized]
	public float Float_15;

	// Token: 0x04001BC1 RID: 7105
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001BC2 RID: 7106
	public BotUnderbarrelLauncherAimingSettings AimingSettings;

	// Token: 0x04001BC3 RID: 7107
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001BC4 RID: 7108
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_7;

	// Token: 0x04001BC5 RID: 7109
	[CompilerGenerated]
	[NonSerialized]
	public float Float_16;
}
