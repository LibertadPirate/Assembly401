using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x0200179B RID: 6043
public class GClass2968 : GClass2963
{
	// Token: 0x0600BF1F RID: 48927 RVA: 0x001F6BED File Offset: 0x001F4DED
	public static GClass2968 CreateInstance(GameObject gameObject)
	{
		return new GClass2968(gameObject.AddComponent<MedsAnimationHandsController>());
	}

	// Token: 0x0600BF20 RID: 48928 RVA: 0x001F6BFA File Offset: 0x001F4DFA
	public GClass2968(BaseAnimationHandsController handsAnimationController) : base(handsAnimationController)
	{
	}

	// Token: 0x0600BF21 RID: 48929 RVA: 0x00538FA4 File Offset: 0x005371A4
	public override Task Execute(ICommandMessage command)
	{
		GClass2968.Struct879 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2968.Struct879>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
