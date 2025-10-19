using System;
using UnityEngine;

// Token: 0x02000921 RID: 2337
[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class RainControllerOld : MonoBehaviour
{
	// Token: 0x06004BC7 RID: 19399 RVA: 0x001AA383 File Offset: 0x001A8583
	public void OnTriggerEnter(Collider col)
	{
		this.int_0 = -1;
	}

	// Token: 0x06004BC8 RID: 19400 RVA: 0x001AA38C File Offset: 0x001A858C
	public void OnTriggerExit(Collider col)
	{
		this.int_0 = 1;
	}

	// Token: 0x06004BC9 RID: 19401 RVA: 0x003AEBB4 File Offset: 0x003ACDB4
	public void Update()
	{
		float num = 1f / this._evaluationTime * Time.deltaTime;
		this.float_0 = Mathf.Clamp01(this.float_0 - num * (float)this.int_0);
		float t = this._fadeCurve.Evaluate(this.float_0);
		this._waterAudio.volume = Mathf.Lerp(this._minAudioVolume, this._maxAudioVolume, t);
	}

	// Token: 0x040042A2 RID: 17058
	[SerializeField]
	private AudioSource _waterAudio;

	// Token: 0x040042A3 RID: 17059
	[SerializeField]
	private float _maxAudioVolume = 0.5f;

	// Token: 0x040042A4 RID: 17060
	[SerializeField]
	private float _minAudioVolume;

	// Token: 0x040042A5 RID: 17061
	[SerializeField]
	private AnimationCurve _fadeCurve;

	// Token: 0x040042A6 RID: 17062
	[SerializeField]
	private float _evaluationTime = 2f;

	// Token: 0x040042A7 RID: 17063
	private float float_0;

	// Token: 0x040042A8 RID: 17064
	private int int_0 = 1;
}
