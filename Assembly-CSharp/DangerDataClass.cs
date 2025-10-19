using System;
using EFT;
using UnityEngine;

// Token: 0x020002D0 RID: 720
public class DangerDataClass
{
	// Token: 0x1700049F RID: 1183
	// (get) Token: 0x060014A8 RID: 5288 RVA: 0x00183A2D File Offset: 0x00181C2D
	public bool HaveCloseDanger
	{
		get
		{
			if (this._place != null && this.Float_0 > Time.time)
			{
				this.TargetNull();
				return false;
			}
			return this._place != null;
		}
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x002BD854 File Offset: 0x002BBA54
	public void SetTarget(PlaceForCheck place, BotOwner owner)
	{
		this._place = place;
		this.Float_0 = Time.time + 1f;
		this._curShootTime = 0;
		this.shootTime = UnityEngine.Random.Range(owner.Settings.FileSettings.Mind.MIN_SHOOTS_TIME, owner.Settings.FileSettings.Mind.MAX_SHOOTS_TIME + 1);
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x00183A58 File Offset: 0x00181C58
	public void ShootDone()
	{
		if (this._place != null)
		{
			this._curShootTime++;
			if (this._curShootTime >= this.shootTime)
			{
				this._place = null;
			}
		}
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x00183A85 File Offset: 0x00181C85
	public void TargetNull()
	{
		this._place = null;
	}

	// Token: 0x04000FB3 RID: 4019
	public int _curShootTime;

	// Token: 0x04000FB4 RID: 4020
	public PlaceForCheck _place;

	// Token: 0x04000FB5 RID: 4021
	public int shootTime;

	// Token: 0x04000FB6 RID: 4022
	[NonSerialized]
	public float Float_0;
}
