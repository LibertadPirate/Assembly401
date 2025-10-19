using System;
using MultiFlare;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020008B9 RID: 2233
[ExecuteInEditMode]
public class SingleFlareController : MonoBehaviour
{
	// Token: 0x0600489F RID: 18591 RVA: 0x0039AAB8 File Offset: 0x00398CB8
	public void OnEnable()
	{
		if (!this._light)
		{
			return;
		}
		if (!GClass1023.Instance.LightStorage.Contains(this._light))
		{
			GClass1023.Instance.AddLight(this._light);
		}
		this._light.SetAlpha(0f);
	}

	// Token: 0x060048A0 RID: 18592 RVA: 0x001A826E File Offset: 0x001A646E
	public void OnDisable()
	{
		if (!this._light)
		{
			return;
		}
		this._light.SetAlpha(0f);
	}

	// Token: 0x060048A1 RID: 18593 RVA: 0x0039AB0C File Offset: 0x00398D0C
	public void Update()
	{
		this.method_0();
		if (this.camera_0 && this._light)
		{
			float target = SingleFlareController.smethod_0(Vector3.Dot(Vector3.Normalize(this.camera_0.transform.position - base.transform.position), base.transform.forward), this._minAngle, 1f);
			float alpha = Mathf.MoveTowards(this._light.Alpha, target, Time.deltaTime * this._changeSpeed);
			this._light.SetAlpha(alpha);
			return;
		}
	}

	// Token: 0x060048A2 RID: 18594 RVA: 0x001A828E File Offset: 0x001A648E
	public static float smethod_0(float value, float inMin, float inMax)
	{
		return (value - inMin) / (inMax - inMin);
	}

	// Token: 0x060048A3 RID: 18595 RVA: 0x001A8297 File Offset: 0x001A6497
	public void method_0()
	{
		if (this.camera_0)
		{
			return;
		}
		this.camera_0 = CameraClass.Instance.Camera;
		if (!this.camera_0)
		{
			this.camera_0 = Camera.main;
		}
	}

	// Token: 0x04003E19 RID: 15897
	private Camera camera_0;

	// Token: 0x04003E1A RID: 15898
	[SerializeField]
	private float _changeSpeed = 2f;

	// Token: 0x04003E1B RID: 15899
	[SerializeField]
	[Range(0f, 1f)]
	private float _minAngle = 0.6f;

	// Token: 0x04003E1C RID: 15900
	[SerializeField]
	[FormerlySerializedAs("Light")]
	private FlareLight _light;
}
