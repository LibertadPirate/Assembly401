using System;
using EFT;
using UnityEngine;

// Token: 0x02000142 RID: 322
public class GClass201 : GClass200<GClass26>
{
	// Token: 0x06000880 RID: 2176 RVA: 0x0017AF76 File Offset: 0x00179176
	public GClass201(BotOwner bot) : base(bot)
	{
		this.Gclass25_0 = new GClass25(1f, new Action(this.method_5), false);
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x00288054 File Offset: 0x00286254
	public void method_5()
	{
		PlantedMineAIInfo deactivatingPlace = this.BotOwner_0.BewarePlantedMine.DeactivatingPlace;
		if (deactivatingPlace == null)
		{
			return;
		}
		Vector3 a = deactivatingPlace.Pos - this.BotOwner_0.Position;
		Vector3 position = this.BotOwner_0.Position;
		Vector3 end = this.BotOwner_0.Position + a * 0.8f;
		this.Bool_0 = Physics.Linecast(position, end, LayerMaskClass.HighPolyWithTerrainMask);
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x002880CC File Offset: 0x002862CC
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (!this.BotOwner_0.BewarePlantedMine.CanDeactivate())
		{
			return;
		}
		PlantedMineAIInfo deactivatingPlace = this.BotOwner_0.BewarePlantedMine.DeactivatingPlace;
		if (deactivatingPlace == null)
		{
			return;
		}
		deactivatingPlace.SetDeactivate(this.BotOwner_0.Id);
		float sqrMagnitude = (deactivatingPlace.Pos - this.BotOwner_0.Position).sqrMagnitude;
		this.BotOwner_0.Sprint(false, true);
		if (sqrMagnitude < 5.29f)
		{
			this.Gclass25_0.Update();
			if (!this.Bool_0)
			{
				this.method_6();
				this.BotOwner_0.SetPose(0.1f);
				this.BotOwner_0.StopMove();
				this.BotOwner_0.Steering.LookToPoint(deactivatingPlace.Pos);
			}
		}
		else
		{
			this.method_7(deactivatingPlace.Pos);
		}
		base.method_0(false);
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x0017AFA3 File Offset: 0x001791A3
	public void method_6()
	{
		this.BotOwner_0.BewarePlantedMine.DoDeactivateCurrent();
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0017AFB5 File Offset: 0x001791B5
	public void method_7(Vector3 pos)
	{
		if (this.Float_0 < Time.time)
		{
			this.BotOwner_0.Mover.GoToPoint(pos, false, 0.5f, false, true, false, false);
			this.Float_0 = Time.time + 5f;
		}
	}

	// Token: 0x0400077B RID: 1915
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400077C RID: 1916
	[NonSerialized]
	public const float Float_1 = 5.29f;

	// Token: 0x0400077D RID: 1917
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x0400077E RID: 1918
	[NonSerialized]
	public bool Bool_0 = true;
}
