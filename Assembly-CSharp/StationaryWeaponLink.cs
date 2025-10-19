using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200023E RID: 574
public class StationaryWeaponLink : MonoBehaviour, IAICorePointLink
{
	// Token: 0x1700037B RID: 891
	// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0017F021 File Offset: 0x0017D221
	public int CurOwnerId
	{
		get
		{
			return this._curOwnerId;
		}
	}

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0017F029 File Offset: 0x0017D229
	// (set) Token: 0x06000E18 RID: 3608 RVA: 0x0017F031 File Offset: 0x0017D231
	public bool BadLoad { get; set; }

	// Token: 0x06000E19 RID: 3609 RVA: 0x002A0738 File Offset: 0x0029E938
	public bool Init()
	{
		StationaryWeaponLink.Class159 @class = new StationaryWeaponLink.Class159();
		this.SetOwner(null);
		List<StationaryWeapon> list = LocationScene.GetAllObjects<StationaryWeapon>(false).ToList<StationaryWeapon>();
		if (list.Count == 0)
		{
			this.BadLoad = true;
			return false;
		}
		@class.pos = base.transform.position;
		StationaryWeapon stationaryWeapon = list.Aggregate(new Func<StationaryWeapon, StationaryWeapon, StationaryWeapon>(@class.method_0));
		if ((@class.pos - stationaryWeapon.OperatorPosition).sqrMagnitude > 1f)
		{
			this.BadLoad = true;
			return false;
		}
		this.Weapon = stationaryWeapon;
		this.InitialDir = -GClass855.NormalizeFastSelf(this.Weapon.WeaponTransform.rotation * Vector3.up);
		float num = Mathf.Max(this.Weapon.YawLimit.x, this.Weapon.YawLimit.y);
		float num2 = Mathf.Min(this.Weapon.YawLimit.x, this.Weapon.YawLimit.y);
		float num3 = (num - num2) / 2f * 1.15f;
		this.CosAngleBase = Mathf.Cos(num3 * 0.017453292f);
		return true;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x0017F03A File Offset: 0x0017D23A
	public bool IsGrenade()
	{
		return this.Weapon.Animation == StationaryWeapon.EStationaryAnimationType.AGS_17;
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x0017F04A File Offset: 0x0017D24A
	public bool IsFree(int id)
	{
		return this.CurOwnerId == id || (!this.Weapon.Locked && this.CurOwnerId < 0);
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x0017F072 File Offset: 0x0017D272
	public void ClearOwner()
	{
		this.SetOwner(null);
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x0017F07B File Offset: 0x0017D27B
	public void SetOwner(BotOwner bot)
	{
		this._curOwner = bot;
		if (this._curOwner != null)
		{
			this._curOwnerId = this._curOwner.Id;
			return;
		}
		this._curOwnerId = -1;
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x0017F0AB File Offset: 0x0017D2AB
	public void Dispose()
	{
		if (this._curOwner != null)
		{
			this._curOwnerId = -1;
			this._curOwner = null;
		}
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0017F0C9 File Offset: 0x0017D2C9
	public bool HaveAmmo()
	{
		this._weaponItem = (this.Weapon.Item as Weapon);
		return this._weaponItem != null && this._weaponItem.GetCurrentMagazineCount() > 0;
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x002A0860 File Offset: 0x0029EA60
	public string AmmoInfo()
	{
		this._weaponItem = (this.Weapon.Item as Weapon);
		if (this._weaponItem == null)
		{
			return "_weaponItem == null";
		}
		return string.Format("IdWeapon:{0} count:{1}", this._weaponItem.Id, this._weaponItem.GetCurrentMagazineCount());
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x0017F0F9 File Offset: 0x0017D2F9
	public void SetCorePoint(AICorePoint core)
	{
		this._corePoint = core;
		this._corePointId = this._corePoint.Id;
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x0017F113 File Offset: 0x0017D313
	public void Restore(AICorePointHolder holder)
	{
		if (this._corePoint == null)
		{
			this._corePoint = holder.GetCorePoint(this._corePointId);
		}
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x0017F135 File Offset: 0x0017D335
	public bool CanTakeByPrevDeath(float needPeriod)
	{
		return this._lastDeathAtStationary < 0f || Time.time - this._lastDeathAtStationary > needPeriod;
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x0017F155 File Offset: 0x0017D355
	public void DeathAtStationary()
	{
		this._lastDeathAtStationary = Time.time;
	}

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0017F162 File Offset: 0x0017D362
	public AICorePoint CorePointInGame
	{
		get
		{
			return this._corePoint;
		}
	}

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0017F16A File Offset: 0x0017D36A
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x04000C10 RID: 3088
	public StationaryWeapon Weapon;

	// Token: 0x04000C11 RID: 3089
	public Vector3 InitialDir;

	// Token: 0x04000C12 RID: 3090
	public float CosAngleBase;

	// Token: 0x04000C13 RID: 3091
	private Weapon _weaponItem;

	// Token: 0x04000C14 RID: 3092
	private BotOwner _curOwner;

	// Token: 0x04000C15 RID: 3093
	private int _curOwnerId = -1;

	// Token: 0x04000C16 RID: 3094
	private float _lastDeathAtStationary = -99999f;

	// Token: 0x04000C18 RID: 3096
	[SerializeField]
	private int _corePointId;

	// Token: 0x04000C19 RID: 3097
	[SerializeField]
	private AICorePoint _corePoint;

	// Token: 0x02002252 RID: 8786
	[CompilerGenerated]
	public class Class159
	{
		// Token: 0x06010E03 RID: 69123 RVA: 0x00644C88 File Offset: 0x00642E88
		public StationaryWeapon method_0(StationaryWeapon x1, StationaryWeapon x2)
		{
			if ((x1.OperatorPosition - this.pos).magnitude > (x2.OperatorPosition - this.pos).magnitude)
			{
				return x2;
			}
			return x1;
		}

		// Token: 0x0400D067 RID: 53351
		public Vector3 pos;
	}
}
