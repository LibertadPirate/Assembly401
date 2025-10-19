using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F05 RID: 7941
	public class DynamicScrollElement : UIElement
	{
		// Token: 0x1700290E RID: 10510
		// (get) Token: 0x0600F420 RID: 62496 RVA: 0x0021C411 File Offset: 0x0021A611
		public new RectTransform Transform
		{
			get
			{
				return base.transform as RectTransform;
			}
		}

		// Token: 0x1700290F RID: 10511
		// (get) Token: 0x0600F421 RID: 62497 RVA: 0x0021C41E File Offset: 0x0021A61E
		public float Height
		{
			get
			{
				return 70f;
			}
		}

		// Token: 0x17002910 RID: 10512
		// (get) Token: 0x0600F422 RID: 62498 RVA: 0x0021C425 File Offset: 0x0021A625
		// (set) Token: 0x0600F423 RID: 62499 RVA: 0x0021C42D File Offset: 0x0021A62D
		public int ScrollIndex { get; set; }

		// Token: 0x0600F424 RID: 62500 RVA: 0x0021C436 File Offset: 0x0021A636
		public void Perform(int index)
		{
			this._one.text = index.ToString();
		}

		// Token: 0x0400BB0D RID: 47885
		[SerializeField]
		private CustomTextMeshProUGUI _one;

		// Token: 0x0400BB0E RID: 47886
		[CompilerGenerated]
		private int int_0;
	}
}
