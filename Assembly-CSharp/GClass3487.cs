using System;
using System.Threading.Tasks;
using Comfort.Common;
using Newtonsoft.Json;

// Token: 0x02001B0E RID: 6926
public class GClass3487 : GClass3475<GClass3437>
{
	// Token: 0x0600D275 RID: 53877 RVA: 0x00202EA1 File Offset: 0x002010A1
	public GClass3487(ushort id, TraderControllerClass controller, GClass3437 deleteNoteResult) : base(id, controller, deleteNoteResult)
	{
		this.Int_0 = deleteNoteResult.Index;
	}

	// Token: 0x0600D276 RID: 53878 RVA: 0x00202EB8 File Offset: 0x002010B8
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D277 RID: 53879 RVA: 0x00202EC5 File Offset: 0x002010C5
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1963
		{
			Operation = this,
			Index = this.Int_0
		};
	}

	// Token: 0x0600D278 RID: 53880 RVA: 0x00202EDF File Offset: 0x002010DF
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3487.DeleteNoteCommand
		{
			Index = this.Int_0,
			FromOwner = base.method_2(ownerId)
		};
	}

	// Token: 0x0400A2DF RID: 41695
	[NonSerialized]
	public int Int_0;

	// Token: 0x0200320E RID: 12814
	[Serializable]
	public class DeleteNoteCommand : GClass3472
	{
		// Token: 0x04010D9D RID: 69021
		[JsonProperty("Action")]
		public string Action = "DeleteNote";

		// Token: 0x04010D9E RID: 69022
		[JsonProperty("index")]
		public int Index;
	}
}
