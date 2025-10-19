using System;
using System.Collections;
using MultiFlare;
using UnityEngine;

// Token: 0x020009B8 RID: 2488
public class GClass1031
{
	// Token: 0x06005161 RID: 20833 RVA: 0x001AE513 File Offset: 0x001AC713
	public GClass1031(MonoBehaviour owner, FlareSettings settings, float initValue)
	{
		this.MonoBehaviour_0 = owner;
		this.FlareSettings_0 = settings;
		if (!initValue.IsZero())
		{
			this.Float_0 = initValue;
			this.FlareSettings_0.SetBlindnessProtectionFactor(initValue);
		}
	}

	// Token: 0x06005162 RID: 20834 RVA: 0x001AE544 File Offset: 0x001AC744
	public void Enable(float value)
	{
		this.method_1();
		this.Float_1 = value;
		this.Coroutine_0 = this.MonoBehaviour_0.StartCoroutine(this.method_0());
	}

	// Token: 0x06005163 RID: 20835 RVA: 0x001AE56A File Offset: 0x001AC76A
	public void Disable()
	{
		this.method_1();
		this.Float_1 = 0f;
		this.Coroutine_0 = this.MonoBehaviour_0.StartCoroutine(this.method_0());
	}

	// Token: 0x06005164 RID: 20836 RVA: 0x001AE594 File Offset: 0x001AC794
	public IEnumerator method_0()
	{
		GClass1031.Class719 @class = new GClass1031.Class719(0);
		@class.gclass1031_0 = this;
		return @class;
	}

	// Token: 0x06005165 RID: 20837 RVA: 0x001AE5A3 File Offset: 0x001AC7A3
	public void method_1()
	{
		if (this.Coroutine_0 != null)
		{
			this.MonoBehaviour_0.StopCoroutine(this.Coroutine_0);
		}
	}

	// Token: 0x040047EF RID: 18415
	[NonSerialized]
	public MonoBehaviour MonoBehaviour_0;

	// Token: 0x040047F0 RID: 18416
	[NonSerialized]
	public FlareSettings FlareSettings_0;

	// Token: 0x040047F1 RID: 18417
	[NonSerialized]
	public float Float_0;

	// Token: 0x040047F2 RID: 18418
	[NonSerialized]
	public float Float_1;

	// Token: 0x040047F3 RID: 18419
	[NonSerialized]
	public Coroutine Coroutine_0;
}
