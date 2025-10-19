using System;
using EFT;
using UnityEngine;

// Token: 0x0200040D RID: 1037
public class GClass569 : GClass563
{
	// Token: 0x060021C1 RID: 8641 RVA: 0x0018D43E File Offset: 0x0018B63E
	public GClass569(BotOwner owner, int index, GClass513 bossStayAtPlace) : base(owner, index)
	{
		this.Gclass513_0 = bossStayAtPlace;
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x002FEEC4 File Offset: 0x002FD0C4
	public override bool SetTarget(GStruct25 trg, Vector3? lookSide)
	{
		bool flag = (this.Vector3_1 - trg.Position).sqrMagnitude > 1f;
		this.Vector3_1 = trg.Position;
		return (!flag && this.BotOwner_0.Memory.IsInCover) || this.method_2(false);
	}

	// Token: 0x060021C3 RID: 8643 RVA: 0x002FEF1C File Offset: 0x002FD11C
	public override void OnDrawSelectedGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawLine(this.Vector3_0, this.BotOwner_0.Position + Vector3.up);
		Gizmos.DrawLine(this.Vector3_1, this.BotOwner_0.Position + Vector3.up);
	}

	// Token: 0x060021C4 RID: 8644 RVA: 0x002FEF74 File Offset: 0x002FD174
	public override void Update()
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			return;
		}
		if (this.Float_4 < Time.time)
		{
			this.Float_4 = Time.time + 10f;
			this.method_2(true);
		}
		Vector3 firePosition = this.CustomNavigationPoint_0.FirePosition;
		firePosition.y = this.CustomNavigationPoint_0.Position.y;
		float num;
		bool flag = GClass510.IsCome(this.BotOwner_0, new Vector3?(firePosition), false, out num);
		bool val = !flag && num > 4f;
		this.BotOwner_0.Sprint(val, true);
		if (flag)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(this.CustomNavigationPoint_0);
			this.BotOwner_0.SetPose(0.1f);
			this.BotOwner_0.StopMove();
		}
		else
		{
			this.BotObserveDataClass.SetVector(this.BotOwner_0.Mover.NormDirCurPoint, 15f);
			if (this.Float_0 < Time.time)
			{
				this.Float_0 = Time.time + 1.5f;
				this.BotOwner_0.GoToPoint(firePosition, true, -1f, false, true, true, false, false);
			}
		}
		this.BotObserveDataClass.Update();
	}

	// Token: 0x060021C5 RID: 8645 RVA: 0x002FF09C File Offset: 0x002FD29C
	public bool method_2(bool checkCur)
	{
		this.Vector3_0 = this.Gclass513_0.GetLookToPoint();
		if (this.BotOwner_0.Memory.GoalEnemy == null || this.BotOwner_0.Memory.IsPeace)
		{
			CoverSearchData data = new CoverSearchData(this.Vector3_1, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 4900f, 0f, CoverSearchType.distToToCenter, new ShootPointClass(this.Vector3_0, 1f), null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, checkCur);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
			this.CustomNavigationPoint_0 = coverPointMain;
		}
		return false;
	}

	// Token: 0x040017F9 RID: 6137
	[NonSerialized]
	public const float Float_2 = 4f;

	// Token: 0x040017FA RID: 6138
	[NonSerialized]
	public float Float_3;

	// Token: 0x040017FB RID: 6139
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040017FC RID: 6140
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x040017FD RID: 6141
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040017FE RID: 6142
	[NonSerialized]
	public GClass513 Gclass513_0;

	// Token: 0x040017FF RID: 6143
	[NonSerialized]
	public float Float_4;
}
