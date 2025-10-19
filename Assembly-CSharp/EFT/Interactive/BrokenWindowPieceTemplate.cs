using System;
using EFT.Ballistics;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D24 RID: 7460
	public class BrokenWindowPieceTemplate : MonoBehaviour
	{
		// Token: 0x0600E46E RID: 58478 RVA: 0x005A4AE8 File Offset: 0x005A2CE8
		public GStruct438 GetPiece()
		{
			return new GStruct438
			{
				GameObject = base.gameObject,
				Transform = base.transform,
				MeshFilter = this._meshFilter,
				MeshRenderer = this._meshRenderer,
				MeshCollider = this._meshCollider,
				BallisticCollider = this._ballisticCollider,
				ChildTransform = this._child.transform,
				ChildBoxCollider = this._childBoxCollider,
				ChildFragileCollider = this._childFragileGlassCollider
			};
		}

		// Token: 0x0400AC9B RID: 44187
		[SerializeField]
		private MeshFilter _meshFilter;

		// Token: 0x0400AC9C RID: 44188
		[SerializeField]
		private MeshRenderer _meshRenderer;

		// Token: 0x0400AC9D RID: 44189
		[SerializeField]
		private MeshCollider _meshCollider;

		// Token: 0x0400AC9E RID: 44190
		[SerializeField]
		private BallisticCollider _ballisticCollider;

		// Token: 0x0400AC9F RID: 44191
		[SerializeField]
		private GameObject _child;

		// Token: 0x0400ACA0 RID: 44192
		[SerializeField]
		private BoxCollider _childBoxCollider;

		// Token: 0x0400ACA1 RID: 44193
		[SerializeField]
		private BrokenWindowPieceCollider _childFragileGlassCollider;
	}
}
