using System;
using EFT;
using UnityEngine;

// Token: 0x02000479 RID: 1145
public class GClass588 : GInterface12
{
	// Token: 0x060025BB RID: 9659 RVA: 0x0030CF70 File Offset: 0x0030B170
	public GClass588(BotOwner bot)
	{
		this.BotOwner_0 = bot;
		EBotState botState = bot.BotState;
		if (botState - EBotState.PreActive <= 1)
		{
			this.AicoversData_0 = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData;
		}
		this.BotOwner_0.OnBotStateChange += this.method_0;
	}

	// Token: 0x060025BC RID: 9660 RVA: 0x001900CF File Offset: 0x0018E2CF
	public void method_0(EBotState obj)
	{
		if (obj == EBotState.PreActive)
		{
			this.AicoversData_0 = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData;
		}
	}

	// Token: 0x060025BD RID: 9661 RVA: 0x0030CFD0 File Offset: 0x0030B1D0
	public void SetPos(Vector3 pos, bool withLogs = false)
	{
		NavGraphVoxelSimple voxelSafe = this.AicoversData_0.GetVoxelSafe(pos, withLogs);
		if (this.NavGraphVoxelSimple_0 == null || voxelSafe != this.NavGraphVoxelSimple_0)
		{
			if (withLogs)
			{
				Debug.LogError(string.Format("Voxel changed nextVoxel:{0}  {1}", voxelSafe.Id, voxelSafe.Position));
			}
			this.NavGraphVoxelSimple_0 = voxelSafe;
			this.BotOwner_0.VoxelesPersonalData.SetCurrectVoxel(this.NavGraphVoxelSimple_0);
		}
	}

	// Token: 0x060025BE RID: 9662 RVA: 0x001900F5 File Offset: 0x0018E2F5
	public void TryDrawAffectionGizmos()
	{
	}

	// Token: 0x060025BF RID: 9663 RVA: 0x001900F7 File Offset: 0x0018E2F7
	public void Dispose()
	{
		this.BotOwner_0.OnBotStateChange -= this.method_0;
	}

	// Token: 0x04001A9F RID: 6815
	[NonSerialized]
	public NavGraphVoxelSimple NavGraphVoxelSimple_0;

	// Token: 0x04001AA0 RID: 6816
	[NonSerialized]
	public AICoversData AicoversData_0;

	// Token: 0x04001AA1 RID: 6817
	[NonSerialized]
	public BotOwner BotOwner_0;
}
