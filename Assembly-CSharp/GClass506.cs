using System;
using EFT;
using UnityEngine;

// Token: 0x02000422 RID: 1058
public class GClass506 : GClass429, IProductionUpdate
{
	// Token: 0x06002280 RID: 8832 RVA: 0x0018DBA4 File Offset: 0x0018BDA4
	public GClass506(BotOwner owner, PatrollingData data, BotObserveDataClass botObserveData) : base(owner)
	{
		this.Vector3_0 = owner.LookDirection;
		this.BotObserveDataClass = botObserveData;
		this.Data = data;
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x00301C20 File Offset: 0x002FFE20
	public void Update()
	{
		if (this.Data.Status == PatrolStatus.stay)
		{
			if (this.Float_0 < Time.time)
			{
				PatrolPoint subPoint = this.Data.CurPatrolPoint.GetSubPoint(this.BotOwner_0.BotFollower.Index);
				if (subPoint.HaveLookSide)
				{
					this.Vector3_0 = subPoint.LookDir(0);
				}
				else
				{
					this.Float_0 = Time.time + 10f;
					Vector3 vector = GClass369.Test4Sides(this.BotOwner_0.LookDirection, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
					if (vector == Vector3.one)
					{
						this.BotObserveDataClass.SetVector(this.BotOwner_0.Mover.NormDirCurPoint, 25f);
						return;
					}
					vector.y = 0f;
					this.Vector3_0 = vector;
					if (this.Vector3_0 == Vector3.zero)
					{
						this.Vector3_0 = this.BotOwner_0.LookDirection;
					}
					this.BotObserveDataClass.SetVector(this.Vector3_0, 25f);
				}
			}
			this.BotObserveDataClass.SetVectorToLook(this.Vector3_0);
			this.BotObserveDataClass.Update();
		}
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x0018DBC7 File Offset: 0x0018BDC7
	public void SetDefault(bool max)
	{
		this.Float_0 = 0f;
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x0018DBD4 File Offset: 0x0018BDD4
	public void SetComeToPoint()
	{
	}

	// Token: 0x0400188A RID: 6282
	[NonSerialized]
	public BotObserveDataClass BotObserveDataClass;

	// Token: 0x0400188B RID: 6283
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400188C RID: 6284
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400188D RID: 6285
	[NonSerialized]
	public PatrollingData Data;
}
