using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001B07 RID: 6919
public class GClass1997 : BaseDescriptorClass
{
	// Token: 0x0600D258 RID: 53848 RVA: 0x0056C784 File Offset: 0x0056A984
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GClass1997.Struct909 @struct;
		@struct.player = player;
		List<Item> list = null;
		Dictionary<Item, ItemAddress> dictionary = null;
		Dictionary<GInterface171, GClass1802> dictionary2 = null;
		Dictionary<Item, ItemAddress> dictionary3 = null;
		foreach (MongoID mongoID in this.RemovedItems.EmptyIfNull<MongoID>())
		{
			Item element;
			if (GClass1997.smethod_1(mongoID, out element, ref @struct))
			{
				list = list.AddElement(element);
			}
		}
		foreach (GClass1921 gclass in this.NewItems.EmptyIfNull<GClass1921>())
		{
			InventoryDescriptorClass inventoryDescriptorClass;
			GClass1950 addressDescriptor;
			gclass.Deconstruct(out inventoryDescriptorClass, out addressDescriptor);
			InventoryDescriptorClass inventoryDescriptorClass2 = inventoryDescriptorClass;
			ItemAddress value;
			if (GClass1997.smethod_0(addressDescriptor, out value))
			{
				GStruct156<Item> gstruct = @struct.player.FindItemById(inventoryDescriptorClass2.Id, false, false);
				if (gstruct.Succeeded)
				{
					List<MongoID> removedItems = this.RemovedItems;
					if (removedItems == null || !removedItems.Contains(inventoryDescriptorClass2.Id))
					{
						Debug.LogError(string.Format("Item already Exists: {0}", gstruct.Value));
						list = list.AddElement(gstruct.Value);
					}
				}
				Item key = inventoryDescriptorClass2.Deserialize(null);
				dictionary3 = dictionary3.AddElement(new KeyValuePair<Item, ItemAddress>(key, value));
			}
		}
		foreach (KeyValuePair<MongoID, GClass1950> keyValuePair in this.MovedItems.EmptyIfNull<KeyValuePair<MongoID, GClass1950>>())
		{
			GClass1950 addressDescriptor;
			MongoID mongoID2;
			keyValuePair.Deconstruct(out mongoID2, out addressDescriptor);
			MongoID mongoID3 = mongoID2;
			ItemAddress value2;
			Item key2;
			if (GClass1997.smethod_0(addressDescriptor, out value2) && GClass1997.smethod_1(mongoID3, out key2, ref @struct))
			{
				dictionary = dictionary.AddElement(new KeyValuePair<Item, ItemAddress>(key2, value2));
			}
		}
		foreach (GClass1924 descriptor in this.ChangedItems.EmptyIfNull<GClass1924>())
		{
			GClass1802 gclass2 = new GClass1802(descriptor);
			Item item;
			if (GClass1997.smethod_1(gclass2.Id, out item, ref @struct))
			{
				GInterface171 ginterface = item as GInterface171;
				if (ginterface != null)
				{
					dictionary2 = dictionary2.AddElement(new KeyValuePair<GInterface171, GClass1802>(ginterface, gclass2));
				}
				else
				{
					Debug.LogError(string.Format("Item does not accept ItemInfo: {0}", item));
				}
			}
		}
		return new GClass3524(base.OperationId, list, dictionary3, dictionary, dictionary2, this.InternalOperationDescriptor, @struct.player);
	}

	// Token: 0x0600D259 RID: 53849 RVA: 0x0056C9F8 File Offset: 0x0056ABF8
	[CompilerGenerated]
	public static bool smethod_0(GClass1950 addressDescriptor, out ItemAddress address)
	{
		GStruct156<ItemAddress> gstruct = Player.ToItemAddress(addressDescriptor);
		address = gstruct.Value;
		if (gstruct.Failed)
		{
			Debug.LogError(string.Format("Address not found: {0}.{1}", addressDescriptor.Container.ParentId, addressDescriptor.Container.ContainerId));
		}
		return gstruct.Succeeded;
	}

	// Token: 0x0600D25A RID: 53850 RVA: 0x0056CA50 File Offset: 0x0056AC50
	[CompilerGenerated]
	public static bool smethod_1(in MongoID itemId, out Item item, ref GClass1997.Struct909 struct909_0)
	{
		GStruct156<Item> gstruct = struct909_0.player.FindItemById(itemId, false, false);
		item = gstruct.Value;
		if (gstruct.Failed)
		{
			Debug.LogError(string.Format("Item not found: {0}", itemId));
		}
		return gstruct.Succeeded;
	}

	// Token: 0x0400A2C9 RID: 41673
	[GAttribute30]
	[CanBeNull]
	public List<GClass1924> ChangedItems;

	// Token: 0x0400A2CA RID: 41674
	[GAttribute30]
	[CanBeNull]
	public List<MongoID> RemovedItems;

	// Token: 0x0400A2CB RID: 41675
	[GAttribute30]
	[CanBeNull]
	public Dictionary<MongoID, GClass1950> MovedItems;

	// Token: 0x0400A2CC RID: 41676
	[GAttribute30]
	[CanBeNull]
	public List<GClass1921> NewItems;

	// Token: 0x0400A2CD RID: 41677
	[GAttribute30]
	[CanBeNull]
	public BaseDescriptorClass InternalOperationDescriptor;

	// Token: 0x0200320A RID: 12810
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct909
	{
		// Token: 0x04010D92 RID: 69010
		public IPlayer player;
	}
}
