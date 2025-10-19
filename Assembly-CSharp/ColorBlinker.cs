using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000805 RID: 2053
public class ColorBlinker : MonoBehaviour
{
	// Token: 0x06004331 RID: 17201 RVA: 0x001A46BE File Offset: 0x001A28BE
	public void Update()
	{
		this._target.color = Color.Lerp(this.StartColor, this.EndColor, this._curve.Evaluate(Mathf.Repeat(Time.time * this._speed, 1f)));
	}

	// Token: 0x04003702 RID: 14082
	[SerializeField]
	private Image _target;

	// Token: 0x04003703 RID: 14083
	[SerializeField]
	private AnimationCurve _curve;

	// Token: 0x04003704 RID: 14084
	[SerializeField]
	private float _speed;

	// Token: 0x04003705 RID: 14085
	public Color StartColor;

	// Token: 0x04003706 RID: 14086
	public Color EndColor;
}
