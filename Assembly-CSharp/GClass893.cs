using System;
using UnityEngine;

// Token: 0x02000723 RID: 1827
public class GClass893 : GClass891
{
	// Token: 0x06003C38 RID: 15416 RVA: 0x0019F703 File Offset: 0x0019D903
	public GClass893(AudioClip clip1, AudioClip clip2, float balance, double start, double end) : base(clip1, start, end)
	{
		this.Clip2 = clip2;
		this.Balance = balance;
	}

	// Token: 0x06003C39 RID: 15417 RVA: 0x003619CC File Offset: 0x0035FBCC
	public void PlayOn(SuperSource source)
	{
		source.source1.clip = this.Clip1;
		source.source1.volume = this.Balance * this.Volume;
		source.source2.enabled = true;
		source.source2.clip = this.Clip2;
		source.source2.volume = (1f - this.Balance) * this.Volume;
		source.SetPitch(this.Pitch);
		source.PlayScheduled(this.Start);
	}

	// Token: 0x040031B3 RID: 12723
	public readonly AudioClip Clip2;

	// Token: 0x040031B4 RID: 12724
	public readonly float Balance;
}
