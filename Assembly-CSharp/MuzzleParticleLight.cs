using System;
using UnityEngine;

// Token: 0x020008C2 RID: 2242
[ExecuteInEditMode]
[RequireComponent(typeof(Light))]
public class MuzzleParticleLight : MonoBehaviour
{
	// Token: 0x060048D1 RID: 18641 RVA: 0x0039C308 File Offset: 0x0039A508
	public void LateUpdate()
	{
		if (!(this._particleSystem == null) && !(this._light == null))
		{
			this.float_1 = (this._particleSystem.isPlaying ? this._minMaxIntensity.y : this._minMaxIntensity.x);
			this._light.intensity = Mathf.SmoothDamp(this._light.intensity, this.float_1, ref this.float_2, Time.deltaTime * this._time);
			if (Math.Abs(this._light.intensity - this.float_1) < 0.01f)
			{
				this._light.intensity = this.float_1;
			}
			return;
		}
	}

	// Token: 0x04003E66 RID: 15974
	private const float float_0 = 0.01f;

	// Token: 0x04003E67 RID: 15975
	private float float_1;

	// Token: 0x04003E68 RID: 15976
	private float float_2;

	// Token: 0x04003E69 RID: 15977
	[SerializeField]
	private Light _light;

	// Token: 0x04003E6A RID: 15978
	[SerializeField]
	private ParticleSystem _particleSystem;

	// Token: 0x04003E6B RID: 15979
	[SerializeField]
	private Vector2 _minMaxIntensity = Vector2.up;

	// Token: 0x04003E6C RID: 15980
	[SerializeField]
	private float _time = 1f;
}
