using System;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001356 RID: 4950
	public class TorsoSkin : AbstractSkin
	{
		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x06009E8D RID: 40589 RVA: 0x001E15C7 File Offset: 0x001DF7C7
		public override SkinnedMeshRenderer SkinnedMeshRenderer
		{
			get
			{
				return this._skin.SkinnedMeshRenderer;
			}
		}

		// Token: 0x06009E8E RID: 40590 RVA: 0x001E15D4 File Offset: 0x001DF7D4
		public void Init(Skeleton skeleton, PlayerBody playerBody)
		{
			this.playerBody_0 = playerBody;
			this._skin.Init(skeleton);
		}

		// Token: 0x06009E8F RID: 40591 RVA: 0x004DD860 File Offset: 0x004DBA60
		public override void ApplySkin()
		{
			this._skin.ApplySkin();
			base.Unsubscribe();
			this._unsubscribe = GClass1641.Combine<Item, Item, Item, Dress, Tuple<Item, Item, Item, Dress>>(this.playerBody_0.SlotViews.GetByKey(EquipmentSlot.ArmorVest).ContainedItem, this.playerBody_0.SlotViews.GetByKey(EquipmentSlot.TacticalVest).ContainedItem, this.playerBody_0.SlotViews.GetByKey(EquipmentSlot.Backpack).ContainedItem, this.playerBody_0.SlotViews.GetByKey(EquipmentSlot.ArmorVest).MainDress, new Func<Item, Item, Item, Dress, Tuple<Item, Item, Item, Dress>>(Tuple.Create<Item, Item, Item, Dress>)).Bind(new Action<Tuple<Item, Item, Item, Dress>>(this.method_0));
		}

		// Token: 0x06009E90 RID: 40592 RVA: 0x001E15E9 File Offset: 0x001DF7E9
		public override void Unskin()
		{
			base.Unsubscribe();
			this._skin.Unskin();
		}

		// Token: 0x06009E92 RID: 40594 RVA: 0x004DD900 File Offset: 0x004DBB00
		[CompilerGenerated]
		public void method_0(Tuple<Item, Item, Item, Dress> tuple)
		{
			Item item = tuple.Item1;
			Item item2 = tuple.Item2;
			Item item3 = tuple.Item3;
			Dress item4 = tuple.Item4;
			VestlikeArmor x = (item4 != null) ? item4.GetComponent<VestlikeArmor>() : null;
			Mesh sharedMesh;
			if (item != null && x == null)
			{
				sharedMesh = this._armor;
			}
			else if ((item == null || !(x != null)) && item2 == null && item3 == null)
			{
				sharedMesh = this._base;
			}
			else
			{
				sharedMesh = this._vest;
			}
			this._skin.SkinnedMeshRenderer.sharedMesh = sharedMesh;
		}

		// Token: 0x040080C9 RID: 32969
		[SerializeField]
		private Skin _skin;

		// Token: 0x040080CA RID: 32970
		[SerializeField]
		private Mesh _base;

		// Token: 0x040080CB RID: 32971
		[SerializeField]
		private Mesh _armor;

		// Token: 0x040080CC RID: 32972
		[SerializeField]
		private Mesh _vest;

		// Token: 0x040080CD RID: 32973
		private PlayerBody playerBody_0;
	}
}
