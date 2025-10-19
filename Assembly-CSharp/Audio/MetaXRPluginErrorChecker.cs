using System;
using System.Collections;
using UnityEngine;

namespace Audio
{
	// Token: 0x02000A45 RID: 2629
	public class MetaXRPluginErrorChecker : MonoBehaviour
	{
		// Token: 0x060054DA RID: 21722 RVA: 0x003DB440 File Offset: 0x003D9640
		public void SetActive(bool checkEnabled)
		{
			if (this._isEnabled == checkEnabled)
			{
				return;
			}
			GClass722.Instance.LogInfo(string.Format("ReverbPluginChecker enabled: {0}, check cooldown: {1}", checkEnabled, this.checkCooldown), Array.Empty<object>());
			this.TryStopCoroutine(ref this._checkCoroutine);
			this._isEnabled = checkEnabled;
			if (checkEnabled)
			{
				this._checkCoroutine = base.StartCoroutine(this.CheckVolumeCoroutine());
			}
		}

		// Token: 0x060054DB RID: 21723 RVA: 0x001B0B89 File Offset: 0x001AED89
		public IEnumerator CheckVolumeCoroutine()
		{
			MetaXRPluginErrorChecker.<CheckVolumeCoroutine>d__8 <CheckVolumeCoroutine>d__ = new MetaXRPluginErrorChecker.<CheckVolumeCoroutine>d__8(0);
			<CheckVolumeCoroutine>d__.metaXRPluginErrorChecker_0 = this;
			return <CheckVolumeCoroutine>d__;
		}

		// Token: 0x060054DC RID: 21724 RVA: 0x001B0B98 File Offset: 0x001AED98
		public void ResetPlugin()
		{
			GClass722.Instance.LogWarn("Reverb plugin error, reset plugin...", Array.Empty<object>());
			MetaXRAcousticNativeInterface.Interface.ResetReverb();
			this.UpdateAudioData();
		}

		// Token: 0x060054DD RID: 21725 RVA: 0x001B0BBF File Offset: 0x001AEDBF
		public void UpdateAudioData()
		{
			AudioListener.GetOutputData(this._samples, 0);
			this._currentOutputVolume = (double)GClass2313.GetOutputVolume(this._samples);
		}

		// Token: 0x060054DE RID: 21726 RVA: 0x001B0BDF File Offset: 0x001AEDDF
		public void UpdateTimeDelta()
		{
			this._currentTimeDelta = (double)Mathf.Abs(Time.time - (float)AudioSettings.dspTime);
		}

		// Token: 0x060054DF RID: 21727 RVA: 0x001B0BF9 File Offset: 0x001AEDF9
		public void OnDestroy()
		{
			this.SetActive(false);
		}

		// Token: 0x04004AD1 RID: 19153
		public float checkCooldown = 0.3f;

		// Token: 0x04004AD2 RID: 19154
		private bool _isEnabled;

		// Token: 0x04004AD3 RID: 19155
		private Coroutine _checkCoroutine;

		// Token: 0x04004AD4 RID: 19156
		private float _nextCheckTime;

		// Token: 0x04004AD5 RID: 19157
		private double _currentOutputVolume = -80.0;

		// Token: 0x04004AD6 RID: 19158
		private double _currentTimeDelta;

		// Token: 0x04004AD7 RID: 19159
		private readonly float[] _samples = new float[1024];
	}
}
