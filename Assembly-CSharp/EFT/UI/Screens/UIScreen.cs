using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;

namespace EFT.UI.Screens
{
	// Token: 0x02001FC8 RID: 8136
	public abstract class UIScreen : UIInputNode
	{
		// Token: 0x170029DF RID: 10719
		// (get) Token: 0x0600FAD3 RID: 64211 RVA: 0x0022165E File Offset: 0x0021F85E
		public CanvasGroup CanvasGroup
		{
			get
			{
				return this.GetOrAddComponent<CanvasGroup>();
			}
		}

		// Token: 0x0600FAD4 RID: 64212 RVA: 0x00221666 File Offset: 0x0021F866
		public virtual void OnDestroy()
		{
			this.UI.Dispose();
		}

		// Token: 0x0600FAD5 RID: 64213 RVA: 0x005F97B4 File Offset: 0x005F79B4
		public void method_0(CanvasGroup group, Action callback)
		{
			UIScreen.Class3252 @class = new UIScreen.Class3252();
			@class.uiscreen_0 = this;
			@class.callback = callback;
			base.gameObject.SetActive(true);
			group.SoftChange(true, ref this.coroutine_0, new Action(@class.method_0), 4f);
		}

		// Token: 0x0600FAD6 RID: 64214 RVA: 0x005F9800 File Offset: 0x005F7A00
		public void SoftHide(CanvasGroup group, Action callback)
		{
			UIScreen.Class3253 @class = new UIScreen.Class3253();
			@class.uiscreen_0 = this;
			@class.callback = callback;
			group.SoftChange(false, ref this.coroutine_1, new Action(@class.method_0), 4f);
		}

		// Token: 0x0600FAD7 RID: 64215 RVA: 0x005F9840 File Offset: 0x005F7A40
		public override void ShowGameObject(bool instant = false)
		{
			if (instant)
			{
				base.ShowGameObject(true);
				UIScreen.class410_0.LogInfo("Showing screen: {0}", new object[]
				{
					base.gameObject.name
				});
				return;
			}
			this.method_0(this.CanvasGroup, new Action(this.method_1));
		}

		// Token: 0x0600FAD8 RID: 64216 RVA: 0x00221673 File Offset: 0x0021F873
		public override void HideGameObject()
		{
			UIScreen.class410_0.LogInfo("Closing screen: {0}", new object[]
			{
				base.gameObject.name
			});
			base.HideGameObject();
		}

		// Token: 0x0600FAD9 RID: 64217 RVA: 0x0022169E File Offset: 0x0021F89E
		public override void Close()
		{
			if (this.coroutine_0 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			if (this.coroutine_1 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
			}
			base.Close();
		}

		// Token: 0x0600FADA RID: 64218 RVA: 0x002216DA File Offset: 0x0021F8DA
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600FADB RID: 64219 RVA: 0x002216DF File Offset: 0x0021F8DF
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600FADC RID: 64220 RVA: 0x002216E2 File Offset: 0x0021F8E2
		public UIScreen()
		{
		}

		// Token: 0x0600FADE RID: 64222 RVA: 0x002216F6 File Offset: 0x0021F8F6
		[CompilerGenerated]
		public void method_1()
		{
			UIScreen.class410_0.LogInfo("Showing screen: {0}", new object[]
			{
				base.gameObject.name
			});
		}

		// Token: 0x0400C0B6 RID: 49334
		private static readonly UIScreen.Class410 class410_0 = new UIScreen.Class410();

		// Token: 0x0400C0B7 RID: 49335
		private Coroutine coroutine_0;

		// Token: 0x0400C0B8 RID: 49336
		private Coroutine coroutine_1;

		// Token: 0x020036ED RID: 14061
		public class Class410 : LoggerClass
		{
			// Token: 0x0601534A RID: 86858 RVA: 0x0025E5DA File Offset: 0x0025C7DA
			public Class410() : base("screen", LoggerMode.Add, false)
			{
			}
		}

		// Token: 0x020036EE RID: 14062
		[CompilerGenerated]
		public class Class3252
		{
			// Token: 0x0601534C RID: 86860 RVA: 0x0025E5F1 File Offset: 0x0025C7F1
			public void method_0()
			{
				this.uiscreen_0.coroutine_0 = null;
				this.callback();
			}

			// Token: 0x04011EF7 RID: 73463
			public UIScreen uiscreen_0;

			// Token: 0x04011EF8 RID: 73464
			public Action callback;
		}

		// Token: 0x020036EF RID: 14063
		[CompilerGenerated]
		public class Class3253
		{
			// Token: 0x0601534E RID: 86862 RVA: 0x0025E612 File Offset: 0x0025C812
			public void method_0()
			{
				this.uiscreen_0.coroutine_1 = null;
				this.callback();
			}

			// Token: 0x04011EF9 RID: 73465
			public UIScreen uiscreen_0;

			// Token: 0x04011EFA RID: 73466
			public Action callback;
		}
	}
}
