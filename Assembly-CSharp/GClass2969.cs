using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x0200179C RID: 6044
public class GClass2969 : GClass2963
{
	// Token: 0x0600BF22 RID: 48930 RVA: 0x001F6C03 File Offset: 0x001F4E03
	public static GClass2969 CreateInstance(GameObject gameObject)
	{
		return new GClass2969(gameObject.AddComponent<QuickUseItemAnimationHandsController>());
	}

	// Token: 0x0600BF23 RID: 48931 RVA: 0x001F6C10 File Offset: 0x001F4E10
	public GClass2969(QuickUseItemAnimationHandsController handsAnimationController) : base(handsAnimationController)
	{
		this.QuickUseItemAnimationHandsController_0 = handsAnimationController;
	}

	// Token: 0x0600BF24 RID: 48932 RVA: 0x00538FE0 File Offset: 0x005371E0
	public override Task Spawn(float animationSpeed)
	{
		GClass2969.Struct880 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2969_0 = this;
		@struct.animationSpeed = animationSpeed;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2969.Struct880>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF25 RID: 48933 RVA: 0x001F6C20 File Offset: 0x001F4E20
	public override Task Execute(ICommandMessage command)
	{
		return Task.CompletedTask;
	}

	// Token: 0x0600BF26 RID: 48934 RVA: 0x001F6C27 File Offset: 0x001F4E27
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_0(float animationSpeed)
	{
		return base.Spawn(animationSpeed);
	}

	// Token: 0x0400980B RID: 38923
	[NonSerialized]
	public QuickUseItemAnimationHandsController QuickUseItemAnimationHandsController_0;
}
