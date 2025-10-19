using System;
using UnityEngine;

// Token: 0x02000CD1 RID: 3281
public class GClass1327 : GClass1326
{
	// Token: 0x06006593 RID: 26003 RVA: 0x001BC020 File Offset: 0x001BA220
	public GClass1327(float duration, string name, bool isLooping, int clipInstanceId) : base(duration, name)
	{
		this.IsLooping = isLooping;
		this.ClipInstanceId = clipInstanceId;
	}

	// Token: 0x06006594 RID: 26004 RVA: 0x001BC039 File Offset: 0x001BA239
	public static GClass1327 Create(AnimationClip animClip)
	{
		if (animClip != null)
		{
			return GClass1327.Create(animClip.length, animClip.name, animClip.isLooping, animClip.GetInstanceID());
		}
		return GClass1327.Create(1E-06f, string.Empty, false, 0);
	}

	// Token: 0x06006595 RID: 26005 RVA: 0x001BC073 File Offset: 0x001BA273
	public static GClass1327 Create(float duration, string name, bool isLooping, int instanceId)
	{
		return new GClass1327(duration, name, isLooping, instanceId);
	}

	// Token: 0x17000E32 RID: 3634
	// (get) Token: 0x06006596 RID: 26006 RVA: 0x001BC07E File Offset: 0x001BA27E
	public override bool IsLooped
	{
		get
		{
			return this.IsLooping;
		}
	}

	// Token: 0x06006597 RID: 26007 RVA: 0x001BC086 File Offset: 0x001BA286
	public override string ToString()
	{
		return string.Format("{0}, IsLooping: {1}", base.ToString(), this.IsLooping);
	}

	// Token: 0x0400597C RID: 22908
	public readonly bool IsLooping;

	// Token: 0x0400597D RID: 22909
	public readonly int ClipInstanceId;
}
