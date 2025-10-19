using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200042B RID: 1067
public class GClass513 : GClass510
{
	// Token: 0x060022C5 RID: 8901 RVA: 0x00303304 File Offset: 0x00301504
	public GClass513(BotOwner owner, PatrollingData data, IBossLogic bossLogic) : base(owner, data)
	{
		this.IBossLogic = bossLogic;
		this.IBossLogic.OnPositionsRecalculated += this.method_1;
		List<BotOwner> followers = owner.Boss.Followers;
		owner.Boss.OnFollowerStatusChange += this.method_3;
		foreach (BotOwner bot in followers)
		{
			this.method_2(bot);
		}
	}

	// Token: 0x060022C6 RID: 8902 RVA: 0x0018DDD6 File Offset: 0x0018BFD6
	public Vector3 GetLookToPoint()
	{
		return this.IBossLogic.GetTargetToLook();
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x0030339C File Offset: 0x0030159C
	public override void Update()
	{
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		bool val = true;
		if (this.CustomNavigationPoint_0 != null)
		{
			Vector3 firePosition = this.CustomNavigationPoint_0.FirePosition;
			float num;
			val = (!GClass510.IsCome(this.BotOwner_0, new Vector3?(firePosition), false, out num) && num > 4f);
		}
		this.BotOwner_0.Sprint(val, true);
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.BotOwner_0.SetPose(0.1f);
			this.BotOwner_0.StopMove();
			this.BotOwner_0.LookData.SetLookPointByHearing(this.CustomNavigationPoint_0);
			return;
		}
		if (this.IBossLogic.PointForBoss != null)
		{
			bool useFightLogic = true;
			if (this.Float_3 < Time.time)
			{
				this.Float_3 = Time.time + 20f;
				this.BotOwner_0.BotAttackManager.TryPointGetting(this.IBossLogic.PointForBoss.Value, CoverShootType.shoot, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, CoverSearchType.distToToCenter, new ShootPointClass(this.IBossLogic.GetTargetToLook(), 1f), new Action<CustomNavigationPoint>(this.method_4), new Action(GClass513.Class259.class259_0.method_0), false, false, useFightLogic, null);
			}
		}
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x00303500 File Offset: 0x00301700
	public override void DrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Vector3 up = Vector3.up;
		if (this.IBossLogic.PointForBoss != null)
		{
			Gizmos.DrawLine(this.BotOwner_0.Position + up, this.IBossLogic.PointForBoss.Value + up);
		}
		base.DrawGizmosSelected();
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x00303568 File Offset: 0x00301768
	public void method_1()
	{
		this.IBossLogic.SetFollowersPositions();
		foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in this.IBossLogic.FollowersPositions())
		{
			keyValuePair.Key.BotFollower.PatrolDataFollower.SetTarget(new GStruct25(keyValuePair.Value), null);
		}
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x003035F4 File Offset: 0x003017F4
	public void method_2(BotOwner bot)
	{
		bot.BotFollower.PatrolDataFollower.Init(PatrolFollowerType.StayAtPlace, this);
		if (this.BotOwner_0.PatrollingData.Way == null)
		{
			this.BotOwner_0.PatrollingData.PointChooser.ChooseStartWay();
		}
		this.BotOwner_0.PatrollingData.PointChooser.FindPointForFollower(bot, this.BotOwner_0.PatrollingData.Way);
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x0018DDE3 File Offset: 0x0018BFE3
	public void method_3(BotOwner bot, FollowerStatusChange status)
	{
		if (status == FollowerStatusChange.Add)
		{
			this.method_2(bot);
		}
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x0018DDF0 File Offset: 0x0018BFF0
	public override void Dispose()
	{
		this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_3;
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x00303668 File Offset: 0x00301868
	[CompilerGenerated]
	public void method_4(CustomNavigationPoint point)
	{
		this.CustomNavigationPoint_0 = point;
		Vector3 firePosition = point.FirePosition;
		firePosition.y = point.Position.y;
		if ((point.Position - this.BotOwner_0.Position).sqrMagnitude > 1f)
		{
			this.BotOwner_0.GoToPoint(firePosition, true, -1f, false, true, true, false, false);
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(point, true);
	}

	// Token: 0x040018B9 RID: 6329
	[NonSerialized]
	public const float Float_2 = 4f;

	// Token: 0x040018BA RID: 6330
	[NonSerialized]
	public float Float_3;

	// Token: 0x040018BB RID: 6331
	[NonSerialized]
	public IBossLogic IBossLogic;

	// Token: 0x040018BC RID: 6332
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x020022CB RID: 8907
	[CompilerGenerated]
	[Serializable]
	public class Class259
	{
		// Token: 0x06010F16 RID: 69398 RVA: 0x002304F3 File Offset: 0x0022E6F3
		public void method_0()
		{
			Debug.LogError("can' find place for bot to stay");
		}

		// Token: 0x0400D1B0 RID: 53680
		public static readonly GClass513.Class259 class259_0 = new GClass513.Class259();

		// Token: 0x0400D1B1 RID: 53681
		public static Action action_0;
	}
}
