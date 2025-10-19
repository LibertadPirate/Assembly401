using System;
using System.Threading.Tasks;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001796 RID: 6038
public class GClass2964 : GClass2963
{
	// Token: 0x0600BE61 RID: 48737 RVA: 0x001F647A File Offset: 0x001F467A
	public static GClass2964 CreateInstance(GameObject gameObject)
	{
		return new GClass2964(gameObject.AddComponent<EmptyAnimationHandsController>());
	}

	// Token: 0x0600BE62 RID: 48738 RVA: 0x001F6487 File Offset: 0x001F4687
	public GClass2964(BaseAnimationHandsController handsAnimationController) : base(handsAnimationController)
	{
	}

	// Token: 0x0600BE63 RID: 48739 RVA: 0x001F6490 File Offset: 0x001F4690
	public override Task Execute(ICommandMessage command)
	{
		return Task.CompletedTask;
	}
}
