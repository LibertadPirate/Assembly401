using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001345 RID: 4933
	public class FoldableStockView : MonoBehaviour, GInterface236
	{
		// Token: 0x06009E40 RID: 40512 RVA: 0x004DCECC File Offset: 0x004DB0CC
		public void Init(Item item, bool isAnimated)
		{
			if (isAnimated)
			{
				return;
			}
			this.foldableComponent_0 = item.GetItemComponent<FoldableComponent>();
			if (this.foldableComponent_0 == null)
			{
				Debug.LogError("no foldable found on " + base.name);
				return;
			}
			this.action_0 = this.foldableComponent_0.OnChanged.Bind(new Action(this.method_0));
		}

		// Token: 0x06009E41 RID: 40513 RVA: 0x001E118D File Offset: 0x001DF38D
		public void Deinit()
		{
			if (this.action_0 != null)
			{
				this.action_0();
				this.action_0 = null;
			}
		}

		// Token: 0x06009E43 RID: 40515 RVA: 0x004DCF2C File Offset: 0x004DB12C
		[CompilerGenerated]
		public void method_0()
		{
			foreach (FoldableStockView.BonePosition bonePosition in this._bonePositions)
			{
				Transform transform = (bonePosition.Bone == null) ? TransformHelperClass.FindTransformRecursiveWidthFirst(base.transform, bonePosition.BoneName) : bonePosition.Bone;
				if (!(transform == null))
				{
					transform.localRotation = (this.foldableComponent_0.Folded ? bonePosition.FoldedRotation : bonePosition.UnfoldedRotation);
				}
			}
		}

		// Token: 0x0400809C RID: 32924
		[SerializeField]
		private FoldableStockView.BonePosition[] _bonePositions;

		// Token: 0x0400809D RID: 32925
		private FoldableComponent foldableComponent_0;

		// Token: 0x0400809E RID: 32926
		private Action action_0;

		// Token: 0x02002CF5 RID: 11509
		[Serializable]
		public class BonePosition
		{
			// Token: 0x0400FC41 RID: 64577
			public string BoneName;

			// Token: 0x0400FC42 RID: 64578
			public Transform Bone;

			// Token: 0x0400FC43 RID: 64579
			public Quaternion FoldedRotation;

			// Token: 0x0400FC44 RID: 64580
			public Quaternion UnfoldedRotation;
		}
	}
}
