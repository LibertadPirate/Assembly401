using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200099B RID: 2459
public class LightAllocationPoolClass
{
	// Token: 0x06005093 RID: 20627 RVA: 0x001AD9DF File Offset: 0x001ABBDF
	public void Init()
	{
		this.LinkedList_0 = new LinkedList<LightAllocationPoolClass.Class712>();
		this.LinkedList_1 = new LinkedList<LightAllocationPoolClass.Class712>();
		this.FillFreeLights();
	}

	// Token: 0x06005094 RID: 20628 RVA: 0x003C97B8 File Offset: 0x003C79B8
	public void Destroy()
	{
		foreach (LightAllocationPoolClass.Class712 @class in this.LinkedList_0)
		{
			UnityEngine.Object.DestroyImmediate(@class.LightObject);
		}
		foreach (LightAllocationPoolClass.Class712 class2 in this.LinkedList_1)
		{
			UnityEngine.Object.DestroyImmediate(class2.LightObject);
		}
		this.LinkedList_0.Clear();
		this.LinkedList_1.Clear();
	}

	// Token: 0x06005095 RID: 20629 RVA: 0x003C986C File Offset: 0x003C7A6C
	public void Update()
	{
		if (this.LinkedList_1.Count == 0)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		LinkedListNode<LightAllocationPoolClass.Class712> linkedListNode = this.LinkedList_1.First;
		while (linkedListNode != null)
		{
			LightAllocationPoolClass.Class712 value = linkedListNode.Value;
			if (value.DeathTime < Time.time)
			{
				value.LightScript.enabled = false;
				LinkedListNode<LightAllocationPoolClass.Class712> node = linkedListNode;
				linkedListNode = linkedListNode.Next;
				this.LinkedList_1.Remove(node);
				this.LinkedList_0.AddLast(node);
			}
			else
			{
				linkedListNode = linkedListNode.Next;
				value.Update(deltaTime);
			}
		}
	}

	// Token: 0x06005096 RID: 20630 RVA: 0x003C98F0 File Offset: 0x003C7AF0
	public void Add(Vector3 position, Color color, float range = 1.5f, float intensity = 5f, float time = 0.1f, bool shadows = false)
	{
		LightAllocationPoolClass.Class712 @class;
		if (this.LinkedList_0.Count == 0)
		{
			@class = this.CreateLightStruct();
			this.LinkedList_1.AddLast(@class);
		}
		else
		{
			LinkedListNode<LightAllocationPoolClass.Class712> first = this.LinkedList_0.First;
			this.LinkedList_0.Remove(first);
			this.LinkedList_1.AddLast(first);
			@class = first.Value;
		}
		@class.Start(time, range, intensity, position, color, shadows);
	}

	// Token: 0x06005097 RID: 20631 RVA: 0x003C995C File Offset: 0x003C7B5C
	public void FillFreeLights()
	{
		for (int i = 0; i < 100; i++)
		{
			LightAllocationPoolClass.Class712 value = this.CreateLightStruct();
			this.LinkedList_0.AddLast(value);
		}
	}

	// Token: 0x06005098 RID: 20632 RVA: 0x003C998C File Offset: 0x003C7B8C
	public LightAllocationPoolClass.Class712 CreateLightStruct()
	{
		LightAllocationPoolClass.Class712 @class = new LightAllocationPoolClass.Class712();
		@class.LightObject = new GameObject("LightOfPool", new Type[]
		{
			typeof(Light)
		});
		Transform transform = this.CreateOrGetLightParent().transform;
		@class.LightObject.transform.SetParent(transform);
		@class.LightTransform = @class.LightObject.transform;
		@class.LightScript = @class.LightObject.GetComponent<Light>();
		@class.LightScript.enabled = false;
		return @class;
	}

	// Token: 0x06005099 RID: 20633 RVA: 0x001AD9FD File Offset: 0x001ABBFD
	public GameObject CreateOrGetLightParent()
	{
		if (this.GameObject_0 != null)
		{
			return this.GameObject_0;
		}
		this.GameObject_0 = new GameObject("LightOfPool Parent");
		UnityEngine.Object.DontDestroyOnLoad(this.GameObject_0);
		return this.GameObject_0;
	}

	// Token: 0x0400473F RID: 18239
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x04004740 RID: 18240
	[NonSerialized]
	public LinkedList<LightAllocationPoolClass.Class712> LinkedList_0 = new LinkedList<LightAllocationPoolClass.Class712>();

	// Token: 0x04004741 RID: 18241
	[NonSerialized]
	public LinkedList<LightAllocationPoolClass.Class712> LinkedList_1 = new LinkedList<LightAllocationPoolClass.Class712>();

	// Token: 0x04004742 RID: 18242
	[NonSerialized]
	public const int Int_0 = 100;

	// Token: 0x04004743 RID: 18243
	[NonSerialized]
	public const float Float_0 = 1.5f;

	// Token: 0x04004744 RID: 18244
	[NonSerialized]
	public const float Float_1 = 0.1f;

	// Token: 0x04004745 RID: 18245
	[NonSerialized]
	public const float Float_2 = 5f;

	// Token: 0x02002606 RID: 9734
	public class Class712
	{
		// Token: 0x06011879 RID: 71801 RVA: 0x00666DF4 File Offset: 0x00664FF4
		public void Start(float time, float range, float intensity, Vector3 position, Color color, bool shadows = false)
		{
			this.DeathTime = Time.time + time;
			this.RangeFallof = range / time;
			this.IntensityFallof = intensity / time;
			this.LightScript.enabled = true;
			this.LightScript.range = range;
			this.LightScript.intensity = intensity;
			this.LightTransform.position = position;
			this.LightScript.color = color;
			this.LightScript.shadows = (shadows ? LightShadows.Hard : LightShadows.None);
		}

		// Token: 0x0601187A RID: 71802 RVA: 0x0023667C File Offset: 0x0023487C
		public void Update(float deltaTime)
		{
			this.LightScript.intensity -= this.IntensityFallof * deltaTime;
			this.LightScript.range -= this.RangeFallof * deltaTime;
		}

		// Token: 0x0400DF0D RID: 57101
		public Light LightScript;

		// Token: 0x0400DF0E RID: 57102
		public GameObject LightObject;

		// Token: 0x0400DF0F RID: 57103
		public Transform LightTransform;

		// Token: 0x0400DF10 RID: 57104
		public float DeathTime;

		// Token: 0x0400DF11 RID: 57105
		public float RangeFallof;

		// Token: 0x0400DF12 RID: 57106
		public float IntensityFallof;
	}
}
