using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace EFT.UI
{
	// Token: 0x02001E72 RID: 7794
	[ExecuteAlways]
	public class PrestigeAnimationPlayer : UIElement
	{
		// Token: 0x140003E7 RID: 999
		// (add) Token: 0x0600F087 RID: 61575 RVA: 0x005D3754 File Offset: 0x005D1954
		// (remove) Token: 0x0600F088 RID: 61576 RVA: 0x005D378C File Offset: 0x005D198C
		public event Action OnAnimationComplete;

		// Token: 0x0600F089 RID: 61577 RVA: 0x005D37C4 File Offset: 0x005D19C4
		public void Show(int level)
		{
			PrestigeAnimationPlayer.Class2992 @class = new PrestigeAnimationPlayer.Class2992();
			@class.level = level;
			base.ShowGameObject();
			this._startPosition = this._sourceImage.rectTransform.anchoredPosition;
			this._sourceImage.gameObject.SetActive(false);
			PrestigeAnimationData prestigeAnimationData = this._animationData.FirstOrDefault(new Func<PrestigeAnimationData, bool>(@class.method_0));
			if (prestigeAnimationData == null)
			{
				Debug.LogError(string.Format("Can't find animation data for level {0}", @class.level));
				return;
			}
			if (prestigeAnimationData.AudioClip != null)
			{
				Singleton<GUISounds>.Instance.PlaySound(prestigeAnimationData.AudioClip, false, false, 0.25f);
			}
			if (prestigeAnimationData.VideoClip == null)
			{
				Debug.LogError(string.Format("Can't find video clip for level {0}", @class.level));
				return;
			}
			this._videoPlayer.clip = prestigeAnimationData.VideoClip;
			this.method_0().HandleExceptions();
		}

		// Token: 0x0600F08A RID: 61578 RVA: 0x005D38AC File Offset: 0x005D1AAC
		public Task method_0()
		{
			PrestigeAnimationPlayer.Struct1098 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.prestigeAnimationPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeAnimationPlayer.Struct1098>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F08B RID: 61579 RVA: 0x00219672 File Offset: 0x00217872
		public IEnumerator method_1(Action callback)
		{
			PrestigeAnimationPlayer.Class2995 @class = new PrestigeAnimationPlayer.Class2995(0);
			@class.prestigeAnimationPlayer_0 = this;
			@class.callback = callback;
			return @class;
		}

		// Token: 0x0600F08C RID: 61580 RVA: 0x005D38F0 File Offset: 0x005D1AF0
		public Task method_2()
		{
			PrestigeAnimationPlayer.Struct1099 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.prestigeAnimationPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeAnimationPlayer.Struct1099>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F08D RID: 61581 RVA: 0x005D3934 File Offset: 0x005D1B34
		public override void Close()
		{
			DOTween.Kill(this._hideSequence, false);
			this._sourceImage.rectTransform.anchoredPosition = this._startPosition;
			this._sourceImage.color = Color.white;
			this._videoPlayer.Stop();
			this._videoPlayer.clip = null;
			base.Close();
		}

		// Token: 0x0400B753 RID: 46931
		private const float DEFAULT_VOLUME = 0.25f;

		// Token: 0x0400B754 RID: 46932
		private const float FADE_DURATION = 0.5f;

		// Token: 0x0400B755 RID: 46933
		[SerializeField]
		private VideoPlayer _videoPlayer;

		// Token: 0x0400B756 RID: 46934
		[SerializeField]
		private RawImage _sourceImage;

		// Token: 0x0400B757 RID: 46935
		[SerializeField]
		private PrestigeAnimationData[] _animationData;

		// Token: 0x0400B758 RID: 46936
		private Vector2 _startPosition = Vector2.zero;

		// Token: 0x0400B759 RID: 46937
		private Sequence _hideSequence;

		// Token: 0x02003558 RID: 13656
		[CompilerGenerated]
		public class Class2992
		{
			// Token: 0x06014E6A RID: 85610 RVA: 0x0025AFA9 File Offset: 0x002591A9
			public bool method_0(PrestigeAnimationData data)
			{
				return data.Level == this.level;
			}

			// Token: 0x0401199A RID: 72090
			public int level;
		}

		// Token: 0x02003559 RID: 13657
		[CompilerGenerated]
		public class Class2993
		{
			// Token: 0x06014E6C RID: 85612 RVA: 0x0025AFC1 File Offset: 0x002591C1
			public void method_0()
			{
				this.completionSource.TrySetResult(true);
			}

			// Token: 0x0401199B RID: 72091
			public TaskCompletionSource<bool> completionSource;
		}

		// Token: 0x0200355A RID: 13658
		[CompilerGenerated]
		public class Class2994
		{
			// Token: 0x06014E6E RID: 85614 RVA: 0x0025AFD8 File Offset: 0x002591D8
			public void method_0()
			{
				this.tcs.SetResult(true);
			}

			// Token: 0x0401199C RID: 72092
			public TaskCompletionSource<bool> tcs;
		}
	}
}
