using System;
using EFT.Hideout;
using UnityEngine;

// Token: 0x02001468 RID: 5224
public class GClass2457 : GInterface260, IDisposable
{
	// Token: 0x0600A756 RID: 42838 RVA: 0x001E728B File Offset: 0x001E548B
	public GClass2457(FreeSpaceCameraMoveSettings moveSettings, Transform cameraParent, Transform virtualCamera)
	{
		this.FreeSpaceCameraMoveSettings_0 = moveSettings;
		this.Transform_0 = cameraParent;
		virtualCamera.localPosition = this.FreeSpaceCameraMoveSettings_0.DefaultVirtualCameraLocalPosition;
		virtualCamera.localEulerAngles = this.FreeSpaceCameraMoveSettings_0.DefaultVirtualCameraLocalRotation;
	}

	// Token: 0x0600A757 RID: 42839 RVA: 0x001E72C3 File Offset: 0x001E54C3
	public void Move(Vector3 direction)
	{
		this.method_0(direction, this.FreeSpaceCameraMoveSettings_0.MoveSpeed);
	}

	// Token: 0x0600A758 RID: 42840 RVA: 0x004F6238 File Offset: 0x004F4438
	public void method_0(Vector3 direction, float speed)
	{
		float z = direction.z;
		Vector3 translation = new Vector3(direction.x, 0f, z) * speed * Time.deltaTime;
		this.Transform_0.Translate(translation);
		this.method_2(this.Transform_0.localPosition);
	}

	// Token: 0x0600A759 RID: 42841 RVA: 0x004F628C File Offset: 0x004F448C
	public void MoveAccordingMousePosition()
	{
		float x = Input.mousePosition.x;
		float y = Input.mousePosition.y;
		int width = Screen.width;
		int height = Screen.height;
		float num = (float)height - this.FreeSpaceCameraMoveSettings_0.ScreenEdgeDelta;
		float num2 = (float)width - this.FreeSpaceCameraMoveSettings_0.ScreenEdgeDelta;
		if (x < 0f || x > (float)width || y < 0f || y > (float)height)
		{
			return;
		}
		if (x >= num2)
		{
			float position = Math.Abs(x - num2);
			float speed = this.method_1(position);
			Vector3 direction = new Vector3(1f, 0f, 0f);
			this.method_0(direction, speed);
		}
		else if (x <= this.FreeSpaceCameraMoveSettings_0.ScreenEdgeDelta)
		{
			float position2 = Math.Abs(this.FreeSpaceCameraMoveSettings_0.ScreenEdgeDelta - x);
			float speed2 = this.method_1(position2);
			Vector3 direction2 = new Vector3(-1f, 0f, 0f);
			this.method_0(direction2, speed2);
		}
		if (y >= num)
		{
			float position3 = Math.Abs(y - num);
			float speed3 = this.method_1(position3);
			Vector3 direction3 = new Vector3(0f, 0f, 1f);
			this.method_0(direction3, speed3);
			return;
		}
		if (y <= this.FreeSpaceCameraMoveSettings_0.ScreenEdgeDelta)
		{
			float position4 = Math.Abs(this.FreeSpaceCameraMoveSettings_0.ScreenEdgeDelta - y);
			float speed4 = this.method_1(position4);
			Vector3 direction4 = new Vector3(0f, 0f, -1f);
			this.method_0(direction4, speed4);
		}
	}

	// Token: 0x0600A75A RID: 42842 RVA: 0x001E72D7 File Offset: 0x001E54D7
	public float method_1(float position)
	{
		return position * (this.FreeSpaceCameraMoveSettings_0.MoveSpeed / this.FreeSpaceCameraMoveSettings_0.ScreenEdgeDelta);
	}

	// Token: 0x0600A75B RID: 42843 RVA: 0x004F6414 File Offset: 0x004F4614
	public void SetPosition(object position)
	{
		if (position is Vector3)
		{
			Vector3 localPosition = (Vector3)position;
			this.Transform_0.localPosition = localPosition;
		}
	}

	// Token: 0x0600A75C RID: 42844 RVA: 0x004F643C File Offset: 0x004F463C
	public void Rotate()
	{
		float num;
		float d;
		if (Input.GetKey(KeyCode.Mouse2))
		{
			num = Input.GetAxis("Mouse X");
			d = this.FreeSpaceCameraMoveSettings_0.MouseRotationSpeed;
		}
		else
		{
			num = (float)(Input.GetKey(KeyCode.Q) ? -1 : (Input.GetKey(KeyCode.E) ? 1 : 0));
			d = this.FreeSpaceCameraMoveSettings_0.AutoRotationSpeed;
		}
		if (num == 0f)
		{
			return;
		}
		this.Transform_0.Rotate(Vector3.up * num * d * Time.deltaTime);
	}

	// Token: 0x0600A75D RID: 42845 RVA: 0x004F64C4 File Offset: 0x004F46C4
	public Vector3 method_2(Vector3 newPosition)
	{
		ValueTuple<float, float> xcameraBorder = this.FreeSpaceCameraMoveSettings_0.GetXCameraBorder();
		float item = xcameraBorder.Item1;
		float item2 = xcameraBorder.Item2;
		ValueTuple<float, float> zcameraBorder = this.FreeSpaceCameraMoveSettings_0.GetZCameraBorder();
		float item3 = zcameraBorder.Item1;
		float item4 = zcameraBorder.Item2;
		newPosition.Set(Mathf.Clamp(newPosition.x, item, item2), newPosition.y, Mathf.Clamp(newPosition.z, item3, item4));
		this.Transform_0.localPosition = newPosition;
		return newPosition;
	}

	// Token: 0x0600A75E RID: 42846 RVA: 0x001E72F2 File Offset: 0x001E54F2
	public void Dispose()
	{
		this.Transform_0 = null;
	}

	// Token: 0x04008746 RID: 34630
	[NonSerialized]
	public FreeSpaceCameraMoveSettings FreeSpaceCameraMoveSettings_0;

	// Token: 0x04008747 RID: 34631
	[NonSerialized]
	public Transform Transform_0;
}
