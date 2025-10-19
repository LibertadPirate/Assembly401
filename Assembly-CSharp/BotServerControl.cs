using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002AB RID: 683
public class BotServerControl : MonoBehaviour
{
	// Token: 0x17000448 RID: 1096
	// (get) Token: 0x060012E6 RID: 4838 RVA: 0x0018268B File Offset: 0x0018088B
	// (set) Token: 0x060012E7 RID: 4839 RVA: 0x00182693 File Offset: 0x00180893
	public BotOwner ControllableBot { get; set; }

	// Token: 0x060012E8 RID: 4840 RVA: 0x0018269C File Offset: 0x0018089C
	public void SetSpring(bool sprint)
	{
		this.ControllableBot.Mover.Sprint(sprint, true);
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x001826B0 File Offset: 0x001808B0
	public void SetBotUnderControl(BotOwner bot)
	{
		this.ControllableBot = bot;
		if (this.ControllableBot != null)
		{
			this.ControllableBot.Brain.Deactivate();
		}
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x001826D7 File Offset: 0x001808D7
	public void Update()
	{
		this.method_0();
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x001826DF File Offset: 0x001808DF
	public void method_0()
	{
		this.ControllableBot == null;
	}

	// Token: 0x04000EBC RID: 3772
	private Vector3 vector3_0;

	// Token: 0x04000EBD RID: 3773
	[CompilerGenerated]
	private BotOwner botOwner_0;
}
