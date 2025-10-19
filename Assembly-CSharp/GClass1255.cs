using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000C28 RID: 3112
public abstract class GClass1255
{
	// Token: 0x0600606F RID: 24687 RVA: 0x001B8566 File Offset: 0x001B6766
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetColliderID(this RaycastHit hit)
	{
		return GClass1255.Class863_0.GetColliderID(ref hit);
	}

	// Token: 0x040054BB RID: 21691
	[NonSerialized]
	public static GClass1255.Class863 Class863_0 = new GClass1255.Class863();

	// Token: 0x0200271E RID: 10014
	public class Class863
	{
		// Token: 0x06011B68 RID: 72552 RVA: 0x0066F068 File Offset: 0x0066D268
		public Class863()
		{
			this.Int_0 = -1;
			foreach (FieldInfo fieldInfo in typeof(RaycastHit).GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
			{
				if (fieldInfo.Name == "m_Collider")
				{
					this.Int_0 = UnsafeUtility.GetFieldOffset(fieldInfo);
					return;
				}
			}
		}

		// Token: 0x06011B69 RID: 72553 RVA: 0x00238631 File Offset: 0x00236831
		public unsafe int GetColliderID(ref RaycastHit hit)
		{
			return *(int*)((byte*)UnsafeUtility.AddressOf<RaycastHit>(ref hit) + this.Int_0);
		}

		// Token: 0x0400E33F RID: 58175
		[NonSerialized]
		public const string String_0 = "m_Collider";

		// Token: 0x0400E340 RID: 58176
		[NonSerialized]
		public int Int_0;
	}
}
