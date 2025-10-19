using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D84 RID: 7556
	public class BattleUIComponentAnimation : MonoBehaviour
	{
		// Token: 0x0600E76E RID: 59246 RVA: 0x005B0744 File Offset: 0x005AE944
		public Task Show(bool autoHide, float delaySeconds = 0f)
		{
			BattleUIComponentAnimation.Struct1001 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.battleUIComponentAnimation_0 = this;
			@struct.autoHide = autoHide;
			@struct.delaySeconds = delaySeconds;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BattleUIComponentAnimation.Struct1001>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E76F RID: 59247 RVA: 0x005B0798 File Offset: 0x005AE998
		public Task Hide(float delaySeconds = 0f)
		{
			BattleUIComponentAnimation.Struct1000 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.battleUIComponentAnimation_0 = this;
			@struct.delaySeconds = delaySeconds;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BattleUIComponentAnimation.Struct1000>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E770 RID: 59248 RVA: 0x00212289 File Offset: 0x00210489
		public void Close()
		{
			this.StopAnimation();
			this._canvasGroup.alpha = 0f;
		}

		// Token: 0x0600E771 RID: 59249 RVA: 0x002122A2 File Offset: 0x002104A2
		public CancellationTokenSource StopAnimation()
		{
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel(false);
			}
			this.cancellationTokenSource_0 = new CancellationTokenSource();
			this._canvasGroup.DOKill(false);
			return this.cancellationTokenSource_0;
		}

		// Token: 0x0400AF43 RID: 44867
		public const float VISIBILITY_DURATION = 3f;

		// Token: 0x0400AF44 RID: 44868
		private const float float_0 = 0.5f;

		// Token: 0x0400AF45 RID: 44869
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400AF46 RID: 44870
		private CancellationTokenSource cancellationTokenSource_0;
	}
}
