using System;
using System.Threading.Tasks;
using Comfort.Common;
using Newtonsoft.Json;

// Token: 0x02001AFE RID: 6910
public class GClass3480 : GClass3475<GClass3435>
{
	// Token: 0x0600D23B RID: 53819 RVA: 0x002029FC File Offset: 0x00200BFC
	public GClass3480(ushort id, TraderControllerClass controller, GClass3435 addNoteResult) : base(id, controller, addNoteResult)
	{
		this.Gclass3107_0 = addNoteResult.Note;
	}

	// Token: 0x0600D23C RID: 53820 RVA: 0x00202A13 File Offset: 0x00200C13
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D23D RID: 53821 RVA: 0x00202A20 File Offset: 0x00200C20
	public override BaseDescriptorClass ToDescriptor()
	{
		return new AddNoteDescriptorClass
		{
			Operation = this,
			Note = this.Gclass3107_0
		};
	}

	// Token: 0x0600D23E RID: 53822 RVA: 0x00202A3A File Offset: 0x00200C3A
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3480.AddNoteCommand
		{
			Note = this.Gclass3107_0,
			FromOwner = base.method_2(ownerId)
		};
	}

	// Token: 0x0400A2B6 RID: 41654
	[NonSerialized]
	public GClass3107 Gclass3107_0;

	// Token: 0x02003205 RID: 12805
	[Serializable]
	public class AddNoteCommand : GClass3472
	{
		// Token: 0x04010D84 RID: 68996
		[JsonProperty("Action")]
		public string Action = "AddNote";

		// Token: 0x04010D85 RID: 68997
		[JsonProperty("note")]
		public GClass3107 Note;
	}
}
