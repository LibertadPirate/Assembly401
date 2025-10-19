using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000948 RID: 2376
public class InteractionReciver : MonoBehaviour
{
	// Token: 0x06004CE7 RID: 19687 RVA: 0x003B4820 File Offset: 0x003B2A20
	public static int GetHash(Vector3 worldPosition)
	{
		int num = (int)(worldPosition.x * 0.25f);
		int num2 = (int)(worldPosition.y * 0.25f);
		int num3 = num & 65535;
		num2 &= 65535;
		return num3 | num2 << 16;
	}

	// Token: 0x06004CE8 RID: 19688 RVA: 0x003B485C File Offset: 0x003B2A5C
	public static int GetHash(XYCellSizeStruct worldPosition)
	{
		int x = worldPosition.X;
		int num = worldPosition.Y;
		int num2 = x & 65535;
		num &= 65535;
		return num2 | num << 16;
	}

	// Token: 0x06004CE9 RID: 19689 RVA: 0x001AB2A7 File Offset: 0x001A94A7
	public static XYCellSizeStruct GetCoordinates(Vector3 worldPosition)
	{
		return new XYCellSizeStruct((int)(worldPosition.x * 0.25f), (int)(worldPosition.y * 0.25f));
	}

	// Token: 0x06004CEA RID: 19690 RVA: 0x003B488C File Offset: 0x003B2A8C
	public static bool IsEmpty(XYCellSizeStruct worldPosition)
	{
		int hash = InteractionReciver.GetHash(worldPosition);
		InteractionReciver.Class694 @class;
		return !InteractionReciver.dictionary_0.TryGetValue(hash, out @class) || @class.IsEmpty;
	}

	// Token: 0x06004CEB RID: 19691 RVA: 0x003B48B8 File Offset: 0x003B2AB8
	public static void FillRecivers(XYCellSizeStruct worldPosition, LinkedList<InteractionReciver> recivers)
	{
		int hash = InteractionReciver.GetHash(worldPosition);
		InteractionReciver.Class694 @class;
		if (!InteractionReciver.dictionary_0.TryGetValue(hash, out @class))
		{
			return;
		}
		if (@class.IsEmpty)
		{
			return;
		}
		@class.FillRecivers(recivers);
	}

	// Token: 0x06004CEC RID: 19692 RVA: 0x003B48EC File Offset: 0x003B2AEC
	public static InteractionReciver.Class694 smethod_0(int hash)
	{
		InteractionReciver.Class694 @class;
		if (!InteractionReciver.dictionary_0.TryGetValue(hash, out @class))
		{
			@class = new InteractionReciver.Class694(hash);
			InteractionReciver.dictionary_0.Add(hash, @class);
		}
		return @class;
	}

	// Token: 0x17000B44 RID: 2884
	// (get) Token: 0x06004CED RID: 19693 RVA: 0x001AB2C8 File Offset: 0x001A94C8
	// (set) Token: 0x06004CEE RID: 19694 RVA: 0x001AB2D0 File Offset: 0x001A94D0
	public int Hash { get; set; }

	// Token: 0x17000B45 RID: 2885
	// (get) Token: 0x06004CEF RID: 19695 RVA: 0x001AB2D9 File Offset: 0x001A94D9
	// (set) Token: 0x06004CF0 RID: 19696 RVA: 0x001AB2E1 File Offset: 0x001A94E1
	public Vector3 Position { get; set; }

	// Token: 0x06004CF1 RID: 19697 RVA: 0x001AB2EA File Offset: 0x001A94EA
	public void Start()
	{
		this.Position = base.transform.position;
		this.Hash = InteractionReciver.GetHash(this.Position);
		InteractionReciver.smethod_0(this.Hash).Add(this);
	}

	// Token: 0x06004CF2 RID: 19698 RVA: 0x001AB31F File Offset: 0x001A951F
	public void method_0()
	{
		InteractionReciver.smethod_0(this.Hash).Remove(this);
	}

	// Token: 0x0400445F RID: 17503
	public const float Size = 4f;

	// Token: 0x04004460 RID: 17504
	private const float float_0 = 0.25f;

	// Token: 0x04004461 RID: 17505
	private static Dictionary<int, InteractionReciver.Class694> dictionary_0 = new Dictionary<int, InteractionReciver.Class694>();

	// Token: 0x04004462 RID: 17506
	[CompilerGenerated]
	private int int_0;

	// Token: 0x04004463 RID: 17507
	[CompilerGenerated]
	private Vector3 vector3_0;

	// Token: 0x020025D2 RID: 9682
	public class Class694
	{
		// Token: 0x17002DCC RID: 11724
		// (get) Token: 0x06011808 RID: 71688 RVA: 0x0023617E File Offset: 0x0023437E
		public bool IsEmpty
		{
			get
			{
				return this.HashSet_0.Count == 0;
			}
		}

		// Token: 0x06011809 RID: 71689 RVA: 0x0023618E File Offset: 0x0023438E
		public Class694(int coordinate)
		{
			this.Int_0 = coordinate;
		}

		// Token: 0x0601180A RID: 71690 RVA: 0x002361A8 File Offset: 0x002343A8
		public void Add(InteractionReciver reciver)
		{
			this.HashSet_0.Add(reciver);
		}

		// Token: 0x0601180B RID: 71691 RVA: 0x002361B7 File Offset: 0x002343B7
		public void Remove(InteractionReciver reciver)
		{
			this.HashSet_0.Remove(reciver);
			if (this.HashSet_0.Count == 0)
			{
				InteractionReciver.dictionary_0.Remove(this.Int_0);
			}
		}

		// Token: 0x0601180C RID: 71692 RVA: 0x00664FD4 File Offset: 0x006631D4
		public void FillRecivers(LinkedList<InteractionReciver> recivers)
		{
			foreach (InteractionReciver value in this.HashSet_0)
			{
				recivers.AddLast(value);
			}
		}

		// Token: 0x0400DE2C RID: 56876
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400DE2D RID: 56877
		[NonSerialized]
		public HashSet<InteractionReciver> HashSet_0 = new HashSet<InteractionReciver>();
	}
}
