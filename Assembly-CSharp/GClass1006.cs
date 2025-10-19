using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000975 RID: 2421
public class GClass1006
{
	// Token: 0x06004ED9 RID: 20185 RVA: 0x001AC7A4 File Offset: 0x001AA9A4
	public GClass1006(float radius, float subdivisions, int maxParticles, float maxLength)
	{
		this.Int_0 = maxParticles;
		this.Float_0 = maxLength;
		this.NativeArray_0 = GClass1006.smethod_0(radius, subdivisions);
	}

	// Token: 0x06004EDA RID: 20186 RVA: 0x001AC7C8 File Offset: 0x001AA9C8
	public void Dispose()
	{
		this.NativeArray_0.Dispose();
	}

	// Token: 0x06004EDB RID: 20187 RVA: 0x003C09E0 File Offset: 0x003BEBE0
	public void RayCast(List<Vector3> output, Vector3 origin)
	{
		NativeArray<RaycastHit> results = new NativeArray<RaycastHit>(this.NativeArray_0.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		NativeArray<RaycastCommand> commands = new NativeArray<RaycastCommand>(this.NativeArray_0.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		for (int i = 0; i < this.NativeArray_0.Length; i++)
		{
			commands[i] = new RaycastCommand(origin, this.NativeArray_0[i], QueryParameters.Default, this.Float_0);
		}
		RaycastCommand.ScheduleBatch(commands, results, 25, 1, default(JobHandle)).Complete();
		output.Clear();
		this.method_0(results, output, 1f, origin, UnityEngine.Random.onUnitSphere);
		this.method_0(results, output, 0.8f, origin, UnityEngine.Random.onUnitSphere);
		this.method_0(results, output, 0.6f, origin, UnityEngine.Random.onUnitSphere);
		results.Dispose();
		commands.Dispose();
	}

	// Token: 0x06004EDC RID: 20188 RVA: 0x003C0ABC File Offset: 0x003BECBC
	public void method_0(in NativeArray<RaycastHit> hitResults, List<Vector3> output, float radius, Vector3 origin, Vector3 dirOffset)
	{
		int num = 0;
		for (;;)
		{
			int num2 = num;
			NativeArray<RaycastHit> nativeArray = hitResults;
			if (num2 >= nativeArray.Length || output.Count >= this.Int_0)
			{
				break;
			}
			nativeArray = hitResults;
			RaycastHit raycastHit = nativeArray[num];
			Vector3 a = Quaternion.Euler(dirOffset) * this.NativeArray_0[num];
			Vector3 b = origin + a * this.Float_0;
			if (raycastHit.collider)
			{
				b = raycastHit.point;
			}
			Vector3 item = Vector3.Lerp(origin, b, radius);
			output.Add(item);
			num++;
		}
	}

	// Token: 0x06004EDD RID: 20189 RVA: 0x003C0B60 File Offset: 0x003BED60
	public static NativeArray<Vector3> smethod_0(float r, float n)
	{
		List<Vector3> list = new List<Vector3>();
		float num = 12.566371f * r * r / n;
		float num2 = Mathf.Sqrt(num);
		float num3 = Mathf.Round(3.1415927f / num2);
		float num4 = 3.1415927f / num3;
		float num5 = num / num4;
		int num6 = 0;
		while ((float)num6 < num3 - 1f)
		{
			float f = 3.1415927f * ((float)num6 + 0.5f) / num3;
			float num7 = Mathf.Round(6.2831855f * Mathf.Sin(f) / num5);
			int num8 = 0;
			while ((float)num8 <= num7 - 1f)
			{
				float f2 = 6.2831855f * (float)num8 / num7;
				list.Add(new Vector3
				{
					x = r * (Mathf.Sin(f) * Mathf.Cos(f2)),
					y = r * (Mathf.Sin(f) * Mathf.Sin(f2)),
					z = r * Mathf.Cos(f)
				}.normalized);
				num8++;
			}
			num6++;
		}
		return new NativeArray<Vector3>(list.ToArray(), Allocator.Persistent);
	}

	// Token: 0x04004617 RID: 17943
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004618 RID: 17944
	[NonSerialized]
	public float Float_0;

	// Token: 0x04004619 RID: 17945
	[NonSerialized]
	public NativeArray<Vector3> NativeArray_0;
}
