using System;
using UnityEngine;

// Token: 0x02000099 RID: 153
public interface GInterface0
{
	// Token: 0x0600039E RID: 926
	void Initialize();

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x0600039F RID: 927
	Light LightObject { get; }

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x060003A0 RID: 928
	TOD_CycleParameters Cycle { get; }

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x060003A1 RID: 929
	TOD_Time CurrentTime { get; }

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x060003A2 RID: 930
	TOD_AtmosphereParameters Atmosphere { get; }

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x060003A3 RID: 931
	Vector3 SunDirection { get; }

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x060003A4 RID: 932
	// (set) Token: 0x060003A5 RID: 933
	float UpdateInterval { get; set; }

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x060003A6 RID: 934
	float ForceIndoor { get; }

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x060003A7 RID: 935
	// (set) Token: 0x060003A8 RID: 936
	float SunVisibility { get; set; }

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x060003A9 RID: 937
	// (set) Token: 0x060003AA RID: 938
	float ClearSky { get; set; }

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x060003AB RID: 939
	// (set) Token: 0x060003AC RID: 940
	bool IsDay { get; set; }

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x060003AD RID: 941
	// (set) Token: 0x060003AE RID: 942
	bool IsNight { get; set; }

	// Token: 0x060003AF RID: 943
	Vector3 LightDirectionExtrapolated(float addTime);
}
