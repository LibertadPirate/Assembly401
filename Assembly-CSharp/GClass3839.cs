using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001F74 RID: 8052
public abstract class GClass3839
{
	// Token: 0x0600F861 RID: 63585 RVA: 0x0021F8F7 File Offset: 0x0021DAF7
	public static IDisposable Block(this CanvasGroup canvasGroup, float? alpha = null)
	{
		return new GClass3839.Class3167(canvasGroup, alpha);
	}

	// Token: 0x0600F862 RID: 63586 RVA: 0x005EFFD8 File Offset: 0x005EE1D8
	public static void SoftChange(this CanvasGroup group, bool status, ref Coroutine coroutine, Action callback = null, float speed = 4f)
	{
		GClass3839.Class3168 @class = new GClass3839.Class3168();
		@class.group = group;
		@class.status = status;
		@class.callback = callback;
		if (coroutine == null)
		{
			coroutine = StaticManager.BeginCoroutine(@class.group.smethod_0((float)(@class.status ? 0 : 1), (float)(@class.status ? 1 : 0), @class.status ? speed : (-speed), new Action(@class.method_0)));
			return;
		}
		StaticManager.KillCoroutine(coroutine);
		coroutine = null;
		@class.group.alpha = (float)(@class.status ? 1 : 0);
		Action callback2 = @class.callback;
		if (callback2 == null)
		{
			return;
		}
		callback2();
	}

	// Token: 0x0600F863 RID: 63587 RVA: 0x0021F900 File Offset: 0x0021DB00
	public static IEnumerator smethod_0(this CanvasGroup group, float startingAlpha, float to, float step, Action callback = null)
	{
		GClass3839.Class3169 @class = new GClass3839.Class3169(0);
		@class.group = group;
		@class.startingAlpha = startingAlpha;
		@class.to = to;
		@class.step = step;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x0600F864 RID: 63588 RVA: 0x005F0080 File Offset: 0x005EE280
	public static void ChangeImageAlpha(this Image image, float alpha)
	{
		Color color = image.color;
		color = new Color(color.r, color.g, color.b, alpha);
		image.color = color;
	}

	// Token: 0x0600F865 RID: 63589 RVA: 0x0021F92C File Offset: 0x0021DB2C
	public static IEnumerator Co_ChangeColorTemporary(this Graphic text, float duration, Color from, Color to, Action callback = null)
	{
		GClass3839.Class3170 @class = new GClass3839.Class3170(0);
		@class.text = text;
		@class.duration = duration;
		@class.from = from;
		@class.to = to;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x02003679 RID: 13945
	public class Class3167 : IDisposable
	{
		// Token: 0x06015168 RID: 86376 RVA: 0x0070AFB4 File Offset: 0x007091B4
		public Class3167(CanvasGroup canvasGroup, float? alpha = null)
		{
			this.CanvasGroup_0 = canvasGroup;
			this.Float_0 = this.CanvasGroup_0.alpha;
			this.Bool_0 = this.CanvasGroup_0.blocksRaycasts;
			this.Bool_1 = this.CanvasGroup_0.interactable;
			if (alpha != null)
			{
				this.CanvasGroup_0.alpha = alpha.Value;
			}
			this.CanvasGroup_0.interactable = false;
			this.CanvasGroup_0.blocksRaycasts = false;
		}

		// Token: 0x06015169 RID: 86377 RVA: 0x0070B034 File Offset: 0x00709234
		public void Dispose()
		{
			if (this.CanvasGroup_0 == null)
			{
				return;
			}
			this.CanvasGroup_0.alpha = this.Float_0;
			this.CanvasGroup_0.interactable = this.Bool_1;
			this.CanvasGroup_0.blocksRaycasts = this.Bool_0;
			this.CanvasGroup_0 = null;
		}

		// Token: 0x04011D75 RID: 73077
		[NonSerialized]
		public CanvasGroup CanvasGroup_0;

		// Token: 0x04011D76 RID: 73078
		[NonSerialized]
		public float Float_0;

		// Token: 0x04011D77 RID: 73079
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x04011D78 RID: 73080
		[NonSerialized]
		public bool Bool_1;
	}

	// Token: 0x0200367A RID: 13946
	[CompilerGenerated]
	public class Class3168
	{
		// Token: 0x0601516B RID: 86379 RVA: 0x0025D22A File Offset: 0x0025B42A
		public void method_0()
		{
			this.group.alpha = (float)(this.status ? 1 : 0);
			Action action = this.callback;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04011D79 RID: 73081
		public CanvasGroup group;

		// Token: 0x04011D7A RID: 73082
		public bool status;

		// Token: 0x04011D7B RID: 73083
		public Action callback;
	}
}
