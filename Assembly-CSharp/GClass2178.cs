using System;
using Comfort.Common;
using EFT;

// Token: 0x020012AE RID: 4782
public class GClass2178 : GClass2177
{
	// Token: 0x170016EA RID: 5866
	// (get) Token: 0x06009979 RID: 39289 RVA: 0x001DDD54 File Offset: 0x001DBF54
	public static GClass2178 Instance
	{
		get
		{
			if (GClass2178.Gclass2178_0 == null)
			{
				GClass2178.Gclass2178_0 = new GClass2178();
			}
			return GClass2178.Gclass2178_0;
		}
	}

	// Token: 0x0600997A RID: 39290 RVA: 0x004C9314 File Offset: 0x004C7514
	public void PauseEffects()
	{
		this.EphysicalCondition_0 = GamePlayerOwner.MyPlayer.MovementContext.PhysicalCondition;
		GamePlayerOwner.MyPlayer.MovementContext.ResetPhysicalCondition();
		base.method_0(GamePlayerOwner.MyPlayer);
		Singleton<BetterAudio>.Instance.TogglePauseTinnitusEffect(true);
		GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3546>().Invoke(GamePlayerOwner.MyPlayer.ProfileId, true);
	}

	// Token: 0x0600997B RID: 39291 RVA: 0x004C9378 File Offset: 0x004C7578
	public void UnpauseEffects()
	{
		this.EphysicalCondition_0 = EPhysicalCondition.None;
		GamePlayerOwner.MyPlayer.MovementContext.CopyPhysicalCondition(this.EphysicalCondition_0);
		base.method_1(GamePlayerOwner.MyPlayer);
		Singleton<BetterAudio>.Instance.TogglePauseTinnitusEffect(false);
		GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3546>().Invoke(GamePlayerOwner.MyPlayer.ProfileId, false);
	}

	// Token: 0x04007D61 RID: 32097
	[NonSerialized]
	public static GClass2178 Gclass2178_0;

	// Token: 0x04007D62 RID: 32098
	[NonSerialized]
	public EPhysicalCondition EphysicalCondition_0;
}
