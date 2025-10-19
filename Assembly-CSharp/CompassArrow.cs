using System;
using UnityEngine;

// Token: 0x02000752 RID: 1874
public class CompassArrow : MonoBehaviour
{
	// Token: 0x06003E3F RID: 15935 RVA: 0x001A0EC7 File Offset: 0x0019F0C7
	public void Start()
	{
		this.transform_0 = base.transform;
		this._spring.Cache();
		this._spring.EquilibriumPos = Vector3.zero;
		this._spring.ApplyPosition(this._spring.EquilibriumPos);
	}

	// Token: 0x06003E40 RID: 15936 RVA: 0x00365F8C File Offset: 0x0036418C
	public void Update()
	{
		Quaternion rhs = Quaternion.LookRotation(this.transform_0.parent.forward, -this.NorthDirection);
		Quaternion quaternion = Quaternion.Inverse(base.transform.parent.rotation) * rhs;
		Vector3 eulerAngles = quaternion.eulerAngles;
		this.float_1 = quaternion.eulerAngles.z;
		float num = this.float_0 - quaternion.eulerAngles.z;
		num = ((num > 180f) ? (num - 360f) : ((num < -180f) ? (num + 360f) : num));
		this._spring.ApplyPosition(new Vector3(0f, 0f, num));
		this._spring.Process(Time.deltaTime);
		Vector3 vector = eulerAngles + this._spring.Value;
		this.float_0 = vector.z;
		base.transform.localRotation = Quaternion.Euler(eulerAngles + this._spring.Value);
	}

	// Token: 0x06003E41 RID: 15937 RVA: 0x00366094 File Offset: 0x00364294
	public int PanelValue()
	{
		int num = 180 - (int)this.float_1;
		if (num >= 0)
		{
			return num;
		}
		return num + 360;
	}

	// Token: 0x0400329E RID: 12958
	[SerializeField]
	private BetterSpring _spring = new BetterSpring();

	// Token: 0x0400329F RID: 12959
	public Vector3 NorthDirection = Vector3.forward;

	// Token: 0x040032A0 RID: 12960
	private Transform transform_0;

	// Token: 0x040032A1 RID: 12961
	private float float_0;

	// Token: 0x040032A2 RID: 12962
	private float float_1;
}
