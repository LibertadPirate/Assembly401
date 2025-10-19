using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A8E RID: 2702
public class GClass1131 : GClass1130
{
	// Token: 0x060056D2 RID: 22226 RVA: 0x003E09A4 File Offset: 0x003DEBA4
	public GClass1131(SpatialAudioSystem audioSystem) : base(audioSystem)
	{
		this.Float_2 = 0f;
		QueryParameters queryParameters = new QueryParameters
		{
			layerMask = GClass1130.Int32_0,
			hitTriggers = QueryTriggerInteraction.Ignore
		};
		this.Gclass1136_0 = new GClass1136(11, 1, queryParameters);
	}

	// Token: 0x060056D3 RID: 22227 RVA: 0x003E0A18 File Offset: 0x003DEC18
	public override void OnUpdate(SourceContainerClass sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
	{
		if (!this.Gclass1136_0.IsCompleted)
		{
			return;
		}
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		if (Vector3.SqrMagnitude(currentPosition - listenerPosition) > sourceContainer.SqrMaxDistance)
		{
			this.Float_2 = 1f;
			return;
		}
		float num;
		this.Bool_1 = GClass1162.IsNeedVerticalOcclusion(currentPosition, listenerPosition, out num);
		this.method_2(currentPosition, listenerPosition);
		this.method_1();
		this.method_3();
		base.OnUpdate(sourceContainer, listenerPosition, forceUpdate);
	}

	// Token: 0x060056D4 RID: 22228 RVA: 0x001B2302 File Offset: 0x001B0502
	public override float GetScore()
	{
		return Mathf.Clamp01((float)Math.Round((double)this.Float_2, 1, MidpointRounding.AwayFromZero));
	}

	// Token: 0x060056D5 RID: 22229 RVA: 0x003E0A88 File Offset: 0x003DEC88
	public void method_1()
	{
		if (this.List_0.Count == 0)
		{
			return;
		}
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GClass1130.SoundRay soundRay = this.List_0[i];
			Vector3 normalized = (soundRay.EndPoint - soundRay.StartPoint).normalized;
			this.Gclass1136_0.AddRaycastCommand(soundRay.StartPoint, normalized, soundRay.Distance, i);
		}
	}

	// Token: 0x060056D6 RID: 22230 RVA: 0x003E0B00 File Offset: 0x003DED00
	public void method_2(Vector3 soundPos, Vector3 listenerPos)
	{
		this.List_0.Clear();
		Vector3 startPoint = GClass1130.smethod_0(soundPos, listenerPos, 1f, true);
		Vector3 startPoint2 = GClass1130.smethod_0(soundPos, listenerPos, 1f, false);
		Vector3 endPoint = GClass1130.smethod_0(listenerPos, soundPos, 1f, true);
		Vector3 endPoint2 = GClass1130.smethod_0(listenerPos, soundPos, 1f, false);
		Vector3 startPoint3 = soundPos + this.Vector3_0;
		Vector3 endPoint3 = listenerPos + this.Vector3_0;
		Vector3 startPoint4 = soundPos - this.Vector3_0;
		Vector3 endPoint4 = listenerPos - this.Vector3_0;
		this.List_0.Add(new GClass1130.SoundRay(startPoint, listenerPos));
		this.List_0.Add(new GClass1130.SoundRay(soundPos, listenerPos));
		this.List_0.Add(new GClass1130.SoundRay(startPoint2, listenerPos));
		this.List_0.Add(new GClass1130.SoundRay(startPoint, endPoint));
		this.List_0.Add(new GClass1130.SoundRay(startPoint, endPoint2));
		this.List_0.Add(new GClass1130.SoundRay(soundPos, endPoint));
		this.List_0.Add(new GClass1130.SoundRay(soundPos, endPoint2));
		this.List_0.Add(new GClass1130.SoundRay(startPoint2, endPoint));
		this.List_0.Add(new GClass1130.SoundRay(startPoint2, endPoint2));
		this.List_0.Add(new GClass1130.SoundRay(startPoint3, endPoint3));
		this.List_0.Add(new GClass1130.SoundRay(startPoint4, endPoint4));
	}

	// Token: 0x060056D7 RID: 22231 RVA: 0x001B2318 File Offset: 0x001B0518
	public override void OnLateUpdate()
	{
		this.Gclass1136_0.StoreResults();
		if (!this.Gclass1136_0.IsCompleted)
		{
			base.method_0(0.5f);
			return;
		}
		this.method_4();
		base.method_0(0.5f);
		base.OnLateUpdate();
	}

	// Token: 0x060056D8 RID: 22232 RVA: 0x001B2355 File Offset: 0x001B0555
	public void method_3()
	{
		this.Gclass1136_0.Execute();
	}

	// Token: 0x060056D9 RID: 22233 RVA: 0x003E0C54 File Offset: 0x003DEE54
	public void method_4()
	{
		if (this.Gclass1136_0.HitsData.Count != 0 && this.List_0.Count != 0 && this.Gclass1136_0.HitsData.Count >= this.List_0.Count)
		{
			this.Float_2 = 0f;
			for (int i = 0; i < this.List_0.Count; i++)
			{
				GClass1130.SoundRay soundRay = this.List_0[i];
				RaycastHit[] array = this.Gclass1136_0.HitsData[i];
				if (array[0].collider != null)
				{
					float num = this.method_5(array);
					this.Float_2 += num;
				}
			}
			this.Float_2 /= 11f;
			return;
		}
	}

	// Token: 0x060056DA RID: 22234 RVA: 0x001B2362 File Offset: 0x001B0562
	public float method_5(RaycastHit[] hits)
	{
		return Mathf.Clamp(GClass950.FindObstaclesEffect(hits, this.Bool_1), 0f, 1f);
	}

	// Token: 0x060056DB RID: 22235 RVA: 0x001B237F File Offset: 0x001B057F
	public override void OnDispose()
	{
		this.Gclass1136_0.Dispose();
		this.Gclass1136_0.ClearHitData();
		base.OnDispose();
	}

	// Token: 0x04004C60 RID: 19552
	[NonSerialized]
	public List<GClass1130.SoundRay> List_0 = new List<GClass1130.SoundRay>(11);

	// Token: 0x04004C61 RID: 19553
	[NonSerialized]
	public GClass1136 Gclass1136_0;

	// Token: 0x04004C62 RID: 19554
	[NonSerialized]
	public Vector3 Vector3_0 = new Vector3(0f, 0.5f, 0f);

	// Token: 0x04004C63 RID: 19555
	[NonSerialized]
	public float Float_2;

	// Token: 0x04004C64 RID: 19556
	[NonSerialized]
	public bool Bool_1;
}
