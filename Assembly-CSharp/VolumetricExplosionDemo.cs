using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000974 RID: 2420
public class VolumetricExplosionDemo : MonoBehaviour
{
	// Token: 0x06004ED4 RID: 20180 RVA: 0x001AC777 File Offset: 0x001AA977
	public void Awake()
	{
		this.camera_0 = Camera.main;
	}

	// Token: 0x06004ED5 RID: 20181 RVA: 0x003C08F4 File Offset: 0x003BEAF4
	public void Start()
	{
		int maxParticles = this._system.main.maxParticles;
		this.list_0 = new List<Vector3>(maxParticles);
		this.gclass1007_0 = new GClass1007(this._system);
		this.gclass1006_0 = new GClass1006(this._radius, this._subdivisionN, maxParticles, this._maxCastLength);
	}

	// Token: 0x06004ED6 RID: 20182 RVA: 0x001AC784 File Offset: 0x001AA984
	public void OnDestroy()
	{
		this.gclass1006_0.Dispose();
		this.gclass1007_0.Dispose();
	}

	// Token: 0x06004ED7 RID: 20183 RVA: 0x003C0950 File Offset: 0x003BEB50
	public void Update()
	{
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		Plane plane = new Plane(Vector3.up, 0f);
		Ray ray = this.camera_0.ScreenPointToRay(Input.mousePosition);
		float distance;
		plane.Raycast(ray, out distance);
		Vector3 origin = ray.GetPoint(distance) + Vector3.up * 0.5f;
		this._system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		this.gclass1006_0.RayCast(this.list_0, origin);
		this.gclass1007_0.Play(this.list_0);
	}

	// Token: 0x0400460E RID: 17934
	private GClass1007 gclass1007_0;

	// Token: 0x0400460F RID: 17935
	private GClass1006 gclass1006_0;

	// Token: 0x04004610 RID: 17936
	private List<Vector3> list_0;

	// Token: 0x04004611 RID: 17937
	private Camera camera_0;

	// Token: 0x04004612 RID: 17938
	[SerializeField]
	private float _radius;

	// Token: 0x04004613 RID: 17939
	[SerializeField]
	private float _subdivisionN;

	// Token: 0x04004614 RID: 17940
	[SerializeField]
	private float _rayLength;

	// Token: 0x04004615 RID: 17941
	[SerializeField]
	private float _maxCastLength;

	// Token: 0x04004616 RID: 17942
	[SerializeField]
	private ParticleSystem _system;
}
