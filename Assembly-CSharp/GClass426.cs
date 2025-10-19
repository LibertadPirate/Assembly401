using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000244 RID: 580
public class GClass426
{
	// Token: 0x1700038A RID: 906
	// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0017F387 File Offset: 0x0017D587
	public GClass425 Answer { get; }

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x06000E4E RID: 3662 RVA: 0x002A101C File Offset: 0x0029F21C
	public bool ShallDelete
	{
		get
		{
			AIRequestStage executing = this.Executing;
			if (executing != AIRequestStage.none && executing - AIRequestStage.lookAt <= 1)
			{
				return Time.time > this.Float_1;
			}
			return Time.time > this.Float_0;
		}
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0017F38F File Offset: 0x0017D58F
	public GClass426(IPlayer requester, EInteraction? gesture, GClass425 answer)
	{
		this.Requester = requester;
		this.GestureByRequester = gesture;
		this.Answer = answer;
		this.Float_0 = Time.time + LocalBotSettingsProviderClass.Core.GESTUS_REQUEST_LIFETIME;
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0017F3C2 File Offset: 0x0017D5C2
	public void StartFirstExecuting()
	{
		this.Executing = AIRequestStage.lookAt;
		this.Float_1 = Time.time + LocalBotSettingsProviderClass.Core.GESTUS_FIRST_STAGE_MAX_TIME;
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0017F3E1 File Offset: 0x0017D5E1
	public void StartSecondExecuting()
	{
		this.Executing = AIRequestStage.gestus;
		this.Float_1 = Time.time + LocalBotSettingsProviderClass.Core.GESTUS_SECOND_STAGE_MAX_TIME;
	}

	// Token: 0x04000C3C RID: 3132
	public IPlayer Requester;

	// Token: 0x04000C3D RID: 3133
	public EInteraction? GestureByRequester;

	// Token: 0x04000C3E RID: 3134
	public BotOwner Executer;

	// Token: 0x04000C3F RID: 3135
	public AIRequestStage Executing;

	// Token: 0x04000C40 RID: 3136
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000C41 RID: 3137
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000C42 RID: 3138
	[CompilerGenerated]
	[NonSerialized]
	public GClass425 Gclass425_0;
}
