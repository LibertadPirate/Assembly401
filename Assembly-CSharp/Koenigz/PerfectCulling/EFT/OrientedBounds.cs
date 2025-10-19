using System;
using System.IO;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C1B RID: 3099
	[Serializable]
	public struct OrientedBounds : IBinarySerializable
	{
		// Token: 0x06005FA9 RID: 24489 RVA: 0x003FDBE0 File Offset: 0x003FBDE0
		public Vector3 ClosestPointOriented(Vector3 p, out bool isPointInside)
		{
			Vector3 point = p - this.bounds.center;
			point = Quaternion.Inverse(this.rotation) * point;
			Bounds bounds = new Bounds(Vector3.zero, this.bounds.size);
			Vector3 vector = bounds.ClosestPoint(point);
			vector = this.rotation * vector + this.bounds.center;
			isPointInside = bounds.Contains(point);
			return vector;
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06005FAA RID: 24490 RVA: 0x003FDC5C File Offset: 0x003FBE5C
		public Bounds AABB
		{
			get
			{
				Bounds result = default(Bounds);
				result.center = this.bounds.center;
				Vector3 extents = this.bounds.extents;
				Vector3 a = this.rotation * new Vector3(extents.x, extents.y, extents.z);
				result.Encapsulate(a + this.bounds.center);
				result.Encapsulate(-a + this.bounds.center);
				a = this.rotation * new Vector3(extents.x, extents.y, -extents.z);
				result.Encapsulate(a + this.bounds.center);
				result.Encapsulate(-a + this.bounds.center);
				a = this.rotation * new Vector3(extents.x, -extents.y, extents.z);
				result.Encapsulate(a + this.bounds.center);
				result.Encapsulate(-a + this.bounds.center);
				a = this.rotation * new Vector3(extents.x, -extents.y, -extents.z);
				result.Encapsulate(a + this.bounds.center);
				result.Encapsulate(-a + this.bounds.center);
				return result;
			}
		}

		// Token: 0x06005FAB RID: 24491 RVA: 0x001B7E32 File Offset: 0x001B6032
		public bool Contains(Vector3 worldPosition)
		{
			return this.bounds.Contains(Quaternion.Inverse(this.rotation) * (worldPosition - this.bounds.center));
		}

		// Token: 0x06005FAC RID: 24492 RVA: 0x001B7E60 File Offset: 0x001B6060
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.bounds.center);
			writer.Write(this.bounds.size);
			writer.Write(this.rotation);
		}

		// Token: 0x06005FAD RID: 24493 RVA: 0x001B7E90 File Offset: 0x001B6090
		public void Read(BinaryReader reader)
		{
			this.bounds.center = reader.ReadVector3();
			this.bounds.size = reader.ReadVector3();
			this.rotation = reader.ReadQuaternion();
		}

		// Token: 0x06005FAE RID: 24494 RVA: 0x001B7EC0 File Offset: 0x001B60C0
		public override string ToString()
		{
			return string.Format("{0} | {1} | {2}", this.bounds.center, this.bounds.size, this.rotation.ToString());
		}

		// Token: 0x06005FAF RID: 24495 RVA: 0x003FDDF4 File Offset: 0x003FBFF4
		public float SqrDistance(Vector3 point)
		{
			Vector3 point2 = Quaternion.Inverse(this.rotation) * (point - this.bounds.center) + this.bounds.center;
			return this.bounds.SqrDistance(point2);
		}

		// Token: 0x06005FB0 RID: 24496 RVA: 0x001B7EFD File Offset: 0x001B60FD
		public float Distance(Vector3 point)
		{
			return Mathf.Sqrt(this.SqrDistance(point));
		}

		// Token: 0x04005450 RID: 21584
		public Bounds bounds;

		// Token: 0x04005451 RID: 21585
		public Quaternion rotation;
	}
}
