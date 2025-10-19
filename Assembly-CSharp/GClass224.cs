using System;
using EFT;
using UnityEngine;

// Token: 0x02000170 RID: 368
public abstract class GClass224 : GClass222
{
	// Token: 0x06000926 RID: 2342 RVA: 0x0017B93C File Offset: 0x00179B3C
	public GClass224(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x0028B104 File Offset: 0x00289304
	public override void NotMovingCheck()
	{
		if (this.Float_2 > Time.time)
		{
			return;
		}
		this.Float_2 = Time.time + 1f;
		int id = this.BotOwner_0.Memory.GoalEnemy.Person.Id;
		Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		this.Vector3_0 = currPosition;
		if (this.Int_0 == id)
		{
			float sqrMagnitude = (this.Vector3_0 - currPosition).sqrMagnitude;
			Vector3 vector;
			if (!this.BotOwner_0.MoveToEnemyData.ShallRecalWay(out vector) && this.BotOwner_0.HasPathAndNotComplete)
			{
				if (Time.time - this.BotOwner_0.Mover.LastPathSetTime < 1f)
				{
					return;
				}
				if (sqrMagnitude < 4f)
				{
					return;
				}
			}
		}
		this.Int_0 = id;
		if (!BotRun.CalcPathToMoveZigZagAndGo(currPosition, this.BotOwner_0, EZigZAgType.allSteps))
		{
			base.NotMovingCheck();
		}
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x0017B94C File Offset: 0x00179B4C
	public void method_7()
	{
		this.BotOwner_0.StopMove();
	}

	// Token: 0x040007D9 RID: 2009
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040007DA RID: 2010
	[NonSerialized]
	public float Float_2;

	// Token: 0x040007DB RID: 2011
	[NonSerialized]
	public int Int_0 = -1;
}
