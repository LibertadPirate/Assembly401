using System;
using Newtonsoft.Json;

// Token: 0x02001C47 RID: 7239
public class GClass3639 : GClass3632
{
	// Token: 0x170025F4 RID: 9716
	// (get) Token: 0x0600DB76 RID: 56182 RVA: 0x002092D4 File Offset: 0x002074D4
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.PlayerReward;
		}
	}

	// Token: 0x0600DB77 RID: 56183 RVA: 0x002092D8 File Offset: 0x002074D8
	public GClass3639(QuestRewardDataClass reward)
	{
		this.Reward = reward;
	}

	// Token: 0x0400A78A RID: 42890
	[JsonProperty("reward")]
	public readonly QuestRewardDataClass Reward;
}
