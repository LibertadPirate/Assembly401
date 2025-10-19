using System;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001352 RID: 4946
	public class BackpackSkin : CustomSkin<BackpackSkinData>
	{
		// Token: 0x06009E82 RID: 40578 RVA: 0x004DD770 File Offset: 0x004DB970
		public void Init(Skeleton skeleton, PlayerBody playerBody)
		{
			BackpackSkin.Class1854 @class = new BackpackSkin.Class1854();
			@class.playerBody = playerBody;
			@class.backpackSkin_0 = this;
			this.Skin.Init(skeleton);
			base.Unsubscribe();
			this._unsubscribe = GClass1641.Combine<Item, Item, Tuple<Item, Item>>(@class.playerBody.SlotViews.GetByKey(EquipmentSlot.ArmorVest).ContainedItem, @class.playerBody.SlotViews.GetByKey(EquipmentSlot.TacticalVest).ContainedItem, new Func<Item, Item, Tuple<Item, Item>>(Tuple.Create<Item, Item>)).Bind(new Action<Tuple<Item, Item>>(@class.method_0));
		}

		// Token: 0x06009E83 RID: 40579 RVA: 0x001E152F File Offset: 0x001DF72F
		public override void Unskin()
		{
			base.Unsubscribe();
			base.Unskin();
		}

		// Token: 0x02002CF9 RID: 11513
		[CompilerGenerated]
		public class Class1854
		{
			// Token: 0x0601325A RID: 78426 RVA: 0x006B5F00 File Offset: 0x006B4100
			public void method_0(Tuple<Item, Item> tuple)
			{
				bool item = tuple.Item1 != null;
				Item item2 = tuple.Item2;
				bool flag = item || this.playerBody.HasIntergratedArmor;
				bool flag2 = item2 != null;
				Mesh sharedMesh;
				if (flag && flag2)
				{
					sharedMesh = this.backpackSkin_0.Data.ArmorVest;
				}
				else if (flag)
				{
					sharedMesh = this.backpackSkin_0.Data.Armor;
				}
				else if (flag2)
				{
					sharedMesh = this.backpackSkin_0.Data.Vest;
				}
				else
				{
					sharedMesh = this.backpackSkin_0.Data.Body;
				}
				this.backpackSkin_0.Skin.SkinnedMeshRenderer.sharedMesh = sharedMesh;
			}

			// Token: 0x0400FC51 RID: 64593
			public PlayerBody playerBody;

			// Token: 0x0400FC52 RID: 64594
			public BackpackSkin backpackSkin_0;
		}
	}
}
