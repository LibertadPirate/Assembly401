using System;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class ExtendedFlycam : MonoBehaviour
{
	// Token: 0x0600026A RID: 618 RVA: 0x00176BFB File Offset: 0x00174DFB
	public void Start()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00270EA0 File Offset: 0x0026F0A0
	public void Update()
	{
		if (Cursor.lockState != CursorLockMode.None)
		{
			this.float_0 += Input.GetAxis("Mouse X") * this.cameraSensitivity * Time.deltaTime;
			this.float_1 += Input.GetAxis("Mouse Y") * this.cameraSensitivity * Time.deltaTime;
		}
		this.float_1 = Mathf.Clamp(this.float_1, -90f, 90f);
		Quaternion quaternion = Quaternion.AngleAxis(this.float_0, Vector3.up);
		quaternion *= Quaternion.AngleAxis(this.float_1, Vector3.left);
		base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, quaternion, Time.deltaTime * 5f);
		if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
		{
			if (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
			{
				base.transform.position += base.transform.forward * this.normalMoveSpeed * Input.GetAxis("Vertical") * Time.deltaTime;
				base.transform.position += base.transform.right * this.normalMoveSpeed * Input.GetAxis("Horizontal") * Time.deltaTime;
				if (Input.GetKey(KeyCode.Q))
				{
					base.transform.position += Vector3.up * this.climbSpeed * Time.deltaTime;
				}
				if (Input.GetKey(KeyCode.E))
				{
					base.transform.position -= Vector3.up * this.climbSpeed * Time.deltaTime;
				}
			}
			else
			{
				base.transform.position += base.transform.forward * (this.normalMoveSpeed * this.slowMoveFactor) * Input.GetAxis("Vertical") * Time.deltaTime;
				base.transform.position += base.transform.right * (this.normalMoveSpeed * this.slowMoveFactor) * Input.GetAxis("Horizontal") * Time.deltaTime;
				if (Input.GetKey(KeyCode.Q))
				{
					base.transform.position += Vector3.up * this.climbSpeed * this.slowMoveFactor * Time.deltaTime;
				}
				if (Input.GetKey(KeyCode.E))
				{
					base.transform.position -= Vector3.up * this.climbSpeed * this.slowMoveFactor * Time.deltaTime;
				}
			}
		}
		else
		{
			base.transform.position += base.transform.forward * (this.normalMoveSpeed * this.fastMoveFactor) * Input.GetAxis("Vertical") * Time.deltaTime;
			base.transform.position += base.transform.right * (this.normalMoveSpeed * this.fastMoveFactor) * Input.GetAxis("Horizontal") * Time.deltaTime;
			if (Input.GetKey(KeyCode.Q))
			{
				base.transform.position += Vector3.up * this.climbSpeed * this.fastMoveFactor * Time.deltaTime;
			}
			if (Input.GetKey(KeyCode.E))
			{
				base.transform.position -= Vector3.up * this.climbSpeed * this.fastMoveFactor * Time.deltaTime;
			}
		}
		if (Input.GetKeyDown(KeyCode.End) || Input.GetKeyDown(KeyCode.Escape))
		{
			if (Cursor.lockState == CursorLockMode.None)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				return;
			}
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}

	// Token: 0x04000100 RID: 256
	public float cameraSensitivity = 90f;

	// Token: 0x04000101 RID: 257
	public float climbSpeed = 4f;

	// Token: 0x04000102 RID: 258
	public float normalMoveSpeed = 10f;

	// Token: 0x04000103 RID: 259
	public float slowMoveFactor = 0.25f;

	// Token: 0x04000104 RID: 260
	public float fastMoveFactor = 3f;

	// Token: 0x04000105 RID: 261
	private float float_0;

	// Token: 0x04000106 RID: 262
	private float float_1;
}
