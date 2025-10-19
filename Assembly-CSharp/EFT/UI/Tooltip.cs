using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EE2 RID: 7906
	public class Tooltip : UIElement
	{
		// Token: 0x17002903 RID: 10499
		// (get) Token: 0x0600F334 RID: 62260 RVA: 0x0021B7E0 File Offset: 0x002199E0
		// (set) Token: 0x0600F335 RID: 62261 RVA: 0x0021B7E8 File Offset: 0x002199E8
		public bool Displayed { get; set; }

		// Token: 0x0600F336 RID: 62262 RVA: 0x0021B7F1 File Offset: 0x002199F1
		public virtual void Awake()
		{
			if (this._boundsTransform == null)
			{
				this._boundsTransform = this._mainTransform;
			}
		}

		// Token: 0x0600F337 RID: 62263 RVA: 0x0021B80D File Offset: 0x00219A0D
		public virtual void Update()
		{
			this.method_0(Input.mousePosition);
		}

		// Token: 0x0600F338 RID: 62264 RVA: 0x0021B81F File Offset: 0x00219A1F
		public void OnDisable()
		{
			this.Close();
		}

		// Token: 0x0600F339 RID: 62265 RVA: 0x005DED38 File Offset: 0x005DCF38
		public CancellationToken Show(Vector2 offset = default(Vector2), float delay = 0f)
		{
			this.UI.Dispose();
			this.vector2_0 = offset;
			StaticManager.KillCoroutine(this.coroutine_0);
			if (delay > 0f)
			{
				this.coroutine_0 = StaticManager.Instance.WaitSeconds(delay, new Action(this.Display));
			}
			else
			{
				this.Display();
			}
			this.Displayed = true;
			return this.UI.CancellationToken;
		}

		// Token: 0x0600F33A RID: 62266 RVA: 0x0021B827 File Offset: 0x00219A27
		public override void Display()
		{
			base.Display();
			this.method_0(Input.mousePosition);
		}

		// Token: 0x0600F33B RID: 62267 RVA: 0x0021B83F File Offset: 0x00219A3F
		public override void Close()
		{
			base.Close();
			if (this.coroutine_0 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
			}
			this.coroutine_0 = null;
			this.Displayed = false;
		}

		// Token: 0x0600F33C RID: 62268 RVA: 0x0021B868 File Offset: 0x00219A68
		public void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus && this.Displayed)
			{
				this.Close();
			}
		}

		// Token: 0x0600F33D RID: 62269 RVA: 0x005DEDA4 File Offset: 0x005DCFA4
		public void method_0(Vector2 position)
		{
			this._mainTransform.position = position + this.vector2_0.Multiply(this._mainTransform.lossyScale);
			this._mainTransform.CorrectPositionResolution(this._boundsTransform, default(MarginsStruct));
		}

		// Token: 0x0400BA23 RID: 47651
		[SerializeField]
		private RectTransform _mainTransform;

		// Token: 0x0400BA24 RID: 47652
		[SerializeField]
		private RectTransform _boundsTransform;

		// Token: 0x0400BA25 RID: 47653
		private Coroutine coroutine_0;

		// Token: 0x0400BA26 RID: 47654
		private Vector2 vector2_0;

		// Token: 0x0400BA27 RID: 47655
		[CompilerGenerated]
		private bool bool_0;
	}
}
