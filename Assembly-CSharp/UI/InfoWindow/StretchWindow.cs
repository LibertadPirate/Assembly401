using System;
using System.Collections.Generic;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace UI.InfoWindow
{
	// Token: 0x020009D3 RID: 2515
	public class StretchWindow : UIElement
	{
		// Token: 0x0600524D RID: 21069 RVA: 0x001AEE18 File Offset: 0x001AD018
		public void OnValidate()
		{
			if (base.transform.GetSiblingIndex() != 0)
			{
				base.transform.SetSiblingIndex(0);
			}
		}

		// Token: 0x0600524E RID: 21070 RVA: 0x003D4188 File Offset: 0x003D2388
		public void Start()
		{
			foreach (KeyValuePair<StretchArea.EStretchAreaType, StretchArea> keyValuePair in this._stretchAreas)
			{
				StretchArea.EStretchAreaType estretchAreaType;
				StretchArea stretchArea;
				keyValuePair.Deconstruct(out estretchAreaType, out stretchArea);
				StretchArea.EStretchAreaType areaType = estretchAreaType;
				StretchArea stretchArea2 = stretchArea;
				stretchArea2.Init(areaType, this._rootTransform, this._stretchableObject, this._maxSize);
				this.UI.AddDisposable(stretchArea2.OnCursorChange.Subscribe(new Action<ECursorType?>(this.method_1)));
				this.UI.AddDisposable(stretchArea2.OnForcedCursorChange.Subscribe(new Action<ECursorType?>(this.method_0)));
			}
		}

		// Token: 0x0600524F RID: 21071 RVA: 0x001AEE33 File Offset: 0x001AD033
		public void OnDestroy()
		{
			this.UI.Dispose();
		}

		// Token: 0x06005250 RID: 21072 RVA: 0x001AEE40 File Offset: 0x001AD040
		public void method_0(ECursorType? cursor)
		{
			this.nullable_0 = cursor;
			this.method_2();
		}

		// Token: 0x06005251 RID: 21073 RVA: 0x001AEE4F File Offset: 0x001AD04F
		public void method_1(ECursorType? cursor)
		{
			this.nullable_1 = cursor;
			this.method_2();
		}

		// Token: 0x06005252 RID: 21074 RVA: 0x003D4244 File Offset: 0x003D2444
		public void method_2()
		{
			GClass3746.SetCursor(this.nullable_0 ?? this.nullable_1.GetValueOrDefault());
		}

		// Token: 0x040048C4 RID: 18628
		[SerializeField]
		private Vector2 _maxSize;

		// Token: 0x040048C5 RID: 18629
		[SerializeField]
		private LayoutElement _stretchableObject;

		// Token: 0x040048C6 RID: 18630
		[SerializeField]
		private RectTransform _rootTransform;

		// Token: 0x040048C7 RID: 18631
		[SerializeField]
		private Dictionary<StretchArea.EStretchAreaType, StretchArea> _stretchAreas;

		// Token: 0x040048C8 RID: 18632
		private ECursorType? nullable_0;

		// Token: 0x040048C9 RID: 18633
		private ECursorType? nullable_1;
	}
}
