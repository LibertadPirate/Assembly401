using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002021 RID: 8225
	public class EmptyItemView : UIElement, IPointerDownHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x17002A4F RID: 10831
		// (get) Token: 0x0600FF38 RID: 65336 RVA: 0x00224CC9 File Offset: 0x00222EC9
		// (set) Token: 0x0600FF39 RID: 65337 RVA: 0x00224CD1 File Offset: 0x00222ED1
		public bool Interactable
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
				this._highlight.interactable = this.bool_0;
				this._highlight.blocksRaycasts = this.bool_0;
			}
		}

		// Token: 0x0600FF3A RID: 65338 RVA: 0x00224CFC File Offset: 0x00222EFC
		public void Show(GClass3456 itemContext)
		{
			this.gclass3456_0 = itemContext.CreateModdingChild(null);
			this.UI.AddDisposable<GClass3456>(this.gclass3456_0);
		}

		// Token: 0x0600FF3B RID: 65339 RVA: 0x00224D1D File Offset: 0x00222F1D
		public void OnPointerDown(PointerEventData eventData)
		{
			this.gclass3456_0.ToggleSelection();
		}

		// Token: 0x0600FF3C RID: 65340 RVA: 0x00224D2A File Offset: 0x00222F2A
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.gclass3456_0.Highlight(true);
			this._highlight.alpha = 1f;
		}

		// Token: 0x0600FF3D RID: 65341 RVA: 0x00224D48 File Offset: 0x00222F48
		public void OnPointerExit(PointerEventData eventData)
		{
			this.gclass3456_0.Highlight(false);
			this._highlight.alpha = 0.8f;
		}

		// Token: 0x0600FF3E RID: 65342 RVA: 0x00224D66 File Offset: 0x00222F66
		public override void Close()
		{
			base.Close();
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x0400C3DA RID: 50138
		[SerializeField]
		private CanvasGroup _highlight;

		// Token: 0x0400C3DB RID: 50139
		private GClass3456 gclass3456_0;

		// Token: 0x0400C3DC RID: 50140
		private bool bool_0;
	}
}
