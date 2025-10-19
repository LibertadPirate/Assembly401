using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI;
using UnityEngine;

// Token: 0x02001E89 RID: 7817
public class GClass3792
{
	// Token: 0x0600F120 RID: 61728 RVA: 0x005D6680 File Offset: 0x005D4880
	public Task PlayVoice(string voiceName)
	{
		GClass3792.Struct1110 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3792_0 = this;
		@struct.voiceName = voiceName;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3792.Struct1110>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600F121 RID: 61729 RVA: 0x005D66CC File Offset: 0x005D48CC
	public void method_0(string voiceName, TagBank bank)
	{
		int num = UnityEngine.Random.Range(0, bank.Clips.Length);
		TaggedClip taggedClip = bank.Clips[num];
		Singleton<GUISounds>.Instance.ForcePlaySound(taggedClip.Clip).HandleExceptions();
	}
}
