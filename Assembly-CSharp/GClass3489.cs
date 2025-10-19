using System;
using System.Threading.Tasks;
using Comfort.Common;
using Newtonsoft.Json;

// Token: 0x02001B10 RID: 6928
public class GClass3489 : GClass3475<GClass3436>
{
	// Token: 0x0600D27D RID: 53885 RVA: 0x00202F47 File Offset: 0x00201147
	public GClass3489(ushort id, TraderControllerClass controller, GClass3436 editNoteResult) : base(id, controller, editNoteResult)
	{
		this.Int_0 = editNoteResult.Index;
		this.Gclass3107_0 = editNoteResult.Note;
	}

	// Token: 0x0600D27E RID: 53886 RVA: 0x00202F6A File Offset: 0x0020116A
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D27F RID: 53887 RVA: 0x00202F77 File Offset: 0x00201177
	public override BaseDescriptorClass ToDescriptor()
	{
		return new EditNoteDescriptorClass
		{
			Operation = this,
			Index = this.Int_0,
			Note = this.Gclass3107_0
		};
	}

	// Token: 0x0600D280 RID: 53888 RVA: 0x00202F9D File Offset: 0x0020119D
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3489.EditNoteCommand
		{
			Index = this.Int_0,
			Note = this.Gclass3107_0,
			FromOwner = base.method_2(ownerId)
		};
	}

	// Token: 0x0400A2E4 RID: 41700
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A2E5 RID: 41701
	[NonSerialized]
	public GClass3107 Gclass3107_0;

	// Token: 0x02003210 RID: 12816
	[Serializable]
	public class EditNoteCommand : GClass3472
	{
		// Token: 0x04010DA4 RID: 69028
		[JsonProperty("Action")]
		public string Action = "EditNote";

		// Token: 0x04010DA5 RID: 69029
		[JsonProperty("index")]
		public int Index;

		// Token: 0x04010DA6 RID: 69030
		[JsonProperty("note")]
		public GClass3107 Note;
	}
}
