using System;
using EFT;
using UnityEngine;

// Token: 0x02000488 RID: 1160
public class GClass595 : BotRequest
{
	// Token: 0x060026AD RID: 9901 RVA: 0x001906D7 File Offset: 0x0018E8D7
	public GClass595(Player requester, Vector3 dir) : base(requester, BotRequestType.hold)
	{
		this.EndTimeBeforeTaken = Time.time + LocalBotSettingsProviderClass.Core.HOLD_REQUEST_TIME_SEC;
		this.Direction = new Vector3?(dir);
	}

	// Token: 0x17000697 RID: 1687
	// (get) Token: 0x060026AE RID: 9902 RVA: 0x00190703 File Offset: 0x0018E903
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Fight;
		}
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x00190706 File Offset: 0x0018E906
	public override void PlayerDestroy(Player player)
	{
	}

	// Token: 0x060026B0 RID: 9904 RVA: 0x0030E158 File Offset: 0x0030C358
	public override void Take(BotOwner executor)
	{
		base.Take(executor);
		base.SetEndTimeOnTake(LocalBotSettingsProviderClass.Core.HOLD_REQUEST_TIME_SEC);
		if (this.Direction != null)
		{
			this.SetDirection(this.Direction.Value, this.Requester.PlayerBones.Head.position);
		}
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x0030E1B0 File Offset: 0x0030C3B0
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return default(AICoreActionEndStruct);
	}

	// Token: 0x060026B2 RID: 9906 RVA: 0x0030E1C8 File Offset: 0x0030C3C8
	public override bool CanProceed()
	{
		return this.Executor.Memory.GoalEnemy == null || (!this.Executor.Memory.GoalEnemy.IsVisible && Time.time - this.Executor.Memory.GoalEnemy.TimeLastSeen >= 10f);
	}

	// Token: 0x060026B3 RID: 9907 RVA: 0x00190708 File Offset: 0x0018E908
	public override bool CanRequest(BotOwner requester)
	{
		return true;
	}

	// Token: 0x060026B4 RID: 9908 RVA: 0x0030E22C File Offset: 0x0030C42C
	public void SetDirection(Vector3 dir, Vector3 headPos)
	{
		dir.y = 0f;
		Vector3 position = this.Executor.GetPlayer.PlayerBones.Head.position;
		dir = GClass855.NormalizeFastSelf(dir);
		RaycastHit raycastHit;
		Vector3 direction;
		if (Physics.Raycast(new Ray(headPos, dir), out raycastHit, 12f, LayerMaskClass.HighPolyWithTerrainMaskAI))
		{
			direction = raycastHit.point - position;
		}
		else
		{
			direction = headPos + dir * 25f - position;
		}
		if (Physics.Raycast(new Ray(position, direction), out raycastHit, 2f, LayerMaskClass.HighPolyWithTerrainMaskAI))
		{
			Vector3 p = headPos + dir * 12f;
			Vector3 dir2 = GClass369.Test4Sides(GClass369.GetProjectionPoint(position, headPos, p) - position, position);
			this.method_0(dir2);
			return;
		}
		Vector3 dir3 = GClass369.Test4Sides(dir, position);
		this.method_0(dir3);
	}

	// Token: 0x060026B5 RID: 9909 RVA: 0x0030E314 File Offset: 0x0030C514
	public void method_0(Vector3 dir)
	{
		base.SetEndTimeOnTake(LocalBotSettingsProviderClass.Core.HOLD_REQUEST_TIME_SEC);
		this.Executor.BotTalk.TrySay(EPhraseTrigger.Roger, true);
		this.Direction = new Vector3?(dir);
		this.Executor.Memory.botObserveData.SetVectorToLook(this.Direction.Value);
	}

	// Token: 0x04001AE7 RID: 6887
	[NonSerialized]
	public const float Float_0 = 12f;

	// Token: 0x04001AE8 RID: 6888
	[NonSerialized]
	public const float Float_1 = 25f;

	// Token: 0x04001AE9 RID: 6889
	public Vector3? Direction;
}
