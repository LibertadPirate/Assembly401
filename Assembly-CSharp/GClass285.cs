using System;
using EFT;
using UnityEngine;

// Token: 0x020001A0 RID: 416
public class GClass285 : GClass177<GClass26>
{
	// Token: 0x060009C7 RID: 2503 RVA: 0x0017BF62 File Offset: 0x0017A162
	public GClass285(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x0017BF76 File Offset: 0x0017A176
	public override void Awake()
	{
		this.BifacialTransform_0 = this.BotOwner_0.Transform;
		this.Bool_0 = false;
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x0028E884 File Offset: 0x0028CA84
	public override void UpdateNodeByBrain(GClass26 data)
	{
		PlaceForCheck currentPlaceForCheck = this.BotOwner_0.Memory.CurrentPlaceForCheck;
		if (currentPlaceForCheck == null)
		{
			return;
		}
		Vector3 position = currentPlaceForCheck.Position;
		Vector3 vector = position + this.Vector3_0 - this.BifacialTransform_0.position;
		if (Physics.Raycast(this.BifacialTransform_0.position, vector, vector.magnitude, LayerMaskClass.HighPolyWithTerrainMask))
		{
			if (!this.Bool_0)
			{
				this.BotOwner_0.GoToPoint(position, true, -1f, false, true, true, false, false);
				this.Bool_0 = true;
			}
			return;
		}
		if (Vector3.Dot(this.BotOwner_0.GetPlayer.LookDirection, vector) > 0.8f)
		{
			this.BotOwner_0.BotsGroup.PlacesForCheck.Remove(currentPlaceForCheck);
			this.Bool_0 = false;
			return;
		}
		this.BotOwner_0.Steering.LookToPoint(position + this.Vector3_0);
	}

	// Token: 0x0400082C RID: 2092
	[NonSerialized]
	public BifacialTransform BifacialTransform_0;

	// Token: 0x0400082D RID: 2093
	[NonSerialized]
	public Vector3 Vector3_0 = Vector3.up;

	// Token: 0x0400082E RID: 2094
	[NonSerialized]
	public bool Bool_0;
}
