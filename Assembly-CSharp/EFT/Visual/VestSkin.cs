using System;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using EFT.InventoryLogic;

namespace EFT.Visual
{
	// Token: 0x02001358 RID: 4952
	public class VestSkin : CustomSkin<VestSkinData>
	{
		// Token: 0x06009E93 RID: 40595 RVA: 0x004DD98C File Offset: 0x004DBB8C
		public void Init(Skeleton skeleton, PlayerBody playerBody)
		{
			VestSkin.Class1855 @class = new VestSkin.Class1855();
			@class.vestSkin_0 = this;
			@class.playerBody = playerBody;
			this.Skin.Init(skeleton);
			base.Unsubscribe();
			this._unsubscribe = @class.playerBody.SlotViews.GetByKey(EquipmentSlot.ArmorVest).ContainedItem.Bind(new Action<Item>(@class.method_0));
		}

		// Token: 0x06009E94 RID: 40596 RVA: 0x001E1604 File Offset: 0x001DF804
		public override void Unskin()
		{
			base.Unsubscribe();
			base.Unskin();
		}

		// Token: 0x02002CFA RID: 11514
		[CompilerGenerated]
		public class Class1855
		{
			// Token: 0x0601325C RID: 78428 RVA: 0x006B5F9C File Offset: 0x006B419C
			public void method_0(Item armor)
			{
				this.vestSkin_0.Skin.SkinnedMeshRenderer.sharedMesh = ((armor != null || this.playerBody.HasIntergratedArmor) ? this.vestSkin_0.Data.Armor : this.vestSkin_0.Data.Body);
			}

			// Token: 0x0400FC53 RID: 64595
			public VestSkin vestSkin_0;

			// Token: 0x0400FC54 RID: 64596
			public PlayerBody playerBody;
		}
	}
}
