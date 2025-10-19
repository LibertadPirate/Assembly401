using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001AE7 RID: 6887
public abstract class GClass3470
{
	// Token: 0x0600D1E8 RID: 53736 RVA: 0x002026F1 File Offset: 0x002008F1
	public static List<Mod> GetInstalledMods(Weapon weapon)
	{
		List<Mod> result;
		if (weapon != null)
		{
			if ((result = weapon.GetAllItems().OfType<Mod>().ToList<Mod>()) != null)
			{
				return result;
			}
		}
		result = new List<Mod>();
		return result;
	}

	// Token: 0x0600D1E9 RID: 53737 RVA: 0x0056B998 File Offset: 0x00569B98
	public static bool CheckIfAlreadyBuilt(IEnumerable<Item> installedMods, Weapon assemblingWeapon)
	{
		if (assemblingWeapon == null || installedMods == null)
		{
			return false;
		}
		int num = installedMods.Count<Item>();
		List<Mod> list = assemblingWeapon.AllSlots.Select(new Func<Slot, Item>(GClass3470.Class2493.class2493_0.method_0)).OfType<Mod>().ToList<Mod>();
		if (num != list.Count)
		{
			return false;
		}
		return installedMods.Union(list).DistinctBy(new Func<Item, MongoID>(GClass3470.Class2493.class2493_0.method_1)).Count<Item>() == num;
	}

	// Token: 0x0600D1EA RID: 53738 RVA: 0x0056BA28 File Offset: 0x00569C28
	public static Task<bool> Assemble(Weapon itemBody, Weapon buildWeapon, InventoryController inventoryController, IEnumerable<Item> playerItems)
	{
		GClass3470.Struct905 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.itemBody = itemBody;
		@struct.buildWeapon = buildWeapon;
		@struct.inventoryController = inventoryController;
		@struct.playerItems = playerItems;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3470.Struct905>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D1EB RID: 53739 RVA: 0x0056BA84 File Offset: 0x00569C84
	public static GStruct156<IEnumerable<GClass3411>> smethod_0(Weapon itemBody, Weapon buildWeapon, InventoryController inventoryController, IEnumerable<Item> playerItems, bool simulate = true)
	{
		GClass3470.Struct904 @struct;
		@struct.inventoryController = inventoryController;
		Stack<Slot> slots = new Stack<Slot>(buildWeapon.Slots.Concat(buildWeapon.Chambers));
		@struct.modsWithSlots = GClass3470.smethod_3<GClass3470.Class2492>(slots, new Func<Mod, Slot, GClass3470.Class2492>(GClass3470.Class2493.class2493_0.method_2));
		@struct.playerMods = playerItems.OfType<Mod>().Where(new Func<Mod, bool>(GClass3470.Class2493.class2493_0.method_3)).ToList<Mod>();
		SortingTableItemClass sortingTable = @struct.inventoryController.Inventory.SortingTable;
		@struct.sortingTableGrid = sortingTable.Grid;
		List<Mod> list = GClass3470.smethod_3<Mod>(new Stack<Slot>(itemBody.Slots.Concat(itemBody.Chambers)), new Func<Mod, Slot, Mod>(GClass3470.Class2493.class2493_0.method_4));
		@struct.modsToInstall = new List<GClass3470.Class2492>();
		@struct.moveOperations = new List<GClass3411>();
		GStruct156<IEnumerable<GClass3411>> result;
		try
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				GClass3470.Class2495 @class = new GClass3470.Class2495();
				@class.item = list[i];
				GClass3470.Class2492 class2 = @struct.modsWithSlots.FirstOrDefault(new Func<GClass3470.Class2492, bool>(@class.method_0));
				if (class2 != null)
				{
					@struct.modsWithSlots.Remove(class2);
					@struct.modsToInstall.Add(new GClass3470.Class2492(@class.item, class2.SlotId));
				}
				else
				{
					foreach (Slot slot in @class.item.Slots)
					{
						if (slot.ContainedItem != null)
						{
							GClass3393 to = @struct.sortingTableGrid.FindLocationForItem(slot.ContainedItem);
							GClass3470.smethod_5(InteractionsHandlerClass.Move(slot.ContainedItem, to, @struct.inventoryController, false), ref @struct);
						}
					}
					GClass3393 to2 = @struct.sortingTableGrid.FindLocationForItem(@class.item);
					GClass3470.smethod_5(InteractionsHandlerClass.Move(@class.item, to2, @struct.inventoryController, false), ref @struct);
				}
			}
			while (@struct.modsWithSlots.Count > 0)
			{
				GClass3470.Class2496 class3 = new GClass3470.Class2496();
				class3.slot = @struct.modsWithSlots[0];
				@struct.modsWithSlots.RemoveAt(0);
				Mod mod = @struct.playerMods.FirstOrDefault(new Func<Mod, bool>(class3.method_0));
				if (mod != null)
				{
					GClass3470.smethod_4(mod, class3.slot, ref @struct);
				}
			}
			foreach (GStruct154<GClass3411> moveResult in GClass3470.smethod_2(itemBody, @struct.modsToInstall, @struct.inventoryController))
			{
				GClass3470.smethod_5(moveResult, ref @struct);
			}
			StashGridClass[] mainStorage = @struct.inventoryController.MainStorage;
			foreach (Item item in @struct.sortingTableGrid.Items.ToList<Item>())
			{
				GClass3393 to3 = mainStorage.FindLocationForItem(item);
				GClass3470.smethod_5(InteractionsHandlerClass.Move(item, to3, @struct.inventoryController, false), ref @struct);
			}
			goto IL_351;
		}
		catch (GClass3470.Exception4 exception)
		{
			@struct.moveOperations.RollBack<GClass3411>();
			result = exception.Error;
		}
		catch (Exception ex)
		{
			@struct.moveOperations.RollBack<GClass3411>();
			result = new GClass1522(ex.Message);
		}
		return result;
		IL_351:
		if (simulate)
		{
			@struct.moveOperations.RollBack<GClass3411>();
		}
		return @struct.moveOperations;
	}

	// Token: 0x0600D1EC RID: 53740 RVA: 0x0056BE60 File Offset: 0x0056A060
	public static bool smethod_1(Error error)
	{
		if (error == null)
		{
			return true;
		}
		if (!MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			return false;
		}
		InventoryError inventoryError = error as InventoryError;
		string message;
		if (inventoryError == null)
		{
			GClass1522 gclass = error as GClass1522;
			if (gclass == null)
			{
				message = error.ToString();
			}
			else
			{
				message = gclass.Error.Localized(null);
			}
		}
		else
		{
			message = inventoryError.GetLocalizedDescription();
		}
		MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("Critical error", message, null);
		return false;
	}

	// Token: 0x0600D1ED RID: 53741 RVA: 0x00202712 File Offset: 0x00200912
	public static IEnumerable<GStruct154<GClass3411>> smethod_2(Item item, List<GClass3470.Class2492> modsWithSlots, TraderControllerClass itemController)
	{
		GClass3470.Class2498 @class = new GClass3470.Class2498(-2);
		@class.item_1 = item;
		@class.list_1 = modsWithSlots;
		@class.TraderControllerClass_1 = itemController;
		return @class;
	}

	// Token: 0x0600D1EE RID: 53742 RVA: 0x0056BEC0 File Offset: 0x0056A0C0
	public static List<T> smethod_3<T>(Stack<Slot> slots, Func<Mod, Slot, T> selector)
	{
		List<T> list = new List<T>();
		while (slots.Count > 0)
		{
			Slot slot = slots.Pop();
			Mod mod = slot.ContainedItem as Mod;
			if (mod != null)
			{
				list.Add(selector(mod, slot));
				foreach (Slot item in mod.Slots)
				{
					slots.Push(item);
				}
			}
		}
		return list;
	}

	// Token: 0x0600D1EF RID: 53743 RVA: 0x0056BF2C File Offset: 0x0056A12C
	[CompilerGenerated]
	public static void smethod_4(Mod processingItem, GClass3470.Class2492 processingSlot, ref GClass3470.Struct904 struct904_0)
	{
		struct904_0.modsToInstall.Add(new GClass3470.Class2492(processingItem, processingSlot.SlotId));
		struct904_0.playerMods.Remove(processingItem);
		foreach (Slot slot in processingItem.Slots)
		{
			GClass3470.Class2497 @class = new GClass3470.Class2497();
			Item containedItem = slot.ContainedItem;
			@class.innerMod = (containedItem as Mod);
			if (@class.innerMod != null)
			{
				GClass3470.Class2492 class2 = struct904_0.modsWithSlots.FirstOrDefault(new Func<GClass3470.Class2492, bool>(@class.method_0));
				if (class2 == null)
				{
					GClass3393 to = struct904_0.sortingTableGrid.FindLocationForItem(@class.innerMod);
					GClass3470.smethod_5(InteractionsHandlerClass.Move(@class.innerMod, to, struct904_0.inventoryController, false), ref struct904_0);
				}
				else
				{
					struct904_0.modsWithSlots.Remove(class2);
					GClass3470.smethod_4(@class.innerMod, class2, ref struct904_0);
				}
			}
		}
	}

	// Token: 0x0600D1F0 RID: 53744 RVA: 0x00202730 File Offset: 0x00200930
	[CompilerGenerated]
	public static void smethod_5(GStruct154<GClass3411> moveResult, ref GClass3470.Struct904 struct904_0)
	{
		if (moveResult.Failed)
		{
			throw new GClass3470.Exception4(moveResult.Error);
		}
		struct904_0.moveOperations.Add(moveResult.Value);
	}

	// Token: 0x020031F0 RID: 12784
	public class Exception4 : Exception
	{
		// Token: 0x06014333 RID: 82739 RVA: 0x00253A51 File Offset: 0x00251C51
		public Exception4(Error error)
		{
			this.Error = error;
		}

		// Token: 0x04010D29 RID: 68905
		public readonly Error Error;
	}

	// Token: 0x020031F1 RID: 12785
	public class Class2492
	{
		// Token: 0x06014334 RID: 82740 RVA: 0x00253A60 File Offset: 0x00251C60
		public Class2492(Mod mod, string slotId)
		{
			this.Mod = mod;
			this.SlotId = slotId;
		}

		// Token: 0x06014335 RID: 82741 RVA: 0x00253A76 File Offset: 0x00251C76
		public override string ToString()
		{
			return "Mod: " + this.Mod.Name.Localized(null) + ", slotId: " + this.SlotId;
		}

		// Token: 0x04010D2A RID: 68906
		public readonly Mod Mod;

		// Token: 0x04010D2B RID: 68907
		public readonly string SlotId;
	}

	// Token: 0x020031F2 RID: 12786
	[CompilerGenerated]
	[Serializable]
	public class Class2493
	{
		// Token: 0x06014338 RID: 82744 RVA: 0x00253AB2 File Offset: 0x00251CB2
		public Item method_0(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x06014339 RID: 82745 RVA: 0x00253ABA File Offset: 0x00251CBA
		public MongoID method_1(Item x)
		{
			return x.TemplateId;
		}

		// Token: 0x0601433A RID: 82746 RVA: 0x00253AC2 File Offset: 0x00251CC2
		public GClass3470.Class2492 method_2(Mod mod, Slot slot)
		{
			return new GClass3470.Class2492(mod, slot.FullId);
		}

		// Token: 0x0601433B RID: 82747 RVA: 0x00253AD0 File Offset: 0x00251CD0
		public bool method_3(Mod item)
		{
			return item.Parent.Container.ParentItem.IsContainer && item.PinLockState != EItemPinLockState.Locked;
		}

		// Token: 0x0601433C RID: 82748 RVA: 0x00253AF7 File Offset: 0x00251CF7
		public Mod method_4(Mod mod, Slot _)
		{
			return mod;
		}

		// Token: 0x04010D2C RID: 68908
		public static readonly GClass3470.Class2493 class2493_0 = new GClass3470.Class2493();

		// Token: 0x04010D2D RID: 68909
		public static Func<Slot, Item> func_0;

		// Token: 0x04010D2E RID: 68910
		public static Func<Item, MongoID> func_1;

		// Token: 0x04010D2F RID: 68911
		public static Func<Mod, Slot, GClass3470.Class2492> func_2;

		// Token: 0x04010D30 RID: 68912
		public static Func<Mod, bool> func_3;

		// Token: 0x04010D31 RID: 68913
		public static Func<Mod, Slot, Mod> func_4;
	}

	// Token: 0x020031F3 RID: 12787
	[CompilerGenerated]
	public class Class2494
	{
		// Token: 0x0601433E RID: 82750 RVA: 0x00253B02 File Offset: 0x00251D02
		public GStruct156<IEnumerable<GClass3411>> method_0()
		{
			return GClass3470.smethod_0(this.itemBody, this.buildWeapon, this.inventoryController, this.playerItems, true);
		}

		// Token: 0x04010D32 RID: 68914
		public Weapon itemBody;

		// Token: 0x04010D33 RID: 68915
		public Weapon buildWeapon;

		// Token: 0x04010D34 RID: 68916
		public InventoryController inventoryController;

		// Token: 0x04010D35 RID: 68917
		public IEnumerable<Item> playerItems;
	}

	// Token: 0x020031F4 RID: 12788
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct904
	{
		// Token: 0x04010D36 RID: 68918
		public List<GClass3470.Class2492> modsToInstall;

		// Token: 0x04010D37 RID: 68919
		public List<Mod> playerMods;

		// Token: 0x04010D38 RID: 68920
		public List<GClass3470.Class2492> modsWithSlots;

		// Token: 0x04010D39 RID: 68921
		public StashGridClass sortingTableGrid;

		// Token: 0x04010D3A RID: 68922
		public InventoryController inventoryController;

		// Token: 0x04010D3B RID: 68923
		public List<GClass3411> moveOperations;
	}

	// Token: 0x020031F5 RID: 12789
	[CompilerGenerated]
	public class Class2495
	{
		// Token: 0x06014340 RID: 82752 RVA: 0x00253B2A File Offset: 0x00251D2A
		public bool method_0(GClass3470.Class2492 x)
		{
			return x.Mod.TemplateId == this.item.TemplateId;
		}

		// Token: 0x04010D3C RID: 68924
		public Mod item;
	}

	// Token: 0x020031F6 RID: 12790
	[CompilerGenerated]
	public class Class2496
	{
		// Token: 0x06014342 RID: 82754 RVA: 0x00253B4F File Offset: 0x00251D4F
		public bool method_0(Mod playerItem)
		{
			return playerItem.TemplateId == this.slot.Mod.TemplateId;
		}

		// Token: 0x04010D3D RID: 68925
		public GClass3470.Class2492 slot;
	}

	// Token: 0x020031F7 RID: 12791
	[CompilerGenerated]
	public class Class2497
	{
		// Token: 0x06014344 RID: 82756 RVA: 0x00253B74 File Offset: 0x00251D74
		public bool method_0(GClass3470.Class2492 x)
		{
			return x.Mod.TemplateId == this.innerMod.TemplateId;
		}

		// Token: 0x04010D3E RID: 68926
		public Mod innerMod;
	}
}
