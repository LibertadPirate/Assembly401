using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E92 RID: 7826
	public class SplashScreenPanel : UIElement
	{
		// Token: 0x170028F1 RID: 10481
		// (get) Token: 0x0600F168 RID: 61800 RVA: 0x005D794C File Offset: 0x005D5B4C
		public Sprite Sprite_0
		{
			get
			{
				int num = UnityEngine.Random.Range(0, this._sprites.Length - 1);
				return this._sprites[num];
			}
		}

		// Token: 0x0600F169 RID: 61801 RVA: 0x005D7974 File Offset: 0x005D5B74
		public void Awake()
		{
			base.ShowGameObject();
			UnityEngine.Object.DontDestroyOnLoad(this._canvas.gameObject);
			this.dateTime_0 = EFTDateTimeClass.Now;
			Sprite sprite_ = this.Sprite_0;
			foreach (Image image in this._images)
			{
				image.color = Color.white;
				image.sprite = sprite_;
			}
			this._textCanvasGroup.alpha = 0f;
			this._imageCanvasGroup.alpha = 0f;
			base.StartCoroutine(this.method_0(this._textCanvasGroup));
			this.WaitSeconds(0.3f, new Action(this.method_2));
		}

		// Token: 0x0600F16A RID: 61802 RVA: 0x005D7A20 File Offset: 0x005D5C20
		public void Update()
		{
			if ((EFTDateTimeClass.Now - this.dateTime_0).TotalSeconds >= 3.0 && this.bool_0)
			{
				this.bool_0 = false;
				base.StartCoroutine(this.method_1(this._imageCanvasGroup, null));
				this.WaitSeconds(0.3f, new Action(this.method_3));
			}
		}

		// Token: 0x0600F16B RID: 61803 RVA: 0x0021A12B File Offset: 0x0021832B
		public IEnumerator method_0(CanvasGroup canvasGroup)
		{
			SplashScreenPanel.Class3014 @class = new SplashScreenPanel.Class3014(0);
			@class.canvasGroup = canvasGroup;
			return @class;
		}

		// Token: 0x0600F16C RID: 61804 RVA: 0x0021A13A File Offset: 0x0021833A
		public IEnumerator method_1(CanvasGroup canvasGroup, Action callback = null)
		{
			SplashScreenPanel.Class3015 @class = new SplashScreenPanel.Class3015(0);
			@class.canvasGroup = canvasGroup;
			@class.callback = callback;
			return @class;
		}

		// Token: 0x0600F16D RID: 61805 RVA: 0x0021A150 File Offset: 0x00218350
		public void Hide()
		{
			this.bool_0 = true;
		}

		// Token: 0x0600F16E RID: 61806 RVA: 0x0021A159 File Offset: 0x00218359
		public override void Close()
		{
			base.StopAllCoroutines();
			base.Close();
		}

		// Token: 0x0600F170 RID: 61808 RVA: 0x0021A16F File Offset: 0x0021836F
		[CompilerGenerated]
		public void method_2()
		{
			base.StartCoroutine(this.method_0(this._imageCanvasGroup));
		}

		// Token: 0x0600F171 RID: 61809 RVA: 0x0021A184 File Offset: 0x00218384
		[CompilerGenerated]
		public void method_3()
		{
			base.StartCoroutine(this.method_1(this._textCanvasGroup, new Action(this.Close)));
		}

		// Token: 0x0400B818 RID: 47128
		[SerializeField]
		private Canvas _canvas;

		// Token: 0x0400B819 RID: 47129
		[SerializeField]
		private Sprite[] _sprites;

		// Token: 0x0400B81A RID: 47130
		[SerializeField]
		private CanvasGroup _textCanvasGroup;

		// Token: 0x0400B81B RID: 47131
		[SerializeField]
		private CanvasGroup _imageCanvasGroup;

		// Token: 0x0400B81C RID: 47132
		[SerializeField]
		private Image[] _images;

		// Token: 0x0400B81D RID: 47133
		private DateTime dateTime_0;

		// Token: 0x0400B81E RID: 47134
		private bool bool_0;

		// Token: 0x0400B81F RID: 47135
		private const float float_0 = 0.3f;

		// Token: 0x0400B820 RID: 47136
		private const float float_1 = 3f;
	}
}
