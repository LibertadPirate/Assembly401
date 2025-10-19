using System;
using UnityEngine;

// Token: 0x0200074A RID: 1866
[ExecuteAlways]
public class FakeInteriorTODController : MonoBehaviour
{
	// Token: 0x06003E03 RID: 15875 RVA: 0x0036553C File Offset: 0x0036373C
	public void LateUpdate()
	{
		if (!MonoBehaviourSingleton<TOD_Sky>.Instance)
		{
			return;
		}
		float hour = MonoBehaviourSingleton<TOD_Sky>.Instance.Cycle.Hour;
		if (this.method_1(hour) && this.bool_0)
		{
			this.float_2 = 0f;
			this.method_0(this._minMaxEmissionMultiplier.x, false, true);
			return;
		}
		if (!this.method_1(hour) && this.bool_1)
		{
			this.float_2 = 1f;
			this.method_0(this._minMaxEmissionMultiplier.y, true, false);
		}
	}

	// Token: 0x06003E04 RID: 15876 RVA: 0x003655C8 File Offset: 0x003637C8
	public void method_0(float value, bool isDay, bool isNight)
	{
		if (this.float_1 < this._switchDuration)
		{
			this.float_1 += Time.deltaTime;
		}
		float num = Mathf.Lerp(1f, value, this.float_1 / this._switchDuration);
		if (Mathf.Abs(num - value) < 0.001f)
		{
			this.float_1 = 0f;
			num = value;
			this.bool_0 = isDay;
			this.bool_1 = isNight;
			Shader.SetGlobalFloat(FakeInteriorTODController.int_0, this.float_2);
		}
		Shader.SetGlobalFloat(FakeInteriorTODController.int_1, num);
	}

	// Token: 0x06003E05 RID: 15877 RVA: 0x00365654 File Offset: 0x00363854
	public bool method_1(float value)
	{
		return value >= Mathf.Min(this._dayTimeRange.x, this._dayTimeRange.y) && value <= Mathf.Max(this._dayTimeRange.x, this._dayTimeRange.y);
	}

	// Token: 0x04003276 RID: 12918
	private static readonly int int_0 = Shader.PropertyToID("_LayerIndexOffset");

	// Token: 0x04003277 RID: 12919
	private static readonly int int_1 = Shader.PropertyToID("_TODEmissionMultiplier");

	// Token: 0x04003278 RID: 12920
	private const float float_0 = 0.001f;

	// Token: 0x04003279 RID: 12921
	private float float_1;

	// Token: 0x0400327A RID: 12922
	private bool bool_0 = true;

	// Token: 0x0400327B RID: 12923
	private bool bool_1 = true;

	// Token: 0x0400327C RID: 12924
	private float float_2;

	// Token: 0x0400327D RID: 12925
	[SerializeField]
	private Vector2 _minMaxEmissionMultiplier = new Vector2(0f, 3f);

	// Token: 0x0400327E RID: 12926
	[SerializeField]
	[Range(0.01f, 3f)]
	private float _switchDuration = 0.2f;

	// Token: 0x0400327F RID: 12927
	[SerializeField]
	private Vector2 _dayTimeRange = new Vector2(7f, 22f);
}
