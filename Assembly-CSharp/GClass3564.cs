using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02001BA6 RID: 7078
public class GClass3564 : GClass3542
{
	// Token: 0x170024A8 RID: 9384
	// (get) Token: 0x0600D6D1 RID: 54993 RVA: 0x0020642A File Offset: 0x0020462A
	// (set) Token: 0x0600D6D2 RID: 54994 RVA: 0x00206432 File Offset: 0x00204632
	public ESubtitlesSource SubtitlesSource { get; set; }

	// Token: 0x170024A9 RID: 9385
	// (get) Token: 0x0600D6D3 RID: 54995 RVA: 0x0020643B File Offset: 0x0020463B
	// (set) Token: 0x0600D6D4 RID: 54996 RVA: 0x00206443 File Offset: 0x00204643
	public IEnumerable<GClass4073> CcData { get; set; }

	// Token: 0x0600D6D5 RID: 54997 RVA: 0x0020644C File Offset: 0x0020464C
	public void Invoke(ESubtitlesSource subtitlesSource, IEnumerable<GClass4073> ccData)
	{
		this.SubtitlesSource = subtitlesSource;
		this.CcData = ccData;
		base.Invoke();
	}

	// Token: 0x0600D6D6 RID: 54998 RVA: 0x00206462 File Offset: 0x00204662
	public override void Reset()
	{
		this.SubtitlesSource = ESubtitlesSource.None;
		this.CcData = null;
	}

	// Token: 0x0400A552 RID: 42322
	[CompilerGenerated]
	[NonSerialized]
	public ESubtitlesSource EsubtitlesSource_0;

	// Token: 0x0400A553 RID: 42323
	[CompilerGenerated]
	[NonSerialized]
	public IEnumerable<GClass4073> Ienumerable_0;
}
