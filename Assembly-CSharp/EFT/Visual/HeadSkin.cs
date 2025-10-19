using System;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001355 RID: 4949
	public class HeadSkin : CustomSkin<HeadSkinData>
	{
		// Token: 0x06009E89 RID: 40585 RVA: 0x001E1574 File Offset: 0x001DF774
		public void Init(Skeleton skeleton, PlayerBody playerBody)
		{
			this.Skin.Init(skeleton);
			base.Unsubscribe();
			this._unsubscribe = playerBody.SlotViews.GetByKey(EquipmentSlot.FaceCover).ContainedItem.Bind(new Action<Item>(this.method_0));
		}

		// Token: 0x06009E8A RID: 40586 RVA: 0x001E15B1 File Offset: 0x001DF7B1
		public override void Unskin()
		{
			base.Unsubscribe();
			base.Unskin();
		}

		// Token: 0x06009E8C RID: 40588 RVA: 0x004DD7F8 File Offset: 0x004DB9F8
		[CompilerGenerated]
		public void method_0(Item faceCover)
		{
			bool flag = false;
			FaceCoverTemplateClass faceCoverTemplateClass = ((faceCover != null) ? faceCover.Template : null) as FaceCoverTemplateClass;
			if (faceCoverTemplateClass != null)
			{
				flag = !faceCoverTemplateClass.IsHalfMask;
			}
			Mesh mesh = flag ? this.Data.FaceCover : this.Data.Base;
			if (mesh == null)
			{
				return;
			}
			this.Skin.SkinnedMeshRenderer.sharedMesh = mesh;
		}
	}
}
