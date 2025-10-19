using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C40 RID: 7232
public class GClass3634 : GClass3632
{
	// Token: 0x170025E6 RID: 9702
	// (get) Token: 0x0600DB55 RID: 56149 RVA: 0x00209189 File Offset: 0x00207389
	// (set) Token: 0x0600DB56 RID: 56150 RVA: 0x00209191 File Offset: 0x00207391
	[JsonProperty("value")]
	public string NoteId { get; set; } = MongoID.Generate(false);

	// Token: 0x170025E7 RID: 9703
	// (get) Token: 0x0600DB57 RID: 56151 RVA: 0x0020919A File Offset: 0x0020739A
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.DiaryNote;
		}
	}

	// Token: 0x0400A783 RID: 42883
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;
}
