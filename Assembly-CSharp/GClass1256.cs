using System;
using UnityEngine;

// Token: 0x02000C39 RID: 3129
public class GClass1256
{
	// Token: 0x060060E3 RID: 24803 RVA: 0x001B8AAB File Offset: 0x001B6CAB
	public void Init(Transform character, Transform camera)
	{
		this.Quaternion_0 = character.localRotation;
		this.Quaternion_1 = camera.localRotation;
	}

	// Token: 0x060060E4 RID: 24804 RVA: 0x00404328 File Offset: 0x00402528
	public void LookRotation(Transform character, Transform camera)
	{
		if (this.Bool_0)
		{
			float y = Input.GetAxis("Mouse X") * this.XSensitivity;
			float num = Input.GetAxis("Mouse Y") * this.YSensitivity;
			this.Quaternion_0 *= Quaternion.Euler(0f, y, 0f);
			this.Quaternion_1 *= Quaternion.Euler(-num, 0f, 0f);
			if (this.clampVerticalRotation)
			{
				this.Quaternion_1 = this.method_1(this.Quaternion_1);
			}
			if (this.smooth)
			{
				character.localRotation = Quaternion.Slerp(character.localRotation, this.Quaternion_0, this.smoothTime * Time.deltaTime);
				camera.localRotation = Quaternion.Slerp(camera.localRotation, this.Quaternion_1, this.smoothTime * Time.deltaTime);
			}
			else
			{
				character.localRotation = this.Quaternion_0;
				camera.localRotation = this.Quaternion_1;
			}
		}
		this.UpdateCursorLock();
	}

	// Token: 0x060060E5 RID: 24805 RVA: 0x001B8AC5 File Offset: 0x001B6CC5
	public void SetCursorLock(bool value)
	{
		this.lockCursor = value;
		if (!this.lockCursor)
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}

	// Token: 0x060060E6 RID: 24806 RVA: 0x001B8AE2 File Offset: 0x001B6CE2
	public void UpdateCursorLock()
	{
		if (this.lockCursor)
		{
			this.method_0();
		}
	}

	// Token: 0x060060E7 RID: 24807 RVA: 0x00404430 File Offset: 0x00402630
	public void method_0()
	{
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			this.Bool_0 = false;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			this.Bool_0 = true;
		}
		if (this.Bool_0)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			return;
		}
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	// Token: 0x060060E8 RID: 24808 RVA: 0x00404480 File Offset: 0x00402680
	public Quaternion method_1(Quaternion q)
	{
		q.x /= q.w;
		q.y /= q.w;
		q.z /= q.w;
		q.w = 1f;
		float num = 114.59156f * Mathf.Atan(q.x);
		num = Mathf.Clamp(num, this.MinimumX, this.MaximumX);
		q.x = Mathf.Tan(0.008726646f * num);
		return q;
	}

	// Token: 0x04005580 RID: 21888
	public float XSensitivity = 2f;

	// Token: 0x04005581 RID: 21889
	public float YSensitivity = 2f;

	// Token: 0x04005582 RID: 21890
	public bool clampVerticalRotation = true;

	// Token: 0x04005583 RID: 21891
	public float MinimumX = -90f;

	// Token: 0x04005584 RID: 21892
	public float MaximumX = 90f;

	// Token: 0x04005585 RID: 21893
	public bool smooth;

	// Token: 0x04005586 RID: 21894
	public float smoothTime = 5f;

	// Token: 0x04005587 RID: 21895
	public bool lockCursor = true;

	// Token: 0x04005588 RID: 21896
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x04005589 RID: 21897
	[NonSerialized]
	public Quaternion Quaternion_1;

	// Token: 0x0400558A RID: 21898
	[NonSerialized]
	public bool Bool_0 = true;
}
