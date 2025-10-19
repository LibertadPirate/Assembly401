using System;
using UnityEngine;

// Token: 0x020008F8 RID: 2296
[Serializable]
public class ValuesCoefs
{
	// Token: 0x0400407A RID: 16506
	[Range(0.01f, 10f)]
	public float MainTexColorCoef = 0.2f;

	// Token: 0x0400407B RID: 16507
	[Range(-10f, 10f)]
	public float MinimumTemperatureValue = 0.25f;

	// Token: 0x0400407C RID: 16508
	[Range(-1f, 1f)]
	public float RampShift;
}
