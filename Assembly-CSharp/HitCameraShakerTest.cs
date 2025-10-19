using System;
using UnityEngine;

// Token: 0x0200089E RID: 2206
public class HitCameraShakerTest : MonoBehaviour
{
	// Token: 0x060047D0 RID: 18384 RVA: 0x001A7A24 File Offset: 0x001A5C24
	public void Start()
	{
		this.Shaker = base.GetComponent<HitCameraShaker>();
	}

	// Token: 0x060047D1 RID: 18385 RVA: 0x00393B30 File Offset: 0x00391D30
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Keypad7))
		{
			this.Shaker.Hit(new Vector3(-1f, 0f, 1f).normalized, this.Power);
		}
		if (Input.GetKeyDown(KeyCode.Keypad8))
		{
			this.Shaker.Hit(new Vector3(0f, 0f, 1f).normalized, this.Power);
		}
		if (Input.GetKeyDown(KeyCode.Keypad9))
		{
			this.Shaker.Hit(new Vector3(1f, 0f, 1f).normalized, this.Power);
		}
		if (Input.GetKeyDown(KeyCode.Keypad6))
		{
			this.Shaker.Hit(new Vector3(1f, 0f, 0f).normalized, this.Power);
		}
		if (Input.GetKeyDown(KeyCode.Keypad3))
		{
			this.Shaker.Hit(new Vector3(1f, 0f, -1f).normalized, this.Power);
		}
		if (Input.GetKeyDown(KeyCode.Keypad2))
		{
			this.Shaker.Hit(new Vector3(0f, 0f, -1f).normalized, this.Power);
		}
		Input.GetKeyDown(KeyCode.Keypad1);
		if (Input.GetKeyDown(KeyCode.Keypad4))
		{
			this.Shaker.Hit(new Vector3(-1f, 0f, 0f).normalized, this.Power);
		}
		if (Input.GetKeyDown(KeyCode.Keypad5))
		{
			this.Shaker.Hit(new Vector3(0f, 0f, 0f).normalized, this.Power);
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

	// Token: 0x060047D2 RID: 18386 RVA: 0x001A7A32 File Offset: 0x001A5C32
	public void OnGUI()
	{
		GUI.Label(new Rect(10f, 10f, 100f, 30f), "Power " + this.Power.ToString());
	}

	// Token: 0x04003D28 RID: 15656
	public HitCameraShaker Shaker;

	// Token: 0x04003D29 RID: 15657
	public float Power = 5f;
}
