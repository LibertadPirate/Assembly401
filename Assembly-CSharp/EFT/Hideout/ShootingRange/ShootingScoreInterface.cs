using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001485 RID: 5253
	public class ShootingScoreInterface : MonoBehaviour
	{
		// Token: 0x0600A840 RID: 43072 RVA: 0x004F8E50 File Offset: 0x004F7050
		public Task StartBeforeTraining(int seconds, CancellationToken cancellationToken)
		{
			ShootingScoreInterface.Struct704 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.shootingScoreInterface_0 = this;
			@struct.seconds = seconds;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ShootingScoreInterface.Struct704>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A841 RID: 43073 RVA: 0x004F8EA4 File Offset: 0x004F70A4
		public Task StartTraining(int seconds, CancellationToken cancellationToken)
		{
			ShootingScoreInterface.Struct706 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.shootingScoreInterface_0 = this;
			@struct.seconds = seconds;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ShootingScoreInterface.Struct706>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A842 RID: 43074 RVA: 0x004F8EF8 File Offset: 0x004F70F8
		public void StartCountdown(float delay, float duration)
		{
			ShootingScoreInterface.Struct705 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.shootingScoreInterface_0 = this;
			@struct.delay = delay;
			@struct.duration = duration;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<ShootingScoreInterface.Struct705>(ref @struct);
		}

		// Token: 0x0600A843 RID: 43075 RVA: 0x001E7EAC File Offset: 0x001E60AC
		public void StopCountdown()
		{
			this._audioSignal.Play();
			this.ResetCountdown();
			this.ShowTraining();
			this.HideTimeLeft();
		}

		// Token: 0x0600A844 RID: 43076 RVA: 0x001E7ECB File Offset: 0x001E60CB
		public void ResetCountdown()
		{
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			this.cancellationTokenSource_0 = new CancellationTokenSource();
		}

		// Token: 0x0600A845 RID: 43077 RVA: 0x001E7EE9 File Offset: 0x001E60E9
		public void ShowBeforeTraining()
		{
			this._beforeTraining.gameObject.SetActive(true);
			this._training.gameObject.SetActive(false);
		}

		// Token: 0x0600A846 RID: 43078 RVA: 0x001E7F0D File Offset: 0x001E610D
		public void ShowTraining()
		{
			this._beforeTraining.gameObject.SetActive(false);
			this._training.gameObject.SetActive(true);
		}

		// Token: 0x0600A847 RID: 43079 RVA: 0x001E7F31 File Offset: 0x001E6131
		public void SetCountdown(int value)
		{
			this._countdownValue.text = this.FormatSeconds(value);
		}

		// Token: 0x0600A848 RID: 43080 RVA: 0x001E7F45 File Offset: 0x001E6145
		public void ShowTimeLeft()
		{
			this._timeLeft.gameObject.SetActive(true);
		}

		// Token: 0x0600A849 RID: 43081 RVA: 0x001E7F58 File Offset: 0x001E6158
		public void HideTimeLeft()
		{
			this._timeLeft.gameObject.SetActive(false);
		}

		// Token: 0x0600A84A RID: 43082 RVA: 0x001E7F6B File Offset: 0x001E616B
		public void SetTimeLeft(int value)
		{
			this._timeLeftValue.text = this.FormatTime(value);
		}

		// Token: 0x0600A84B RID: 43083 RVA: 0x001E7F7F File Offset: 0x001E617F
		public void SetTimeLeftColor(Color value)
		{
			if (this.color_0 == value)
			{
				return;
			}
			this.color_0 = value;
			this._timeLeftValue.color = value;
		}

		// Token: 0x0600A84C RID: 43084 RVA: 0x001E7FA3 File Offset: 0x001E61A3
		public void SetBestScore(int value)
		{
			this._bestScoreValue.text = this.FormatScore(value);
		}

		// Token: 0x0600A84D RID: 43085 RVA: 0x001E7FB7 File Offset: 0x001E61B7
		public void SetCurrentScore(int value)
		{
			this._currentScoreValue.text = this.FormatScore(value);
		}

		// Token: 0x0600A84E RID: 43086 RVA: 0x001E7FCB File Offset: 0x001E61CB
		public string FormatScore(int value)
		{
			return value.ToString("D2");
		}

		// Token: 0x0600A84F RID: 43087 RVA: 0x004F8F40 File Offset: 0x004F7140
		public string FormatTime(int value)
		{
			return TimeSpan.FromSeconds((double)value).ToString("mm\\:ss");
		}

		// Token: 0x0600A850 RID: 43088 RVA: 0x004F8F64 File Offset: 0x004F7164
		public string FormatSeconds(int value)
		{
			return TimeSpan.FromSeconds((double)value).ToString("ss");
		}

		// Token: 0x04008825 RID: 34853
		[SerializeField]
		private GameObject _beforeTraining;

		// Token: 0x04008826 RID: 34854
		[SerializeField]
		private GameObject _training;

		// Token: 0x04008827 RID: 34855
		[SerializeField]
		private TextMeshProUGUI _countdownValue;

		// Token: 0x04008828 RID: 34856
		[SerializeField]
		private Color _defaultCountdownColor = Color.white;

		// Token: 0x04008829 RID: 34857
		[SerializeField]
		private Color _finalCountdownColor = Color.red;

		// Token: 0x0400882A RID: 34858
		[SerializeField]
		private int _finalCountdownSeconds = 10;

		// Token: 0x0400882B RID: 34859
		[SerializeField]
		private GameObject _timeLeft;

		// Token: 0x0400882C RID: 34860
		[SerializeField]
		private TextMeshProUGUI _timeLeftValue;

		// Token: 0x0400882D RID: 34861
		[SerializeField]
		private TextMeshProUGUI _currentScoreValue;

		// Token: 0x0400882E RID: 34862
		[SerializeField]
		private TextMeshProUGUI _bestScoreValue;

		// Token: 0x0400882F RID: 34863
		[SerializeField]
		private AudioSource _audioSignal;

		// Token: 0x04008830 RID: 34864
		private Color color_0;

		// Token: 0x04008831 RID: 34865
		private CancellationTokenSource cancellationTokenSource_0;
	}
}
