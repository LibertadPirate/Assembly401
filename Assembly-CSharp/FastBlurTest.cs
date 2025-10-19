using System;
using UnityEngine;

// Token: 0x0200088E RID: 2190
public class FastBlurTest : MonoBehaviour
{
	// Token: 0x06004735 RID: 18229 RVA: 0x001A70F9 File Offset: 0x001A52F9
	public void Start()
	{
		this.fastBlur_0 = base.GetComponent<FastBlur>();
	}

	// Token: 0x06004736 RID: 18230 RVA: 0x0038E8D0 File Offset: 0x0038CAD0
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.A))
		{
			this.fastBlur_0.Hit(this.Power);
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			this.fastBlur_0.Die();
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			this.fastBlur_0.Reset();
		}
		if (Input.GetKeyDown(KeyCode.KeypadPlus))
		{
			this.Power = Mathf.Min(this.Power + 1f, 10f);
		}
		if (Input.GetKeyDown(KeyCode.KeypadMinus))
		{
			this.Power = Mathf.Max(this.Power - 1f, 1f);
		}
	}

	// Token: 0x06004737 RID: 18231 RVA: 0x001A7107 File Offset: 0x001A5307
	public void OnGUI()
	{
		GUI.Label(new Rect(10f, 10f, 100f, 30f), "Power " + this.Power.ToString());
	}

	// Token: 0x04003BB5 RID: 15285
	public float Power = 5f;

	// Token: 0x04003BB6 RID: 15286
	private FastBlur fastBlur_0;
}
