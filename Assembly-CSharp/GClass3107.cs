using System;
using Newtonsoft.Json;

// Token: 0x020018AD RID: 6317
[GAttribute29]
public class GClass3107
{
	// Token: 0x0600C59F RID: 50591 RVA: 0x001FA8D0 File Offset: 0x001F8AD0
	public void CopyFields(GClass3107 note)
	{
		this.Text = note.Text;
	}

	// Token: 0x04009BC6 RID: 39878
	[NonSerialized]
	public const int TEXT_CHARACTER_LIMIT = 1024;

	// Token: 0x04009BC7 RID: 39879
	[NonSerialized]
	public const int NOTES_LIMIT = 50;

	// Token: 0x04009BC8 RID: 39880
	[JsonProperty("Time")]
	public float Time;

	// Token: 0x04009BC9 RID: 39881
	[JsonProperty("Text")]
	public string Text;
}
