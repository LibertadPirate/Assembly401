using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000711 RID: 1809
public class BrokenDoor : MonoBehaviour
{
	// Token: 0x06003B8D RID: 15245 RVA: 0x0019EFF7 File Offset: 0x0019D1F7
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawCube(base.transform.parent.InverseTransformPoint(this.ExplosionCenter), Vector3.one * 0.2f);
	}

	// Token: 0x06003B8E RID: 15246 RVA: 0x0035EC78 File Offset: 0x0035CE78
	public void Init()
	{
		foreach (Rigidbody rigidbody in this.Splinters)
		{
			foreach (Collider collider in this.IgnoreColliders)
			{
				if (collider != null)
				{
					Physics.IgnoreCollision(rigidbody.GetComponentInChildren<Collider>(), collider);
				}
			}
		}
	}

	// Token: 0x06003B8F RID: 15247 RVA: 0x0035ECD4 File Offset: 0x0035CED4
	public void BreachQuick()
	{
		GameObject[] array = this.Off;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		array = this.On;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
	}

	// Token: 0x06003B90 RID: 15248 RVA: 0x0035ED20 File Offset: 0x0035CF20
	public void Breach(Vector3 playerPosition)
	{
		GameObject[] array = this.Off;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		array = this.On;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
		base.gameObject.SetActive(true);
		Vector3 vector = base.transform.parent.InverseTransformPoint(this.ExplosionCenter);
		Vector3 vector2 = base.transform.parent.InverseTransformPoint(new Vector3(-this.ExplosionCenter.x, this.ExplosionCenter.y, this.ExplosionCenter.z));
		Vector3 explosionPosition = (Vector3.Distance(vector2, playerPosition) > Vector3.Distance(vector, playerPosition)) ? vector : vector2;
		this.VFX.Play(true);
		foreach (Rigidbody rigidbody in this.Splinters)
		{
			if (!(rigidbody == null))
			{
				rigidbody.isKinematic = false;
				rigidbody.AddExplosionForce(0.66f, explosionPosition, 1f, 0.3f, ForceMode.Impulse);
				EFTPhysicsClass.GClass745.SupportRigidbody(rigidbody, 0f, null);
			}
		}
		base.StartCoroutine(this.method_0());
	}

	// Token: 0x06003B91 RID: 15249 RVA: 0x0019F02D File Offset: 0x0019D22D
	public IEnumerator method_0()
	{
		BrokenDoor.Class508 @class = new BrokenDoor.Class508(0);
		@class.brokenDoor_0 = this;
		return @class;
	}

	// Token: 0x04003116 RID: 12566
	public Rigidbody[] Splinters;

	// Token: 0x04003117 RID: 12567
	public Vector3 ExplosionCenter;

	// Token: 0x04003118 RID: 12568
	public ParticleSystem VFX;

	// Token: 0x04003119 RID: 12569
	[Header("Turned ON when breaking door")]
	public GameObject[] On;

	// Token: 0x0400311A RID: 12570
	[Header("Turned OFF when breaking door")]
	public GameObject[] Off;

	// Token: 0x0400311B RID: 12571
	public Collider[] IgnoreColliders;
}
