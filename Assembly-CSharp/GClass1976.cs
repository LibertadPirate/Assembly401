using System;
using EFT;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;

// Token: 0x0200107F RID: 4223
public class GClass1976 : BaseDescriptorClass
{
	// Token: 0x06008451 RID: 33873 RVA: 0x00488144 File Offset: 0x00486344
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		if (player.IsAI)
		{
			if (!TripwireSynchronizableObject.ValidateTripwirePosition(player.Transform.position, this.FromPosition, this.ToPosition, false, true, false))
			{
				return new GClass1522("AI no possible");
			}
		}
		else if (!TripwireSynchronizableObject.ValidateTripwirePosition(player.Transform.position, this.FromPosition, this.ToPosition, true, true, false))
		{
			return new GClass1522("$[HACK] Invalid tripwire position from player " + player.ProfileId + ".");
		}
		GStruct156<Item> gstruct = player.FindItemById(this.TripwireId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		ThrowWeapItemClass throwWeapItemClass = gstruct.Value as ThrowWeapItemClass;
		if (throwWeapItemClass == null)
		{
			return new GClass1522("Wrong tripwire type " + gstruct.Value.GetType().Name);
		}
		PlantingKitsItemClass plantingKit = null;
		if (this.PlantingKitId != null)
		{
			GStruct156<Item> gstruct2 = player.FindItemById(this.PlantingKitId.Value, true, true);
			if (gstruct2.Failed)
			{
				return gstruct2.Error;
			}
			PlantingKitsItemClass plantingKitsItemClass = gstruct2.Value as PlantingKitsItemClass;
			if (plantingKitsItemClass == null)
			{
				return new GClass1522("Wrong type of PlantingKit: " + gstruct2.Value.GetType().Name);
			}
			plantingKit = plantingKitsItemClass;
		}
		else if (!player.IsAI)
		{
			return new GClass1522("PlantingKit is not specified");
		}
		GStruct154<GClass3407> gstruct3 = InteractionsHandlerClass.SimulatePlantTripwire(player.InventoryController, throwWeapItemClass, plantingKit);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		return new GClass3492(base.OperationId, player.InventoryController, gstruct3.Value, this.FromPosition, this.ToPosition, player);
	}

	// Token: 0x06008452 RID: 33874 RVA: 0x00488320 File Offset: 0x00486520
	public override string ToString()
	{
		return string.Format("{0}, TripwireId: {1}, PlantingKitId: {2}, FromPosition: {3}, ToPosition: {4}", new object[]
		{
			base.ToString(),
			this.TripwireId,
			this.PlantingKitId,
			this.FromPosition,
			this.ToPosition
		});
	}

	// Token: 0x04006E8F RID: 28303
	public MongoID TripwireId;

	// Token: 0x04006E90 RID: 28304
	public MongoID? PlantingKitId;

	// Token: 0x04006E91 RID: 28305
	public ClassVector3 FromPosition;

	// Token: 0x04006E92 RID: 28306
	public ClassVector3 ToPosition;
}
