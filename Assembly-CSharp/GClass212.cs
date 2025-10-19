using System;
using EFT;
using UnityEngine;

// Token: 0x0200015D RID: 349
public class GClass212 : GClass200<GClass31>
{
	// Token: 0x060008DA RID: 2266 RVA: 0x0017B42C File Offset: 0x0017962C
	public GClass212(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x0028A284 File Offset: 0x00288484
	public override void UpdateNodeByBrain(GClass31 data)
	{
		base.method_0(true);
		if (this.Bool_1)
		{
			this.Bool_1 = false;
			return;
		}
		this.BotOwner_0.Sprint(false, true);
		if (this.Float_0 < Time.time)
		{
			this.method_6(data);
		}
		if (this.UseBaseLook)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
		}
		if (!this.Bool_0)
		{
			this.BotOwner_0.SetPose(1f);
			this.BotOwner_0.SetTargetMoveSpeed(1f);
			CustomNavigationPoint customNavigationPoint;
			if (data != null)
			{
				customNavigationPoint = data.Point;
			}
			else
			{
				customNavigationPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
			}
			if (customNavigationPoint != null)
			{
				if (customNavigationPoint.IsFreeById(this.BotOwner_0.Id))
				{
					this.BotOwner_0.GoToPoint(customNavigationPoint);
					this.Bool_0 = true;
				}
				else
				{
					this.Float_0 = 0f;
				}
			}
		}
		if (data != null)
		{
			this.BotOwner_0.Memory.SetCoverPoints(data.Point, "");
		}
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, (data != null) ? data.Point : null))
		{
			return;
		}
		this.method_5();
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x0017B43C File Offset: 0x0017963C
	public void method_5()
	{
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.SetPose(0.01f);
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x0028A3BC File Offset: 0x002885BC
	public void method_6(GClass31 data)
	{
		this.BotOwner_0.BotLight.TurnOff(true, false);
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.Bool_0 = false;
		CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotAttackManager.PointToGo();
		if (data != null && data.Point.IsFreeById(this.BotOwner_0.Id))
		{
			this.BotOwner_0.GoToPoint(data.Point);
			return;
		}
		if (customNavigationPoint != null)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
			this.BotOwner_0.GoToPoint(customNavigationPoint);
		}
	}

	// Token: 0x040007C1 RID: 1985
	public bool UseBaseLook = true;

	// Token: 0x040007C2 RID: 1986
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007C3 RID: 1987
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040007C4 RID: 1988
	[NonSerialized]
	public bool Bool_1;
}
