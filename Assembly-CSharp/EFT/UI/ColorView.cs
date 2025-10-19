using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E2C RID: 7724
	public class ColorView : MonoBehaviour
	{
		// Token: 0x140003D9 RID: 985
		// (add) Token: 0x0600ECF8 RID: 60664 RVA: 0x005C3200 File Offset: 0x005C1400
		// (remove) Token: 0x0600ECF9 RID: 60665 RVA: 0x005C3238 File Offset: 0x005C1438
		public event EventHandler OnSelected
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x1700288A RID: 10378
		// (get) Token: 0x0600ECFA RID: 60666 RVA: 0x00216A79 File Offset: 0x00214C79
		public Color Color
		{
			get
			{
				return this._colorImage.color;
			}
		}

		// Token: 0x0600ECFB RID: 60667 RVA: 0x00216A86 File Offset: 0x00214C86
		public void Show(Color color)
		{
			this._colorImage.color = color;
		}

		// Token: 0x0600ECFC RID: 60668 RVA: 0x00216A94 File Offset: 0x00214C94
		public void SelectionChanged(bool selected)
		{
			this._selectBorder.SetActive(selected);
		}

		// Token: 0x0600ECFD RID: 60669 RVA: 0x00216AA2 File Offset: 0x00214CA2
		public void OnClick()
		{
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, EventArgs.Empty);
			}
		}

		// Token: 0x0400B3EF RID: 46063
		[SerializeField]
		private GameObject _selectBorder;

		// Token: 0x0400B3F0 RID: 46064
		[SerializeField]
		private Image _colorImage;

		// Token: 0x0400B3F1 RID: 46065
		[CompilerGenerated]
		private EventHandler eventHandler_0;
	}
}
