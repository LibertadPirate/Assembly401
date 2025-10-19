using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI.BattleUI.Gestures
{
	// Token: 0x020009E1 RID: 2529
	public class MiddleAlignmentGridTransformSolver : BaseTransformSolver
	{
		// Token: 0x060052AF RID: 21167 RVA: 0x003D5AA8 File Offset: 0x003D3CA8
		public override void SetChild(Transform child)
		{
			Transform parent = this.method_0();
			child.SetParent(parent);
			this.int_0++;
		}

		// Token: 0x060052B0 RID: 21168 RVA: 0x003D5AD4 File Offset: 0x003D3CD4
		public override void CleanUp()
		{
			foreach (Transform obj in this.list_0)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this.list_0.Clear();
			this.int_0 = 0;
		}

		// Token: 0x060052B1 RID: 21169 RVA: 0x003D5B38 File Offset: 0x003D3D38
		public Transform method_0()
		{
			if (this.int_0 < this._maxItemsInRow && this.list_0.Count > 0)
			{
				return this.list_0[this.list_0.Count - 1];
			}
			Transform transform = UnityEngine.Object.Instantiate<Transform>(this._rowTemplate, base.transform);
			transform.gameObject.SetActive(true);
			this.list_0.Add(transform);
			this.int_0 = 0;
			return transform;
		}

		// Token: 0x0400491D RID: 18717
		[SerializeField]
		private Transform _rowTemplate;

		// Token: 0x0400491E RID: 18718
		[SerializeField]
		private int _maxItemsInRow = 4;

		// Token: 0x0400491F RID: 18719
		private readonly List<Transform> list_0 = new List<Transform>();

		// Token: 0x04004920 RID: 18720
		private int int_0;
	}
}
