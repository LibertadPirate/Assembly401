using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B0F RID: 6927
public class GClass3488 : GClass3475<GClass3439>
{
	// Token: 0x0600D279 RID: 53881 RVA: 0x00202EFF File Offset: 0x002010FF
	public GClass3488(ushort id, TraderControllerClass controller, GClass3439 editMarkerResult) : base(id, controller, editMarkerResult)
	{
		this.Int_0 = editMarkerResult.X;
		this.Int_1 = editMarkerResult.Y;
		this.MapComponent_0 = editMarkerResult.Map;
		this.MapMarker_0 = editMarkerResult.Marker;
	}

	// Token: 0x0600D27A RID: 53882 RVA: 0x00202F3A File Offset: 0x0020113A
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D27B RID: 53883 RVA: 0x0056CCE4 File Offset: 0x0056AEE4
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1964
		{
			Operation = this,
			MapItemId = this.MapComponent_0.Item.Id,
			X = this.Int_0,
			Y = this.Int_1,
			MapMarker = this.MapMarker_0
		};
	}

	// Token: 0x0600D27C RID: 53884 RVA: 0x0056CD38 File Offset: 0x0056AF38
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3488.EditMapMarkerCommand
		{
			Item = this.MapComponent_0.Item.Id,
			X = this.Int_0,
			Y = this.Int_1,
			MapMarker = this.MapMarker_0,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.MapComponent_0.Item.Parent, this.MapComponent_0.Item.OriginalAddress), ownerId)
		};
	}

	// Token: 0x0400A2E0 RID: 41696
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A2E1 RID: 41697
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400A2E2 RID: 41698
	[NonSerialized]
	public MapComponent MapComponent_0;

	// Token: 0x0400A2E3 RID: 41699
	[NonSerialized]
	public MapMarker MapMarker_0;

	// Token: 0x0200320F RID: 12815
	[Serializable]
	public class EditMapMarkerCommand : GClass3472
	{
		// Token: 0x04010D9F RID: 69023
		[JsonProperty("Action")]
		public string Action = "EditMapMarker";

		// Token: 0x04010DA0 RID: 69024
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010DA1 RID: 69025
		[JsonProperty("X")]
		public int X;

		// Token: 0x04010DA2 RID: 69026
		[JsonProperty("Y")]
		public int Y;

		// Token: 0x04010DA3 RID: 69027
		[JsonProperty("mapMarker")]
		public MapMarker MapMarker;
	}
}
