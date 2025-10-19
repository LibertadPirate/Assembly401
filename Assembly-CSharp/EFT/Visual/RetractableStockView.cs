using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200134D RID: 4941
	public class RetractableStockView : MonoBehaviour, GInterface236
	{
		// Token: 0x06009E74 RID: 40564 RVA: 0x004DD574 File Offset: 0x004DB774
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

		// Token: 0x06009E75 RID: 40565 RVA: 0x001E1484 File Offset: 0x001DF684
		public void Deinit()
		{
			if (this.action_0 != null)
			{
				this.action_0();
				this.action_0 = null;
			}
		}

		// Token: 0x06009E77 RID: 40567 RVA: 0x004DD5D4 File Offset: 0x004DB7D4
		[CompilerGenerated]
		public void method_0()
		{
			foreach (RetractableStockView.BonePosition bonePosition in this._bonePositions)
			{
				Transform transform = (bonePosition.Bone == null) ? TransformHelperClass.FindTransformRecursiveWidthFirst(base.transform, bonePosition.BoneName) : bonePosition.Bone;
				if (!(transform == null))
				{
					transform.localPosition = (this.foldableComponent_0.Folded ? bonePosition.RetractedPosition : bonePosition.NormalPosition);
				}
			}
		}

		// Token: 0x040080BA RID: 32954
		[SerializeField]
		private RetractableStockView.BonePosition[] _bonePositions;

		// Token: 0x040080BB RID: 32955
		private FoldableComponent foldableComponent_0;

		// Token: 0x040080BC RID: 32956
		private Action action_0;

		// Token: 0x02002CF7 RID: 11511
		[Serializable]
		public struct BonePosition
		{
			// Token: 0x0400FC47 RID: 64583
			public string BoneName;

			// Token: 0x0400FC48 RID: 64584
			public Transform Bone;

			// Token: 0x0400FC49 RID: 64585
			public Vector3 RetractedPosition;

			// Token: 0x0400FC4A RID: 64586
			public Vector3 NormalPosition;
		}
	}
}
