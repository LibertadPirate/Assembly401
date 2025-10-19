using System;
using System.Collections.Generic;
using BezierSplineTools;
using UnityEngine;

// Token: 0x02000783 RID: 1923
public class MgBelt : MonoBehaviour
{
	// Token: 0x170009F7 RID: 2551
	// (get) Token: 0x06003FD4 RID: 16340 RVA: 0x001A21D8 File Offset: 0x001A03D8
	// (set) Token: 0x06003FD3 RID: 16339 RVA: 0x001A2199 File Offset: 0x001A0399
	public bool On
	{
		get
		{
			return this.bool_1;
		}
		set
		{
			this.bool_1 = value;
			if (value)
			{
				this.float_0 = float.PositiveInfinity;
				this.bool_0 = false;
				this.method_0(true);
				return;
			}
			this.float_0 = Time.time + this._sleepCooldown;
			this.bool_0 = true;
		}
	}

	// Token: 0x06003FD5 RID: 16341 RVA: 0x0036B3EC File Offset: 0x003695EC
	public void method_0(bool isPhysicsEnabled)
	{
		if (isPhysicsEnabled && this.bool_2 && this.On)
		{
			if (!this.bool_3)
			{
				Rigidbody[] keyElemetns = this.KeyElemetns;
				for (int i = 0; i < keyElemetns.Length; i++)
				{
					EFTPhysicsClass.GClass745.SupportRigidbody(keyElemetns[i], 0f, null);
				}
				this.bool_3 = true;
				return;
			}
		}
		else if (this.bool_3)
		{
			Rigidbody[] keyElemetns = this.KeyElemetns;
			for (int i = 0; i < keyElemetns.Length; i++)
			{
				EFTPhysicsClass.GClass745.UnsupportRigidbody(keyElemetns[i]);
			}
			this.bool_3 = false;
		}
	}

	// Token: 0x06003FD6 RID: 16342 RVA: 0x001A21E0 File Offset: 0x001A03E0
	public void SetVisible(bool isVisible)
	{
		if (this.bool_2 != isVisible)
		{
			this.bool_2 = isVisible;
			this.method_0(this.bool_2);
		}
	}

	// Token: 0x06003FD7 RID: 16343 RVA: 0x001A21FE File Offset: 0x001A03FE
	public void SetPivotPoint(Transform t)
	{
		this.transform_0 = t;
	}

	// Token: 0x06003FD8 RID: 16344 RVA: 0x0036B46C File Offset: 0x0036966C
	public void Init()
	{
		this.Curve1.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
		this.method_0(true);
		this.On = false;
		int num = this.KeyElemetns.Length;
		this.KeyElementsColliders = new Collider[num];
		for (int i = 0; i < num; i++)
		{
			this.KeyElementsColliders[i] = this.KeyElemetns[i].GetComponent<Collider>();
		}
		this.Curve1.points = new Vector3[num];
	}

	// Token: 0x06003FD9 RID: 16345 RVA: 0x0036B4E8 File Offset: 0x003696E8
	public void LateUpdate()
	{
		if (!this.bool_0 && !this.On)
		{
			return;
		}
		if (this.transform_0)
		{
			this.KeyElemetns[0].transform.SetPositionAndRotation(this.transform_0.position, this.transform_0.rotation);
		}
		if (this.Curve1 != null)
		{
			for (int i = 0; i < this.KeyElemetns.Length; i++)
			{
				this.Curve1.points[i] = this.KeyElemetns[i].position;
			}
		}
		int num = 0;
		while (num < this.Links.Count && this.Links[num].gameObject.activeInHierarchy)
		{
			int num2 = (int)((float)this.Links.Count / 3f);
			int num3 = num / num2;
			int num4 = num3 + 1;
			Rigidbody rigidbody = this.KeyElemetns[num3];
			Rigidbody rigidbody2 = this.KeyElemetns[num4];
			float num5 = (float)num / (float)this.Links.Count;
			Vector3 vector = this.Curve1.GetPoint(num5);
			float t = (float)(num % num2) / (float)num2;
			if (this.list_0.Count > 0)
			{
				Vector3 normalized = Vector3.Lerp(rigidbody.transform.forward, rigidbody2.transform.forward, t).normalized;
				float num6 = float.MinValue;
				foreach (MgBelt.GClass913 gclass in this.list_0)
				{
					num6 = Math.Max(num6, this.AmplitudeCurve.Evaluate(num5 - gclass.Shift) * this.WeightCurve.Evaluate(num5 * gclass.Decay));
				}
				vector += num6 * this.WaveAmplitude * normalized;
			}
			this.Links[num].SetPositionAndRotation(vector, Quaternion.Lerp(rigidbody.rotation, rigidbody2.rotation, t));
			num++;
		}
		for (int j = this.list_0.Count - 1; j >= 0; j--)
		{
			MgBelt.GClass913 gclass2 = this.list_0[j];
			if (gclass2.Shift > this.AmplitudeCurve.GetDuration())
			{
				this.list_0.RemoveAt(j);
			}
			else
			{
				gclass2.Shift += Time.deltaTime;
			}
		}
		if (this.bool_0 && Time.time > this.float_0)
		{
			this.bool_0 = false;
			this.method_0(false);
		}
	}

	// Token: 0x06003FDA RID: 16346 RVA: 0x001A2207 File Offset: 0x001A0407
	public void AddWave()
	{
		this.list_0.Add(new MgBelt.GClass913
		{
			Shift = 0f,
			Decay = UnityEngine.Random.Range(1f, 2f)
		});
	}

	// Token: 0x06003FDB RID: 16347 RVA: 0x0036B78C File Offset: 0x0036998C
	public void DisplayAll(int displayElements)
	{
		for (int i = 0; i < this.Links.Count; i++)
		{
			this.Links[i].gameObject.SetActive(i < displayElements);
		}
	}

	// Token: 0x06003FDC RID: 16348 RVA: 0x0036B7CC File Offset: 0x003699CC
	public void DisplayDelta(int displayElements)
	{
		int num = this.int_0;
		while (num < this.Links.Count && num < displayElements)
		{
			this.Links[num].gameObject.SetActive(true);
			this.int_0 = num;
			num++;
		}
		int num2 = this.Links.Count / (this.KeyElementsColliders.Length - 1);
		int num3 = 1;
		while (num3 < this.KeyElementsColliders.Length && displayElements > num2 * num3)
		{
			this.KeyElementsColliders[num3].isTrigger = false;
			num3++;
		}
	}

	// Token: 0x040033FD RID: 13309
	[SerializeField]
	private BezierCurve Curve1;

	// Token: 0x040033FE RID: 13310
	[SerializeField]
	private float _sleepCooldown = 4f;

	// Token: 0x040033FF RID: 13311
	public Rigidbody[] KeyElemetns;

	// Token: 0x04003400 RID: 13312
	public Collider[] KeyElementsColliders;

	// Token: 0x04003401 RID: 13313
	public List<Transform> Links = new List<Transform>();

	// Token: 0x04003402 RID: 13314
	public float WaveAmplitude;

	// Token: 0x04003403 RID: 13315
	public AnimationCurve AmplitudeCurve;

	// Token: 0x04003404 RID: 13316
	public AnimationCurve WeightCurve;

	// Token: 0x04003405 RID: 13317
	private readonly List<MgBelt.GClass913> list_0 = new List<MgBelt.GClass913>();

	// Token: 0x04003406 RID: 13318
	private float float_0 = float.PositiveInfinity;

	// Token: 0x04003407 RID: 13319
	private bool bool_0;

	// Token: 0x04003408 RID: 13320
	private bool bool_1 = true;

	// Token: 0x04003409 RID: 13321
	private Transform transform_0;

	// Token: 0x0400340A RID: 13322
	private int int_0;

	// Token: 0x0400340B RID: 13323
	private bool bool_2;

	// Token: 0x0400340C RID: 13324
	private bool bool_3;

	// Token: 0x020024B3 RID: 9395
	public class GClass913
	{
		// Token: 0x0400D91C RID: 55580
		public float Shift;

		// Token: 0x0400D91D RID: 55581
		public float Decay;

		// Token: 0x0400D91E RID: 55582
		public const float Cap = 3f;
	}
}
