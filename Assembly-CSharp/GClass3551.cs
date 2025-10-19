using System;
using EFT;

// Token: 0x02001B90 RID: 7056
public class GClass3551 : GClass3542
{
	// Token: 0x1700248A RID: 9354
	// (get) Token: 0x0600D65F RID: 54879 RVA: 0x00205EAF File Offset: 0x002040AF
	public ESubtitlesSource SubtitlesSource
	{
		get
		{
			return this.EsubtitlesSource_0;
		}
	}

	// Token: 0x0600D660 RID: 54880 RVA: 0x00205EB7 File Offset: 0x002040B7
	public void Invoke(ESubtitlesSource subtitlesSource)
	{
		this.EsubtitlesSource_0 = subtitlesSource;
		base.Invoke();
	}

	// Token: 0x0600D661 RID: 54881 RVA: 0x00205EC6 File Offset: 0x002040C6
	public override void Reset()
	{
		this.EsubtitlesSource_0 = ESubtitlesSource.None;
	}

	// Token: 0x0400A52D RID: 42285
	[NonSerialized]
	public ESubtitlesSource EsubtitlesSource_0;
}
