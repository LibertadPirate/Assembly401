using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using UnityEngine;

// Token: 0x02001513 RID: 5395
public class GClass2573 : GInterface462
{
	// Token: 0x17001A0F RID: 6671
	// (get) Token: 0x0600AB96 RID: 43926 RVA: 0x001EA31C File Offset: 0x001E851C
	public NPCObject Animator { get; }

	// Token: 0x17001A10 RID: 6672
	// (get) Token: 0x0600AB97 RID: 43927 RVA: 0x001EA324 File Offset: 0x001E8524
	public GClass3617 DialogController { get; }

	// Token: 0x0600AB98 RID: 43928 RVA: 0x001EA32C File Offset: 0x001E852C
	public GClass2573(NPCObject npc, GClass3617 dialogController)
	{
		this.Animator = npc;
		this.DialogController = dialogController;
	}

	// Token: 0x0600AB99 RID: 43929 RVA: 0x004FFDD0 File Offset: 0x004FDFD0
	public Task ExecuteDialogOption(GClass4067 animationData)
	{
		GClass2573.Struct783 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2573_0 = this;
		@struct.animationData = animationData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2573.Struct783>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB9A RID: 43930 RVA: 0x004FFE1C File Offset: 0x004FE01C
	public Task method_0(List<GClass4073> subtitleData)
	{
		GClass2573.Struct782 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.subtitleData = subtitleData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2573.Struct782>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB9B RID: 43931 RVA: 0x004FFE60 File Offset: 0x004FE060
	public void BufferZoneStateChanged(GClass3545.EZoneState state)
	{
		Debug.Log("[DEBUG] BufferZoneStateChanged: " + state.ToString());
		switch (state)
		{
		case GClass3545.EZoneState.KickSoon:
			this.method_1(GClass2573.MongoID_2);
			return;
		case GClass3545.EZoneState.DisabledAfterZryachiyKilled:
			this.method_1(GClass2573.MongoID_0);
			return;
		case GClass3545.EZoneState.DisabledAfterPlayerKilled:
			this.method_1(GClass2573.MongoID_1);
			return;
		case GClass3545.EZoneState.TimeEndingWarning:
			this.method_1(GClass2573.MongoID_3);
			return;
		default:
			return;
		}
	}

	// Token: 0x0600AB9C RID: 43932 RVA: 0x001EA342 File Offset: 0x001E8542
	public void method_1(MongoID dialogId)
	{
		this.DialogController.StartDialog("638f541a29ffd1183d187f57", new MongoID?(dialogId), this);
	}

	// Token: 0x0600AB9D RID: 43933 RVA: 0x001EA360 File Offset: 0x001E8560
	public void SkipAnimation()
	{
		GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3551>().Invoke(ESubtitlesSource.Common);
	}

	// Token: 0x04008A10 RID: 35344
	[NonSerialized]
	public static MongoID MongoID_0 = new MongoID("686d3d182447c52cdb2cefb0");

	// Token: 0x04008A11 RID: 35345
	[NonSerialized]
	public static MongoID MongoID_1 = new MongoID("686eaac2e39b3b7c0583d3df");

	// Token: 0x04008A12 RID: 35346
	[NonSerialized]
	public static MongoID MongoID_2 = new MongoID("686eaef5c7815a78fb8921a4");

	// Token: 0x04008A13 RID: 35347
	[NonSerialized]
	public static MongoID MongoID_3 = new MongoID("686f9b7f5665c8cb658ca74d");

	// Token: 0x04008A14 RID: 35348
	[CompilerGenerated]
	[NonSerialized]
	public NPCObject Npcobject_0;

	// Token: 0x04008A15 RID: 35349
	[CompilerGenerated]
	[NonSerialized]
	public GClass3617 Gclass3617_0;
}
