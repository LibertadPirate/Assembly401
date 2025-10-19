using System;
using EFT;
using UnityEngine;

// Token: 0x02000163 RID: 355
public class GClass215 : GClass200<GClass26>
{
	// Token: 0x060008F6 RID: 2294 RVA: 0x0017B5A3 File Offset: 0x001797A3
	public GClass215(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0028A870 File Offset: 0x00288A70
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.Gclass592_0 = (this.BotOwner_0.BotRequestController.CurRequest as GClass592);
		if (this.Gclass592_0 == null)
		{
			return;
		}
		this.BotOwner_0.Sprint(false, true);
		if (this.Float_0 < Time.time)
		{
			this.method_6();
		}
		if (this.UseBaseLook)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
		}
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, null))
		{
			return;
		}
		this.method_5();
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0017B5B3 File Offset: 0x001797B3
	public void method_5()
	{
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.SetPose(0.01f);
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0028A938 File Offset: 0x00288B38
	public void method_6()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.BotOwner_0.BotLight.TurnOff(true, false);
		if (this.Gclass592_0.IsExecuterFar())
		{
			Vector3 position = this.Gclass592_0.Requester.Position;
			this.BotOwner_0.BotLight.TurnOff(true, false);
			CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(position, 1f, false);
			if ((position - freeClosePoint.Position).sqrMagnitude < 64f)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(freeClosePoint, true);
				this.BotOwner_0.GoToPoint(freeClosePoint);
				return;
			}
			Vector3 a = GClass855.NormalizeFastSelf(position - this.BotOwner_0.Position);
			Vector3 targetPoint = position - a * 2f;
			this.BotOwner_0.MoveToEnemyData.TryMoveToEnemy(targetPoint);
		}
	}

	// Token: 0x040007C8 RID: 1992
	public bool UseBaseLook = true;

	// Token: 0x040007C9 RID: 1993
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007CA RID: 1994
	[NonSerialized]
	public GClass592 Gclass592_0;
}
