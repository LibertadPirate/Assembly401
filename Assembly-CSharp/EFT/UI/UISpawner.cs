using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F53 RID: 8019
	public class UISpawner<T> : UIElement where T : MonoBehaviour
	{
		// Token: 0x17002978 RID: 10616
		// (get) Token: 0x0600F756 RID: 63318 RVA: 0x005ECF6C File Offset: 0x005EB16C
		public T SpawnedObject
		{
			get
			{
				if (this.gparam_0 != null)
				{
					return this.gparam_0;
				}
				this.SpawnObject();
				this.vmethod_0(this._headerCaption, this._headerFontSize);
				if (this._minWidth >= 0f)
				{
					this.SetMinWidth(this._minWidth);
				}
				this.SetEllipsis(this._useEllipsis);
				return this.gparam_0;
			}
		}

		// Token: 0x0600F757 RID: 63319 RVA: 0x005ECFD8 File Offset: 0x005EB1D8
		public virtual T SpawnObject()
		{
			this.method_1();
			if (this.gparam_0 == null)
			{
				this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_0)));
			}
			if (Application.isPlaying)
			{
				this.gparam_0 = UnityEngine.Object.Instantiate<T>(this._object);
			}
			this.gparam_0.name = base.gameObject.name.Replace("Spawner", string.Empty);
			((RectTransform)this.SpawnedObject.transform).SetRectTransformParent((RectTransform)base.transform);
			return this.SpawnedObject;
		}

		// Token: 0x0600F758 RID: 63320 RVA: 0x0021ECDF File Offset: 0x0021CEDF
		public virtual void vmethod_0(string caption, int size)
		{
		}

		// Token: 0x0600F759 RID: 63321 RVA: 0x0021ECE1 File Offset: 0x0021CEE1
		public virtual void SetMinWidth(float minWidth)
		{
		}

		// Token: 0x0600F75A RID: 63322 RVA: 0x0021ECE3 File Offset: 0x0021CEE3
		public virtual void SetEllipsis(bool useEllipsis)
		{
		}

		// Token: 0x0600F75B RID: 63323 RVA: 0x0021ECE5 File Offset: 0x0021CEE5
		public void method_0()
		{
			if (this.gparam_0 != null && base.gameObject != null)
			{
				this.vmethod_0(this._headerCaption, this._headerFontSize);
			}
		}

		// Token: 0x0600F75C RID: 63324 RVA: 0x005ED08C File Offset: 0x005EB28C
		public void method_1()
		{
			if (!(this == null) && !(base.gameObject == null))
			{
				foreach (object obj in base.transform)
				{
					Transform transform = (Transform)obj;
					if (!(transform == null) && (this._preservedChildren == null || this._preservedChildren.IndexOf(transform) < 0))
					{
						if (Application.isPlaying)
						{
							UnityEngine.Object.Destroy(transform.gameObject);
						}
						else
						{
							UnityEngine.Object.DestroyImmediate(transform.gameObject, true);
						}
					}
				}
				return;
			}
		}

		// Token: 0x0600F75D RID: 63325 RVA: 0x0021ED1A File Offset: 0x0021CF1A
		public void OnDestroy()
		{
			base.Dispose();
		}

		// Token: 0x0400BD6C RID: 48492
		[SerializeField]
		protected T _object;

		// Token: 0x0400BD6D RID: 48493
		[SerializeField]
		protected string _headerCaption;

		// Token: 0x0400BD6E RID: 48494
		[SerializeField]
		protected int _headerFontSize;

		// Token: 0x0400BD6F RID: 48495
		[SerializeField]
		protected List<Transform> _preservedChildren;

		// Token: 0x0400BD70 RID: 48496
		[SerializeField]
		protected float _minWidth = -1f;

		// Token: 0x0400BD71 RID: 48497
		[SerializeField]
		protected bool _useEllipsis;

		// Token: 0x0400BD72 RID: 48498
		private Action action_0;

		// Token: 0x0400BD73 RID: 48499
		private T gparam_0;
	}
}
