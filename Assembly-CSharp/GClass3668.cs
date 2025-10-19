using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x02001C65 RID: 7269
public class GClass3668 : GInterface462
{
	// Token: 0x17002634 RID: 9780
	// (get) Token: 0x0600DC2F RID: 56367 RVA: 0x00209ABA File Offset: 0x00207CBA
	public NPCObject Animator { get; }

	// Token: 0x17002635 RID: 9781
	// (get) Token: 0x0600DC30 RID: 56368 RVA: 0x00209AC2 File Offset: 0x00207CC2
	public GClass3617 DialogController { get; }

	// Token: 0x0600DC31 RID: 56369 RVA: 0x00209ACA File Offset: 0x00207CCA
	public GClass3668(NPCObject npc, GClass3617 dialogController)
	{
		this.Animator = npc;
		this.DialogController = dialogController;
	}

	// Token: 0x0600DC32 RID: 56370 RVA: 0x00583978 File Offset: 0x00581B78
	public Task ExecuteDialogOption(GClass4067 animationData)
	{
		GClass3668.Struct954 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3668_0 = this;
		@struct.animationData = animationData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3668.Struct954>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC33 RID: 56371 RVA: 0x005839C4 File Offset: 0x00581BC4
	public Task method_0(List<GClass4073> subtitleData)
	{
		GClass3668.Struct953 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.subtitleData = subtitleData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3668.Struct953>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC34 RID: 56372 RVA: 0x00209AE0 File Offset: 0x00207CE0
	public void SkipAnimation()
	{
		GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3551>().Invoke(ESubtitlesSource.Common);
	}

	// Token: 0x0400A7CC RID: 42956
	[CompilerGenerated]
	[NonSerialized]
	public NPCObject Npcobject_0;

	// Token: 0x0400A7CD RID: 42957
	[CompilerGenerated]
	[NonSerialized]
	public GClass3617 Gclass3617_0;
}
