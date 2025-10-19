using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000947 RID: 2375
public class GClass995
{
	// Token: 0x17000B43 RID: 2883
	// (get) Token: 0x06004CE0 RID: 19680 RVA: 0x001AB296 File Offset: 0x001A9496
	// (set) Token: 0x06004CE1 RID: 19681 RVA: 0x001AB29E File Offset: 0x001A949E
	public bool SomethingClosely { get; set; }

	// Token: 0x140000F1 RID: 241
	// (add) Token: 0x06004CE2 RID: 19682 RVA: 0x003B45E0 File Offset: 0x003B27E0
	// (remove) Token: 0x06004CE3 RID: 19683 RVA: 0x003B4618 File Offset: 0x003B2818
	public event Action<bool> OnChangeCloseness
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06004CE4 RID: 19684 RVA: 0x003B4650 File Offset: 0x003B2850
	public GClass995(Transform transform, float radius)
	{
		this.Transform_0 = transform;
		this.Float_0 = radius;
		this.Gstruct29_0 = this.method_0(radius);
	}

	// Token: 0x06004CE5 RID: 19685 RVA: 0x003B46B0 File Offset: 0x003B28B0
	public void Update()
	{
		Vector3 position = this.Transform_0.position;
		int hash = InteractionReciver.GetHash(position);
		if (hash != this.Int_0)
		{
			this.Int_0 = hash;
			XYCellSizeStruct coordinates = InteractionReciver.GetCoordinates(position);
			this.LinkedList_0.Clear();
			XYCellSizeStruct[] gstruct29_ = this.Gstruct29_0;
			for (int i = 0; i < gstruct29_.Length; i++)
			{
				InteractionReciver.FillRecivers(gstruct29_[i] + coordinates, this.LinkedList_0);
			}
		}
		bool flag = false;
		foreach (InteractionReciver interactionReciver in this.LinkedList_0)
		{
			if (Vector3.Distance(position, interactionReciver.Position) <= this.Float_0)
			{
				flag = true;
				break;
			}
		}
		if (flag != this.SomethingClosely)
		{
			this.SomethingClosely = flag;
			this.action_0(this.SomethingClosely);
		}
	}

	// Token: 0x06004CE6 RID: 19686 RVA: 0x003B47A8 File Offset: 0x003B29A8
	public XYCellSizeStruct[] method_0(float radius)
	{
		LinkedList<XYCellSizeStruct> linkedList = new LinkedList<XYCellSizeStruct>();
		radius += 1.4143f;
		int num = (int)radius + 1;
		for (int i = -num; i < num; i++)
		{
			for (int j = -num; j < num; j++)
			{
				if (Mathf.Sqrt((float)(j * j + i * i)) < radius)
				{
					linkedList.AddLast(new XYCellSizeStruct(j, i));
				}
			}
		}
		XYCellSizeStruct[] array = new XYCellSizeStruct[linkedList.Count];
		linkedList.CopyTo(array, 0);
		return array;
	}

	// Token: 0x04004458 RID: 17496
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004459 RID: 17497
	[CompilerGenerated]
	private Action<bool> action_0 = new Action<bool>(GClass995.Class693.class693_0.method_0);

	// Token: 0x0400445A RID: 17498
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400445B RID: 17499
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400445C RID: 17500
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400445D RID: 17501
	[NonSerialized]
	public XYCellSizeStruct[] Gstruct29_0;

	// Token: 0x0400445E RID: 17502
	[NonSerialized]
	public LinkedList<InteractionReciver> LinkedList_0 = new LinkedList<InteractionReciver>();

	// Token: 0x020025D1 RID: 9681
	[CompilerGenerated]
	[Serializable]
	public class Class693
	{
		// Token: 0x06011807 RID: 71687 RVA: 0x0023617C File Offset: 0x0023437C
		public void method_0(bool b)
		{
		}

		// Token: 0x0400DE2A RID: 56874
		public static readonly GClass995.Class693 class693_0 = new GClass995.Class693();

		// Token: 0x0400DE2B RID: 56875
		public static Action<bool> action_0;
	}
}
