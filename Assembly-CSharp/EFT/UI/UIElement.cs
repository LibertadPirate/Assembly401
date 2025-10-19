using System;
using System.Threading;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F4B RID: 8011
	public class UIElement : SerializedMonoBehaviour, GInterface488, GInterface489, IDisposable
	{
		// Token: 0x1700296F RID: 10607
		// (get) Token: 0x0600F722 RID: 63266 RVA: 0x0021EA0D File Offset: 0x0021CC0D
		[CanBeNull]
		public GameObject GameObject
		{
			get
			{
				if (this != null && base.gameObject != null)
				{
					return base.gameObject;
				}
				return null;
			}
		}

		// Token: 0x17002970 RID: 10608
		// (get) Token: 0x0600F723 RID: 63267 RVA: 0x005EC940 File Offset: 0x005EAB40
		public RectTransform RectTransform
		{
			get
			{
				RectTransform result;
				if ((result = this.rectTransform_0) == null)
				{
					result = (this.rectTransform_0 = (RectTransform)base.transform);
				}
				return result;
			}
		}

		// Token: 0x17002971 RID: 10609
		// (get) Token: 0x0600F724 RID: 63268 RVA: 0x0021EA2E File Offset: 0x0021CC2E
		public CancellationToken CancellationToken
		{
			get
			{
				return this.UI.CancellationToken;
			}
		}

		// Token: 0x17002972 RID: 10610
		// (get) Token: 0x0600F725 RID: 63269 RVA: 0x0021EA3B File Offset: 0x0021CC3B
		public virtual Transform Transform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x0600F726 RID: 63270 RVA: 0x0021EA43 File Offset: 0x0021CC43
		public virtual void CorrectPosition(MarginsStruct margins = default(MarginsStruct))
		{
			if (this != null && base.transform != null)
			{
				this.RectTransform.CorrectPositionResolution(margins);
			}
		}

		// Token: 0x0600F727 RID: 63271 RVA: 0x0021EA68 File Offset: 0x0021CC68
		public void AddDisposable(Action action)
		{
			this.UI.AddDisposable(action);
		}

		// Token: 0x0600F728 RID: 63272 RVA: 0x0021EA76 File Offset: 0x0021CC76
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x0600F729 RID: 63273 RVA: 0x0021EA7E File Offset: 0x0021CC7E
		public virtual void Display()
		{
			this.ShowGameObject();
		}

		// Token: 0x0600F72A RID: 63274 RVA: 0x0021EA86 File Offset: 0x0021CC86
		public virtual void Close()
		{
			this.UI.Dispose();
			this.HideGameObject();
		}

		// Token: 0x0600F72B RID: 63275 RVA: 0x0021EA99 File Offset: 0x0021CC99
		public void ShowGameObject()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600F72C RID: 63276 RVA: 0x0021EAA7 File Offset: 0x0021CCA7
		public void HideGameObject()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0400BD54 RID: 48468
		protected readonly AddViewListClass UI = new AddViewListClass();

		// Token: 0x0400BD55 RID: 48469
		[NonSerialized]
		private RectTransform rectTransform_0;
	}
}
