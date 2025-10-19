using System;
using EFT;
using UnityEngine;

// Token: 0x0200016F RID: 367
public abstract class GClass222 : GClass200<GClass26>
{
	// Token: 0x06000922 RID: 2338 RVA: 0x0017B933 File Offset: 0x00179B33
	public GClass222(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0028AFFC File Offset: 0x002891FC
	public bool method_5(out Vector3 curTargetPos)
	{
		if (!this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			curTargetPos = Vector3.zero;
			return false;
		}
		curTargetPos = this.BotOwner_0.Mover.CurrentCornerPoint;
		return GClass369.CanShoot(curTargetPos, this.BotOwner_0.Memory.GoalEnemy);
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x0028B05C File Offset: 0x0028925C
	public void method_6()
	{
		if (this.Float_1 > Time.time)
		{
			return;
		}
		this.Float_1 = Time.time + 2f;
		if (this.BotOwner_0.WeaponManager.IsMelee)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMain();
		}
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0028B0B0 File Offset: 0x002892B0
	public virtual void NotMovingCheck()
	{
		if (this.Float_0 > Time.time)
		{
			return;
		}
		this.Float_0 = Time.time + 3f;
		Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		this.BotOwner_0.MoveToEnemyData.TryMoveToEnemy(currPosition);
	}

	// Token: 0x040007D7 RID: 2007
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007D8 RID: 2008
	[NonSerialized]
	public float Float_1;
}
