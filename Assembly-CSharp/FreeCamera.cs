using System;
using UnityEngine;

// Token: 0x02000945 RID: 2373
public class FreeCamera : MonoBehaviour
{
	// Token: 0x06004CCE RID: 19662 RVA: 0x001AB1E4 File Offset: 0x001A93E4
	public void Awake()
	{
		base.enabled = this.enableInputCapture;
	}

	// Token: 0x06004CCF RID: 19663 RVA: 0x001AB1F2 File Offset: 0x001A93F2
	public void OnValidate()
	{
		if (Application.isPlaying)
		{
			base.enabled = this.enableInputCapture;
		}
	}

	// Token: 0x06004CD0 RID: 19664 RVA: 0x003B3B1C File Offset: 0x003B1D1C
	public void method_0()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this.bool_0 = true;
		this.float_0 = base.transform.eulerAngles.y;
		this.float_1 = base.transform.eulerAngles.x;
	}

	// Token: 0x06004CD1 RID: 19665 RVA: 0x001AB207 File Offset: 0x001A9407
	public void method_1()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		this.bool_0 = false;
	}

	// Token: 0x06004CD2 RID: 19666 RVA: 0x001AB21C File Offset: 0x001A941C
	public void OnApplicationFocus(bool focus)
	{
		if (this.bool_0 && !focus)
		{
			this.method_1();
		}
	}

	// Token: 0x06004CD3 RID: 19667 RVA: 0x003B3B68 File Offset: 0x003B1D68
	public void Update()
	{
		if (!this.bool_0)
		{
			if (!this.holdRightMouseCapture && Input.GetMouseButtonDown(0))
			{
				this.method_0();
			}
			else if (this.holdRightMouseCapture && Input.GetMouseButtonDown(1))
			{
				this.method_0();
			}
		}
		if (!this.bool_0)
		{
			return;
		}
		if (this.bool_0)
		{
			if (!this.holdRightMouseCapture && Input.GetKeyDown(KeyCode.Escape))
			{
				this.method_1();
			}
			else if (this.holdRightMouseCapture && Input.GetMouseButtonUp(1))
			{
				this.method_1();
			}
		}
		float axis = Input.GetAxis("Mouse X");
		float axis2 = Input.GetAxis("Mouse Y");
		this.float_0 = (this.float_0 + this.lookSpeed * axis) % 360f;
		this.float_1 = (this.float_1 - this.lookSpeed * axis2) % 360f;
		base.transform.rotation = Quaternion.AngleAxis(this.float_0, Vector3.up) * Quaternion.AngleAxis(this.float_1, Vector3.right);
		float num = Time.deltaTime * (Input.GetKey(KeyCode.LeftShift) ? this.sprintSpeed : this.moveSpeed);
		float d = num * Input.GetAxis("Vertical");
		float d2 = num * Input.GetAxis("Horizontal");
		float d3 = num * ((Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f));
		base.transform.position += base.transform.forward * d + base.transform.right * d2 + Vector3.up * d3;
	}

	// Token: 0x04004438 RID: 17464
	public bool enableInputCapture = true;

	// Token: 0x04004439 RID: 17465
	public bool holdRightMouseCapture;

	// Token: 0x0400443A RID: 17466
	public float lookSpeed = 5f;

	// Token: 0x0400443B RID: 17467
	public float moveSpeed = 5f;

	// Token: 0x0400443C RID: 17468
	public float sprintSpeed = 50f;

	// Token: 0x0400443D RID: 17469
	private bool bool_0;

	// Token: 0x0400443E RID: 17470
	private float float_0;

	// Token: 0x0400443F RID: 17471
	private float float_1;
}
