using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200201D RID: 8221
	public class ItemViewExamineComponent : SerializedMonoBehaviour
	{
		// Token: 0x0600FF17 RID: 65303 RVA: 0x00224B72 File Offset: 0x00222D72
		public void Show(float duration)
		{
			this._progressSlider.maxValue = 1f;
			base.gameObject.SetActive(true);
			this.float_0 = duration;
			this.method_0().HandleExceptions();
		}

		// Token: 0x0600FF18 RID: 65304 RVA: 0x00609AEC File Offset: 0x00607CEC
		public Task method_0()
		{
			ItemViewExamineComponent.Struct1226 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemViewExamineComponent_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemViewExamineComponent.Struct1226>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FF19 RID: 65305 RVA: 0x00609B30 File Offset: 0x00607D30
		public void method_1(float progress)
		{
			int num = Mathf.RoundToInt(progress * 100f);
			this._progressLabel.text = num.ToString();
			this._progressSlider.value = progress;
		}

		// Token: 0x0600FF1A RID: 65306 RVA: 0x00224BA2 File Offset: 0x00222DA2
		public void Destroy()
		{
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x0400C3C1 RID: 50113
		[SerializeField]
		private TextMeshProUGUI _progressLabel;

		// Token: 0x0400C3C2 RID: 50114
		[SerializeField]
		private Slider _progressSlider;

		// Token: 0x0400C3C3 RID: 50115
		private float float_0;

		// Token: 0x0400C3C4 RID: 50116
		private CancellationTokenSource cancellationTokenSource_0;
	}
}
