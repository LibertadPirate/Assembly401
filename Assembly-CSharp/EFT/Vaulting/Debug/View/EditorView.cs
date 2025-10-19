using System;
using UnityEngine;

namespace EFT.Vaulting.Debug.View
{
	// Token: 0x0200160D RID: 5645
	public class EditorView : MonoBehaviour
	{
		// Token: 0x17001BBB RID: 7099
		// (get) Token: 0x0600B2A5 RID: 45733 RVA: 0x001EE76B File Offset: 0x001EC96B
		public EditorGridView EditorGridView
		{
			get
			{
				return this.editorGridView_0;
			}
		}

		// Token: 0x17001BBC RID: 7100
		// (get) Token: 0x0600B2A6 RID: 45734 RVA: 0x001EE773 File Offset: 0x001EC973
		public EditorApproximationView EditorApproximationView
		{
			get
			{
				return this.editorApproximationView_0;
			}
		}

		// Token: 0x0600B2A7 RID: 45735 RVA: 0x001EE77B File Offset: 0x001EC97B
		public void OnEnable()
		{
			this.editorGridView_0 = base.gameObject.AddComponent<EditorGridView>();
			this.editorApproximationView_0 = base.gameObject.AddComponent<EditorApproximationView>();
		}

		// Token: 0x0600B2A8 RID: 45736 RVA: 0x001EE79F File Offset: 0x001EC99F
		public void OnDisable()
		{
			UnityEngine.Object.Destroy(this.editorGridView_0);
			UnityEngine.Object.Destroy(this.editorApproximationView_0);
		}

		// Token: 0x04009010 RID: 36880
		private EditorGridView editorGridView_0;

		// Token: 0x04009011 RID: 36881
		private EditorApproximationView editorApproximationView_0;
	}
}
