using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000C0B RID: 3083
public abstract class GClass1242
{
	// Token: 0x06005F65 RID: 24421 RVA: 0x001B7B5B File Offset: 0x001B5D5B
	public static bool Contains(this Bounds bounds, Bounds target)
	{
		return bounds.Contains(target.min) && bounds.Contains(target.max);
	}

	// Token: 0x06005F66 RID: 24422 RVA: 0x003FCEB8 File Offset: 0x003FB0B8
	public static float GetPerimeter(this Bounds bounds)
	{
		float num = bounds.max.x - bounds.min.x;
		float num2 = bounds.max.y - bounds.min.y;
		return 2f * (num + num2);
	}

	// Token: 0x06005F67 RID: 24423 RVA: 0x003FCF04 File Offset: 0x003FB104
	public static float GetSurfaceArea(this Bounds box)
	{
		float num = box.max.x - box.min.x;
		float num2 = box.max.y - box.min.y;
		float num3 = box.max.z - box.min.z;
		return 2f * (num * num2 + num * num3 + num2 * num3);
	}

	// Token: 0x06005F68 RID: 24424 RVA: 0x001B7B7D File Offset: 0x001B5D7D
	public static float Volume(this Bounds bounds)
	{
		return bounds.size.x * bounds.size.y * bounds.size.z;
	}

	// Token: 0x06005F69 RID: 24425 RVA: 0x003FCF70 File Offset: 0x003FB170
	public static Bounds ClampInside(this Bounds bounds, Bounds other)
	{
		Bounds result = bounds;
		result.min = Vector3.Max(bounds.min, other.min);
		result.max = Vector3.Min(bounds.max, other.max);
		return result;
	}

	// Token: 0x06005F6A RID: 24426 RVA: 0x003FCFB4 File Offset: 0x003FB1B4
	[return: TupleElementNames(new string[]
	{
		"a",
		"b",
		"c",
		"d",
		"e",
		"f",
		"g",
		"h",
		null
	})]
	public static ValueTuple<Bounds, Bounds, Bounds, Bounds, Bounds, Bounds, Bounds, ValueTuple<Bounds>> SplitBy8(this Bounds original)
	{
		Vector3 vector = original.size * 0.5f;
		Vector3 vector2 = vector * 0.5f;
		return new ValueTuple<Bounds, Bounds, Bounds, Bounds, Bounds, Bounds, Bounds, ValueTuple<Bounds>>(new Bounds(original.center + new Vector3(vector2.x, vector2.y, vector2.z), vector), new Bounds(original.center + new Vector3(vector2.x, vector2.y, -vector2.z), vector), new Bounds(original.center + new Vector3(vector2.x, -vector2.y, vector2.z), vector), new Bounds(original.center + new Vector3(vector2.x, -vector2.y, -vector2.z), vector), new Bounds(original.center + new Vector3(-vector2.x, vector2.y, vector2.z), vector), new Bounds(original.center + new Vector3(-vector2.x, vector2.y, -vector2.z), vector), new Bounds(original.center + new Vector3(-vector2.x, -vector2.y, vector2.z), vector), new ValueTuple<Bounds>(new Bounds(original.center + new Vector3(-vector2.x, -vector2.y, -vector2.z), vector)));
	}
}
