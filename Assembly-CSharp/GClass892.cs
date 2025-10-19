using System;
using UnityEngine;

// Token: 0x02000720 RID: 1824
public class GClass892 : GClass891
{
	// Token: 0x06003C23 RID: 15395 RVA: 0x0019F624 File Offset: 0x0019D824
	public GClass892(AudioClip clip, double start, double end) : base(clip, start, end)
	{
	}

	// Token: 0x06003C24 RID: 15396 RVA: 0x0019F62F File Offset: 0x0019D82F
	public void PlayOn(SimpleSource source)
	{
		source.source1.clip = this.Clip1;
		source.source1.volume = this.Volume;
		source.PlayScheduled(this.Start);
	}
}
