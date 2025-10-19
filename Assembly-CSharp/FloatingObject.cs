using System;
using UnityEngine;

// Token: 0x0200095E RID: 2398
public class FloatingObject : UpdateInEditorSystemComponent<FloatingObject>
{
	// Token: 0x06004E0F RID: 19983 RVA: 0x003B713C File Offset: 0x003B533C
	public void Start()
	{
		this.float_2 = UnityEngine.Random.Range(0.1f, 10f);
		this.vector3_0 = base.gameObject.transform.position;
		this.quaternion_0 = base.gameObject.transform.rotation;
	}

	// Token: 0x06004E10 RID: 19984 RVA: 0x003B718C File Offset: 0x003B538C
	public override void ManualUpdate(float dt)
	{
		float num = this.float_2 + Time.time;
		this.float_0 = num * this._angleAmplitude;
		this.float_1 = num * this._buoyancyAmplitude;
		this.method_0(this.float_1, this.float_0);
	}

	// Token: 0x06004E11 RID: 19985 RVA: 0x003B71D4 File Offset: 0x003B53D4
	public void method_0(float positionFloatingTime, float rotationFloatingTime)
	{
		float num = Mathf.Sin(positionFloatingTime);
		float num2 = Mathf.Cos(positionFloatingTime);
		float x = this.vector3_0.x + num * num2 * this._buoyancy.x;
		float y = this.vector3_0.y + num * this._buoyancy.y;
		float z = this.vector3_0.z + num2 * this._buoyancy.z;
		float num3 = Mathf.Sin(rotationFloatingTime);
		float num4 = Mathf.Cos(rotationFloatingTime);
		float x2 = num3 * num4 * this._angle;
		float z2 = num4 * this._angle;
		base.transform.SetPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(x2, 0f, z2) * this.quaternion_0);
	}

	// Token: 0x04004505 RID: 17669
	[SerializeField]
	private float _angle = 10f;

	// Token: 0x04004506 RID: 17670
	[SerializeField]
	private Vector3 _buoyancy = new Vector3(0.1f, 0.1f, 0.1f);

	// Token: 0x04004507 RID: 17671
	[SerializeField]
	private float _angleAmplitude = 1f;

	// Token: 0x04004508 RID: 17672
	[SerializeField]
	private float _buoyancyAmplitude = 1f;

	// Token: 0x04004509 RID: 17673
	private Vector3 vector3_0;

	// Token: 0x0400450A RID: 17674
	private Quaternion quaternion_0;

	// Token: 0x0400450B RID: 17675
	private float float_0;

	// Token: 0x0400450C RID: 17676
	private float float_1;

	// Token: 0x0400450D RID: 17677
	private float float_2;
}
