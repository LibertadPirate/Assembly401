using System;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x020018DE RID: 6366
	public class LockableComponent : GClass3379
	{
		// Token: 0x17001FF9 RID: 8185
		// (get) Token: 0x0600C68D RID: 50829 RVA: 0x001FB100 File Offset: 0x001F9300
		public string[] KeyIds
		{
			get
			{
				return this.Ginterface397_0.KeyIds;
			}
		}

		// Token: 0x0600C68E RID: 50830 RVA: 0x001FB10D File Offset: 0x001F930D
		public LockableComponent(Item item, GInterface397 template) : base(item)
		{
			this.Ginterface397_0 = template;
		}

		// Token: 0x0600C68F RID: 50831 RVA: 0x0054F0E4 File Offset: 0x0054D2E4
		public GStruct153 Apply(Item item, TraderControllerClass itemController, StashGridClass[] grids, bool simulate)
		{
			KeyComponent itemComponent = item.GetItemComponent<KeyComponent>();
			if (itemComponent != null)
			{
				return this.ApplyKey(itemComponent, itemController as InventoryController, false);
			}
			GStruct153 result = default(GStruct153);
			foreach (StashGridClass stashGridClass in grids)
			{
				if (stashGridClass.CanAccept(item))
				{
					GClass3393 gclass = stashGridClass.FindLocationForItem(item);
					if (gclass != null)
					{
						result = InteractionsHandlerClass.Move(item, gclass, itemController, simulate);
						if (result.Succeeded)
						{
							return result;
						}
					}
				}
			}
			return result.Error ?? new GClass1557(item, this.Item);
		}

		// Token: 0x0600C690 RID: 50832 RVA: 0x0054F17C File Offset: 0x0054D37C
		public GStruct154<GClass3427> ApplyKey(KeyComponent key, [CanBeNull] InventoryController inventoryController, bool simulate)
		{
			if (inventoryController != null)
			{
				if (!inventoryController.Examined(key.Item))
				{
					return new GClass1551(key.Item);
				}
				if (!inventoryController.Examined(this.Item))
				{
					return new GClass1552(this.Item);
				}
			}
			if (!this.KeyIds.Contains(key.Template.KeyId))
			{
				return new LockableComponent.GClass1541(this, key);
			}
			if (!simulate)
			{
				this.Locked = !this.Locked;
			}
			return new GClass3427(key, this, this.Locked, inventoryController);
		}

		// Token: 0x04009C30 RID: 39984
		[GAttribute25]
		public bool Locked;

		// Token: 0x04009C31 RID: 39985
		[NonSerialized]
		public GInterface397 Ginterface397_0;

		// Token: 0x020030EC RID: 12524
		public class GClass1541 : InventoryError
		{
			// Token: 0x06013E3A RID: 81466 RVA: 0x0024FF90 File Offset: 0x0024E190
			public GClass1541(LockableComponent lockable, KeyComponent key)
			{
				this.Lockable = lockable;
				this.Key = key;
			}

			// Token: 0x06013E3B RID: 81467 RVA: 0x006DE27C File Offset: 0x006DC47C
			public override string ToString()
			{
				string[] array = new string[6];
				array[0] = "Cannot open  ";
				int num = 1;
				Item item = this.Lockable.Item;
				array[num] = ((item != null) ? item.ToString() : null);
				array[2] = " with incompatible key: ";
				int num2 = 3;
				Item item2 = this.Key.Item;
				array[num2] = ((item2 != null) ? item2.ToString() : null);
				array[4] = ". Compatible keys:\n";
				array[5] = string.Join("\n", this.Lockable.KeyIds.Select(new Func<string, string>(LockableComponent.GClass1541.Class2301.class2301_0.method_0)).ToArray<string>());
				return string.Concat(array);
			}

			// Token: 0x06013E3C RID: 81468 RVA: 0x0024FFA6 File Offset: 0x0024E1A6
			public override string GetLocalizedDescription()
			{
				return "Inventory Errors/Bad key".Localized(null);
			}

			// Token: 0x04010981 RID: 67969
			public readonly LockableComponent Lockable;

			// Token: 0x04010982 RID: 67970
			public readonly KeyComponent Key;

			// Token: 0x02003AA6 RID: 15014
			[CompilerGenerated]
			[Serializable]
			public class Class2301
			{
				// Token: 0x06016169 RID: 90473 RVA: 0x002697F8 File Offset: 0x002679F8
				public string method_0(string x)
				{
					return (x + " Name").Localized(null);
				}

				// Token: 0x04012BBF RID: 76735
				public static readonly LockableComponent.GClass1541.Class2301 class2301_0 = new LockableComponent.GClass1541.Class2301();

				// Token: 0x04012BC0 RID: 76736
				public static Func<string, string> func_0;
			}
		}
	}
}
