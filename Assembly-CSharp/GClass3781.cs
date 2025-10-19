using System;
using System.ComponentModel;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x02001E22 RID: 7714
public class GClass3781 : ItemInfoInteractionsAbstractClass<EPocketMapContextInteractions>
{
	// Token: 0x0600ECCB RID: 60619 RVA: 0x0021682D File Offset: 0x00214A2D
	public GClass3781(MapMarker marker, Vector2 markerPos, Action<Vector2> markerCreate, Action<MapMarker> markerDelete, Action<Vector2, MapMarker> markerEdit) : base(null)
	{
		this.MapMarker_0 = marker;
		this.Vector2_0 = markerPos;
		this.Action_4 = markerCreate;
		this.Action_5 = markerDelete;
		this.Action_6 = markerEdit;
	}

	// Token: 0x0600ECCC RID: 60620 RVA: 0x0021685B File Offset: 0x00214A5B
	public override void ExecuteInteractionInternal(EPocketMapContextInteractions interaction)
	{
		switch (interaction)
		{
		case EPocketMapContextInteractions.MarkerCreate:
			this.method_6();
			return;
		case EPocketMapContextInteractions.MarkerEdit:
			this.method_8();
			return;
		case EPocketMapContextInteractions.MarkerDelete:
			this.method_7();
			return;
		default:
			throw new InvalidEnumArgumentException(interaction.ToString());
		}
	}

	// Token: 0x0600ECCD RID: 60621 RVA: 0x00216896 File Offset: 0x00214A96
	public override bool IsActive(EPocketMapContextInteractions button)
	{
		return true;
	}

	// Token: 0x0600ECCE RID: 60622 RVA: 0x00216899 File Offset: 0x00214A99
	public override IResult IsInteractive(EPocketMapContextInteractions button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x0600ECCF RID: 60623 RVA: 0x002168A0 File Offset: 0x00214AA0
	public void method_6()
	{
		this.Action_4(this.Vector2_0);
	}

	// Token: 0x0600ECD0 RID: 60624 RVA: 0x002168B3 File Offset: 0x00214AB3
	public void method_7()
	{
		this.Action_5(this.MapMarker_0);
	}

	// Token: 0x0600ECD1 RID: 60625 RVA: 0x002168C6 File Offset: 0x00214AC6
	public void method_8()
	{
		this.Action_6(this.Vector2_0, this.MapMarker_0);
	}

	// Token: 0x0400B3DD RID: 46045
	[NonSerialized]
	public MapMarker MapMarker_0;

	// Token: 0x0400B3DE RID: 46046
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x0400B3DF RID: 46047
	[NonSerialized]
	public Action<Vector2> Action_4;

	// Token: 0x0400B3E0 RID: 46048
	[NonSerialized]
	public Action<MapMarker> Action_5;

	// Token: 0x0400B3E1 RID: 46049
	[NonSerialized]
	public Action<Vector2, MapMarker> Action_6;
}
