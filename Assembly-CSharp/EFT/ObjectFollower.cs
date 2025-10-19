using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001284 RID: 4740
	public class ObjectFollower : MonoBehaviour
	{
		// Token: 0x060096EC RID: 38636 RVA: 0x001DC394 File Offset: 0x001DA594
		public void Follow(Vector3 position)
		{
			position = base.transform.InverseTransformPoint(position);
			this._object.transform.position = base.transform.TransformPoint(this.method_0(position));
		}

		// Token: 0x060096ED RID: 38637 RVA: 0x004C109C File Offset: 0x004BF29C
		public Vector3 method_0(Vector3 worldPosition)
		{
			Vector3 result = Vector3.zero;
			float num = float.MaxValue;
			foreach (ObjectFollower.Line line in this._lines)
			{
				Vector3 nearestPointOnLine = line.GetNearestPointOnLine(worldPosition);
				float magnitude = (nearestPointOnLine - worldPosition).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					result = nearestPointOnLine;
				}
			}
			return result;
		}

		// Token: 0x04007C52 RID: 31826
		[SerializeField]
		private Transform _object;

		// Token: 0x04007C53 RID: 31827
		[SerializeField]
		private List<ObjectFollower.Line> _lines;

		// Token: 0x02002BE0 RID: 11232
		[Serializable]
		public struct Line
		{
			// Token: 0x06012ECD RID: 77517 RVA: 0x006A80E4 File Offset: 0x006A62E4
			public Vector3 GetNearestPointOnLine(Vector3 position)
			{
				Vector3 vector = this.Point2 - this.Point1;
				float magnitude = vector.magnitude;
				vector.Normalize();
				float num = Vector3.Dot(position - this.Point1, vector);
				num = Mathf.Clamp(num, 0f, magnitude);
				return this.Point1 + vector * num;
			}

			// Token: 0x0400F7CD RID: 63437
			public Vector3 Point1;

			// Token: 0x0400F7CE RID: 63438
			public Vector3 Point2;
		}
	}
}
