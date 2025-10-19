using System;
using EFT.Interactive;
using UnityEngine;

// Token: 0x02000959 RID: 2393
[ExecuteInEditMode]
public class SwitcherCullingObject : DisablerCullingObject
{
	// Token: 0x17000B6D RID: 2925
	// (get) Token: 0x06004DCA RID: 19914 RVA: 0x001ABD75 File Offset: 0x001A9F75
	public override bool HasEntered
	{
		get
		{
			return this.bool_2;
		}
	}

	// Token: 0x06004DCB RID: 19915 RVA: 0x001ABD7D File Offset: 0x001A9F7D
	public override void ManualUpdate(float dt)
	{
		base.ManualUpdate(dt);
		if (this.bool_1 && this.method_4())
		{
			this.bool_1 = false;
		}
	}

	// Token: 0x06004DCC RID: 19916 RVA: 0x003B6924 File Offset: 0x003B4B24
	public bool method_4()
	{
		Camera camera = this.method_5();
		if (camera != null)
		{
			float num = Vector3.Distance(camera.transform.position, base.transform.position);
			this.bool_2 = (num < this._firstCheckRadius);
			this.UpdateComponentsStatusOnUpdate();
			return true;
		}
		return false;
	}

	// Token: 0x06004DCD RID: 19917 RVA: 0x003B6978 File Offset: 0x003B4B78
	public override void OnTriggerEnterEvent(ColliderReporter colliderReporter, Collider collider)
	{
		if (this.colliderReporter_0 == null && base.IsRightCollider(collider))
		{
			Vector3 position = collider.transform.position;
			this.colliderReporter_0 = colliderReporter;
			this.vector3_0 = position;
		}
	}

	// Token: 0x06004DCE RID: 19918 RVA: 0x003B69B8 File Offset: 0x003B4BB8
	public override void OnTriggerExitEvent(ColliderReporter colliderReporter, Collider collider)
	{
		if (this.colliderReporter_0 != null && base.IsRightCollider(collider))
		{
			bool flag;
			if ((flag = (Vector3.Dot(collider.transform.position - this.vector3_0, this.colliderReporter_0.transform.forward) > 0f)) != this.bool_2)
			{
				this.bool_2 = flag;
				this.UpdateComponentsStatusOnUpdate();
			}
			this.colliderReporter_0 = null;
		}
	}

	// Token: 0x06004DCF RID: 19919 RVA: 0x003B6A2C File Offset: 0x003B4C2C
	public Camera method_5()
	{
		Camera result = null;
		if (CameraClass.Instance.Camera != null)
		{
			return CameraClass.Instance.Camera;
		}
		return result;
	}

	// Token: 0x040044E5 RID: 17637
	[Header("Синяя стрелка (ось Z) коллайдеров должна указывать на вход в помещение")]
	[Header("Первая проверка делается по радиусу, дальше по коллайдерам")]
	[SerializeField]
	private float _firstCheckRadius = 10f;

	// Token: 0x040044E6 RID: 17638
	private bool bool_1 = true;

	// Token: 0x040044E7 RID: 17639
	private ColliderReporter colliderReporter_0;

	// Token: 0x040044E8 RID: 17640
	private Vector3 vector3_0;

	// Token: 0x040044E9 RID: 17641
	private bool bool_2;
}
