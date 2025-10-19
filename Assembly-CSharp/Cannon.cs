using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000905 RID: 2309
public class Cannon : MonoBehaviour
{
	// Token: 0x06004AC3 RID: 19139 RVA: 0x003AA97C File Offset: 0x003A8B7C
	public void Start()
	{
		Vector3 eulerAngles = base.transform.eulerAngles;
		this.float_0 = eulerAngles.y;
		this.float_1 = eulerAngles.x;
		this.method_0();
	}

	// Token: 0x06004AC4 RID: 19140 RVA: 0x001A97AE File Offset: 0x001A79AE
	public void Update()
	{
		if (Input.GetKeyUp(KeyCode.Mouse0))
		{
			base.StartCoroutine(this.method_1());
		}
		if (this.Target && Input.GetKey(KeyCode.Mouse1))
		{
			this.method_0();
			return;
		}
	}

	// Token: 0x06004AC5 RID: 19141 RVA: 0x003AA9B4 File Offset: 0x003A8BB4
	public void method_0()
	{
		this.float_0 += (float)((double)Input.GetAxis("Mouse X") * (double)this.XSpeed * 0.0199999995529652);
		this.float_1 -= (float)((double)Input.GetAxis("Mouse Y") * (double)this.YSpeed * 0.0199999995529652);
		this.float_1 = Cannon.smethod_0(this.float_1, this.YMinLimit, this.YMaxLimit);
		Quaternion rotation = Quaternion.Euler(this.float_1, this.float_0, 0f);
		Vector3 position = rotation * new Vector3(0f, 0f, -this.Distance) + this.Target.position;
		base.transform.rotation = rotation;
		base.transform.position = position;
	}

	// Token: 0x06004AC6 RID: 19142 RVA: 0x001A97E9 File Offset: 0x001A79E9
	public static float smethod_0(float angle, float min, float max)
	{
		if ((double)angle < -360.0)
		{
			angle += 360f;
		}
		if ((double)angle > 360.0)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	// Token: 0x06004AC7 RID: 19143 RVA: 0x001A9823 File Offset: 0x001A7A23
	public IEnumerator method_1()
	{
		Ray ray = base.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 100f))
		{
			Rigidbody attachedRigidbody = raycastHit.collider.attachedRigidbody;
			if (attachedRigidbody != null)
			{
				attachedRigidbody.AddForceAtPosition(this.Force * ray.direction, raycastHit.point);
			}
			yield return new WaitForSeconds(0.1f);
			if (raycastHit.collider)
			{
				Component component = raycastHit.collider.GetComponent(typeof(BoxFracture));
				if (component is BoxFracture)
				{
					(component as BoxFracture).Destroy(raycastHit.point, 1f);
				}
			}
		}
		yield break;
	}

	// Token: 0x0400415E RID: 16734
	public float Distance = 16f;

	// Token: 0x0400415F RID: 16735
	public float XSpeed = 250f;

	// Token: 0x04004160 RID: 16736
	public float YSpeed = 120f;

	// Token: 0x04004161 RID: 16737
	public float YMinLimit = -20f;

	// Token: 0x04004162 RID: 16738
	public float YMaxLimit = 80f;

	// Token: 0x04004163 RID: 16739
	[Range(0f, 50000f)]
	public float Force = 10000f;

	// Token: 0x04004164 RID: 16740
	public Transform Target;

	// Token: 0x04004165 RID: 16741
	private float float_0;

	// Token: 0x04004166 RID: 16742
	private float float_1;
}
