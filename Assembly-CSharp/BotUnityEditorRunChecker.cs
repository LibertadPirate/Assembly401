using System;
using System.Collections.Generic;
using System.Diagnostics;
using EFT;
using UnityEngine;

// Token: 0x020003EC RID: 1004
public class BotUnityEditorRunChecker : GClass429
{
	// Token: 0x060020B0 RID: 8368 RVA: 0x0018CA68 File Offset: 0x0018AC68
	public BotUnityEditorRunChecker(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060020B1 RID: 8369 RVA: 0x0018CA7C File Offset: 0x0018AC7C
	public void Activate()
	{
	}

	// Token: 0x060020B2 RID: 8370 RVA: 0x0018CA7E File Offset: 0x0018AC7E
	public void ManualLateUpdate()
	{
	}

	// Token: 0x060020B3 RID: 8371 RVA: 0x002F8300 File Offset: 0x002F6500
	public void method_0(bool obj)
	{
		if (!GClass4062.enabled)
		{
			StackTrace callstack = new StackTrace();
			this.List.Add(new GStruct24
			{
				callstack = callstack,
				val = obj,
				FrameIndex = Time.frameCount
			});
		}
	}

	// Token: 0x060020B4 RID: 8372 RVA: 0x0018CA80 File Offset: 0x0018AC80
	public void Dispose()
	{
	}

	// Token: 0x04001758 RID: 5976
	[NonSerialized]
	public List<GStruct24> List = new List<GStruct24>();
}
