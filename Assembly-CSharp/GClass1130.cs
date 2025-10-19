using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A92 RID: 2706
public abstract class GClass1130 : GClass1128
{
	// Token: 0x060056EA RID: 22250 RVA: 0x001B2427 File Offset: 0x001B0627
	public GClass1130(SpatialAudioSystem audioSystem) : base(audioSystem)
	{
	}

	// Token: 0x17000C7A RID: 3194
	// (get) Token: 0x060056EB RID: 22251 RVA: 0x001B243B File Offset: 0x001B063B
	public static int Int32_0
	{
		get
		{
			return GClass1162.HighPolyOcclusionMask;
		}
	}

	// Token: 0x060056EC RID: 22252 RVA: 0x003E1158 File Offset: 0x003DF358
	public static Vector3 smethod_0(Vector3 soundPos, Vector3 listenerPos, float offset, bool positive)
	{
		float num = Vector3.Distance(new Vector3(soundPos.x, 0f, soundPos.z), new Vector3(listenerPos.x, 0f, listenerPos.z));
		float num2 = offset / num;
		float x;
		float z;
		if (positive)
		{
			x = soundPos.x + num2 * (soundPos.z - listenerPos.z);
			z = soundPos.z - num2 * (soundPos.x - listenerPos.x);
		}
		else
		{
			x = soundPos.x - num2 * (soundPos.z - listenerPos.z);
			z = soundPos.z + num2 * (soundPos.x - listenerPos.x);
		}
		return new Vector3(x, soundPos.y, z);
	}

	// Token: 0x060056ED RID: 22253 RVA: 0x001B2442 File Offset: 0x001B0642
	public void method_0(float duration = 0.5f)
	{
	}

	// Token: 0x04004C70 RID: 19568
	[NonSerialized]
	public const int Int_0 = 11;

	// Token: 0x04004C71 RID: 19569
	[NonSerialized]
	public const int Int_1 = 5;

	// Token: 0x04004C72 RID: 19570
	[NonSerialized]
	public HashSet<GClass901> HashSet_0 = new HashSet<GClass901>();

	// Token: 0x0200269E RID: 9886
	public readonly struct SoundRay
	{
		// Token: 0x06011A13 RID: 72211 RVA: 0x002377F4 File Offset: 0x002359F4
		public SoundRay(Vector3 startPoint, Vector3 endPoint)
		{
			this.StartPoint = startPoint;
			this.EndPoint = endPoint;
			this.Distance = Vector3.Distance(startPoint, endPoint);
		}

		// Token: 0x17002E08 RID: 11784
		// (get) Token: 0x06011A14 RID: 72212 RVA: 0x00237811 File Offset: 0x00235A11
		public Vector3 StartPoint { get; }

		// Token: 0x17002E09 RID: 11785
		// (get) Token: 0x06011A15 RID: 72213 RVA: 0x00237819 File Offset: 0x00235A19
		public Vector3 EndPoint { get; }

		// Token: 0x17002E0A RID: 11786
		// (get) Token: 0x06011A16 RID: 72214 RVA: 0x00237821 File Offset: 0x00235A21
		public float Distance { get; }

		// Token: 0x0400E17D RID: 57725
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_0;

		// Token: 0x0400E17E RID: 57726
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_1;

		// Token: 0x0400E17F RID: 57727
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;
	}
}
