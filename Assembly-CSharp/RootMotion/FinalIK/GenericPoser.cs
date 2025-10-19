using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE7 RID: 3559
	public class GenericPoser : Poser
	{
		// Token: 0x06006E5A RID: 28250 RVA: 0x00442FF0 File Offset: 0x004411F0
		[ContextMenu("Auto-Mapping")]
		public override void AutoMapping()
		{
			if (this.poseRoot == null)
			{
				this.maps = new GenericPoser.Map[0];
				return;
			}
			this.maps = new GenericPoser.Map[0];
			Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
			Transform[] componentsInChildren2 = this.poseRoot.GetComponentsInChildren<Transform>();
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				Transform transform = this.method_0(componentsInChildren[i].name, componentsInChildren2);
				if (transform != null)
				{
					Array.Resize<GenericPoser.Map>(ref this.maps, this.maps.Length + 1);
					this.maps[this.maps.Length - 1] = new GenericPoser.Map(componentsInChildren[i], transform);
				}
			}
			this.StoreDefaultState();
		}

		// Token: 0x06006E5B RID: 28251 RVA: 0x00443098 File Offset: 0x00441298
		public override void StoreDefaultState()
		{
			for (int i = 0; i < this.maps.Length; i++)
			{
				this.maps[i].StoreDefaultState();
			}
		}

		// Token: 0x06006E5C RID: 28252 RVA: 0x004430C8 File Offset: 0x004412C8
		public override void FixTransforms()
		{
			for (int i = 0; i < this.maps.Length; i++)
			{
				this.maps[i].FixTransform();
			}
		}

		// Token: 0x06006E5D RID: 28253 RVA: 0x004430F8 File Offset: 0x004412F8
		public Transform method_0(string tName, Transform[] array)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].name == tName)
				{
					return array[i];
				}
			}
			return null;
		}

		// Token: 0x06006E5E RID: 28254 RVA: 0x00443128 File Offset: 0x00441328
		public void LateUpdate()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.localPositionWeight <= 0f && this.localRotationWeight <= 0f)
			{
				return;
			}
			if (this.poseRoot == null)
			{
				return;
			}
			float localRotationWeight = this.localRotationWeight * this.weight;
			float localPositionWeight = this.localPositionWeight * this.weight;
			for (int i = 0; i < this.maps.Length; i++)
			{
				this.maps[i].Update(localRotationWeight, localPositionWeight);
			}
		}

		// Token: 0x04006079 RID: 24697
		public GenericPoser.Map[] maps;

		// Token: 0x020027C0 RID: 10176
		[Serializable]
		public class Map
		{
			// Token: 0x06011D98 RID: 73112 RVA: 0x00239FF6 File Offset: 0x002381F6
			public Map(Transform bone, Transform target)
			{
				this.bone = bone;
				this.target = target;
				this.StoreDefaultState();
			}

			// Token: 0x06011D99 RID: 73113 RVA: 0x0023A012 File Offset: 0x00238212
			public void StoreDefaultState()
			{
				this.DefaultLocalPosition = this.bone.localPosition;
				this.DefaultLocalRotation = this.bone.localRotation;
			}

			// Token: 0x06011D9A RID: 73114 RVA: 0x0023A036 File Offset: 0x00238236
			public void FixTransform()
			{
				this.bone.localPosition = this.DefaultLocalPosition;
				this.bone.localRotation = this.DefaultLocalRotation;
			}

			// Token: 0x06011D9B RID: 73115 RVA: 0x00675608 File Offset: 0x00673808
			public void Update(float localRotationWeight, float localPositionWeight)
			{
				this.bone.localRotation = Quaternion.Lerp(this.bone.localRotation, this.target.localRotation, localRotationWeight);
				this.bone.localPosition = Vector3.Lerp(this.bone.localPosition, this.target.localPosition, localPositionWeight);
			}

			// Token: 0x0400E672 RID: 58994
			public Transform bone;

			// Token: 0x0400E673 RID: 58995
			public Transform target;

			// Token: 0x0400E674 RID: 58996
			[NonSerialized]
			public Vector3 DefaultLocalPosition;

			// Token: 0x0400E675 RID: 58997
			[NonSerialized]
			public Quaternion DefaultLocalRotation;
		}
	}
}
