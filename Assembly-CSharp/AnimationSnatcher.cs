using System;
using System.Collections;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020000CD RID: 205
public class AnimationSnatcher : MonoBehaviour
{
	// Token: 0x06000544 RID: 1348 RVA: 0x00178ECA File Offset: 0x001770CA
	public void Start()
	{
		this.Ignore.Add("Weapon_root 1");
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x00178EDC File Offset: 0x001770DC
	public void Reset(Transform from, Transform to, EPointOfView pointOfView)
	{
		this.UpdateWeaponRoot(from, to);
		this.SetPointOfView(pointOfView);
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x0027CAA0 File Offset: 0x0027ACA0
	public void InitHands(Transform HandsContainerTransform, Transform bodyTransform)
	{
		this.First = HandsContainerTransform;
		this.Third = bodyTransform;
		this.LeftHandPost.Clear();
		this.RightHandPost.Clear();
		Transform source = TransformHelperClass.FindTransformRecursive(this.First, "Base HumanRPalm", false);
		Transform destination = TransformHelperClass.FindTransformRecursive(this.Third, "Base HumanRPalm", false);
		this.RightHandPost.Add(new AnimationSnatcher.HierarchySnatcherPair(source, destination)
		{
			IsCopyHierarchy = true,
			ProcessOnlyChildren = true,
			IsDuplicating = true,
			Name = "Right Fingers"
		});
		this.RightHandPost.Add(new AnimationSnatcher.HierarchySnatcherPair(source, destination)
		{
			CopyMode = AnimationSnatcher.SnatcherPair.ECopyMode.World,
			PositionXZWeight = 0f,
			PositionYWeight = 0f,
			IsDuplicating = true,
			Name = "Right Palm Rotation"
		});
		Transform source2 = TransformHelperClass.FindTransformRecursive(this.First, "Base HumanLPalm", false);
		Transform destination2 = TransformHelperClass.FindTransformRecursive(this.Third, "Base HumanLPalm", false);
		this.LeftHandPost.Add(new AnimationSnatcher.HierarchySnatcherPair(source2, destination2)
		{
			IsCopyHierarchy = true,
			ProcessOnlyChildren = true,
			IsDuplicating = true,
			Name = "Left Fingers"
		});
		Transform source3 = TransformHelperClass.FindTransformRecursive(this.First, "Base HumanLForearm1", false);
		Transform destination3 = TransformHelperClass.FindTransformRecursive(this.Third, "Base HumanLForearm1", false);
		AnimationSnatcher.HierarchySnatcherPair hierarchySnatcherPair = new AnimationSnatcher.HierarchySnatcherPair(source3, destination3);
		hierarchySnatcherPair.CopyMode = AnimationSnatcher.SnatcherPair.ECopyMode.World;
		hierarchySnatcherPair.PointOfView = EPointOfView.ThirdPerson;
		hierarchySnatcherPair.Name = "L Arm Full";
		hierarchySnatcherPair._isCopyHierarchy = true;
		hierarchySnatcherPair.ChildrenPairs = new List<AnimationSnatcher.SnatcherPair>();
		string[] array = new string[]
		{
			"Base HumanLForearm2",
			"Base HumanLForearm3",
			"Base HumanLPalm"
		};
		int num = 0;
		foreach (string name in array)
		{
			Transform source4 = TransformHelperClass.FindTransformRecursive(this.First, name, false);
			Transform destination4 = TransformHelperClass.FindTransformRecursive(this.Third, name, false);
			AnimationSnatcher.HierarchySnatcherPair hierarchySnatcherPair2 = new AnimationSnatcher.HierarchySnatcherPair(source4, destination4);
			hierarchySnatcherPair2.CopyMode = ((num < 2) ? AnimationSnatcher.SnatcherPair.ECopyMode.Local : AnimationSnatcher.SnatcherPair.ECopyMode.World);
			hierarchySnatcherPair2.PointOfView = EPointOfView.ThirdPerson;
			hierarchySnatcherPair.ChildrenPairs.Add(hierarchySnatcherPair2);
			num++;
		}
		hierarchySnatcherPair.IsDuplicating = true;
		hierarchySnatcherPair.ProcessOnlyChildren = true;
		hierarchySnatcherPair.SetWeight(0f, 0f, 1f);
		this.LeftHandPost.Add(hierarchySnatcherPair);
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x00178EED File Offset: 0x001770ED
	public void UpdateWeaponRoot(Transform HandsContainerTransform, Transform bodyTransform)
	{
		this.First = HandsContainerTransform;
		this.Third = bodyTransform;
		this.MainPairs.Clear();
		this.SetWeaponSnatchingPreferences(AnimationSnatcher.SnatcherPair.ECopyMode.World, false);
		this.SetWeaponSnatchingWeights(1f, 1f, 0f);
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x0027CCE0 File Offset: 0x0027AEE0
	public Transform[] TransformToArray(Transform parent)
	{
		List<Transform> list = new List<Transform>();
		foreach (object obj in parent)
		{
			Transform transform = (Transform)obj;
			if (!this.Ignore.Contains(transform.gameObject.name))
			{
				list.Add(transform);
				list.AddRange(this.TransformToArray(transform));
			}
		}
		return list.ToArray();
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00178F25 File Offset: 0x00177125
	public void SetPointOfView(EPointOfView pointOfView)
	{
		this.epointOfView_0 = pointOfView;
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x00178F2E File Offset: 0x0017712E
	public void SetWeaponSnatchingPreferences(AnimationSnatcher.SnatcherPair.ECopyMode mode, bool respect)
	{
		if (this.MainPairs != null && this.MainPairs.Count > 0)
		{
			this.MainPairs[0].CopyMode = mode;
			this.MainPairs[0].RespectPointOfView = respect;
			return;
		}
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x0027CD68 File Offset: 0x0027AF68
	public void SetWeaponSnatchingWeights(float xz, float y, float r)
	{
		if (this.MainPairs != null && this.MainPairs.Count > 0)
		{
			this.MainPairs[0].PositionXZWeight = xz;
			this.MainPairs[0].PositionYWeight = y;
			this.MainPairs[0].RotationWeight = r;
			return;
		}
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x0027CDC4 File Offset: 0x0027AFC4
	public void SetPalmSnatchingWeight(float left, float right)
	{
		if (this.LeftHandPost.Count > 1)
		{
			this.LeftHandPost[0].SetWeight(left, left, left);
			this.LeftHandPost[1].SetWeight(0f, 0f, left);
		}
		if (this.RightHandPost.Count > 1)
		{
			this.RightHandPost[0].SetWeight(right, right, right);
			this.RightHandPost[1].SetWeight(0f, 0f, right);
		}
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x0027CE50 File Offset: 0x0027B050
	public void method_0()
	{
		if (!base.enabled)
		{
			return;
		}
		for (int i = 0; i < this.MainPairs.Count; i++)
		{
			this.MainPairs[i].Process(this.epointOfView_0);
		}
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x0027CE94 File Offset: 0x0027B094
	public void method_1()
	{
		for (int i = 0; i < this.LeftHandPost.Count; i++)
		{
			this.LeftHandPost[i].Process(this.epointOfView_0);
		}
		for (int j = 0; j < this.RightHandPost.Count; j++)
		{
			this.RightHandPost[j].Process(this.epointOfView_0);
		}
	}

	// Token: 0x040004A9 RID: 1193
	public List<AnimationSnatcher.HierarchySnatcherPair> MainPairs = new List<AnimationSnatcher.HierarchySnatcherPair>(1);

	// Token: 0x040004AA RID: 1194
	public List<AnimationSnatcher.HierarchySnatcherPair> LeftHandPost = new List<AnimationSnatcher.HierarchySnatcherPair>(1);

	// Token: 0x040004AB RID: 1195
	public List<AnimationSnatcher.HierarchySnatcherPair> RightHandPost = new List<AnimationSnatcher.HierarchySnatcherPair>(1);

	// Token: 0x040004AC RID: 1196
	public const string PALM_LEFT_TRANSFORM = "Base HumanLPalm";

	// Token: 0x040004AD RID: 1197
	public const string PALM_RIGHT_TRANSFORM = "Base HumanRPalm";

	// Token: 0x040004AE RID: 1198
	public const string WEAPON_ROOT_TRANSFORM = "Weapon_root";

	// Token: 0x040004AF RID: 1199
	public const string RIBCAGE_TRANSFORM_NAME = "Base HumanRibcage";

	// Token: 0x040004B0 RID: 1200
	public const string LEFT_ARM = "Base HumanLCollarbone";

	// Token: 0x040004B1 RID: 1201
	public const string RIGHT_ARM = "Base HumanRCollarbone";

	// Token: 0x040004B2 RID: 1202
	public Transform First;

	// Token: 0x040004B3 RID: 1203
	public Transform Third;

	// Token: 0x040004B4 RID: 1204
	public List<string> Ignore = new List<string>();

	// Token: 0x040004B5 RID: 1205
	private EPointOfView epointOfView_0;

	// Token: 0x020021F6 RID: 8694
	[Serializable]
	public class SnatcherPair
	{
		// Token: 0x17002C9C RID: 11420
		// (get) Token: 0x06010CD9 RID: 68825 RVA: 0x0022EA65 File Offset: 0x0022CC65
		// (set) Token: 0x06010CDA RID: 68826 RVA: 0x0022EA6D File Offset: 0x0022CC6D
		public virtual bool IsDuplicating { get; set; }

		// Token: 0x06010CDB RID: 68827 RVA: 0x006428D0 File Offset: 0x00640AD0
		public SnatcherPair(Transform source, Transform destination)
		{
			this.Source = source;
			this.Destination = destination;
		}

		// Token: 0x06010CDC RID: 68828 RVA: 0x0022EA76 File Offset: 0x0022CC76
		public virtual void SetWeight(float xz, float y, float r)
		{
		}

		// Token: 0x06010CDD RID: 68829 RVA: 0x00642920 File Offset: 0x00640B20
		public virtual void Process(EPointOfView pointOfView)
		{
			if (this.IsDuplicating)
			{
				if (!this.RespectPointOfView || this.PointOfView == pointOfView)
				{
					if (this.PositionXZWeight + this.PositionYWeight + this.RotationWeight >= 1E-45f)
					{
						this.method_0(this.Source, this.Destination);
					}
					return;
				}
			}
		}

		// Token: 0x06010CDE RID: 68830 RVA: 0x00642978 File Offset: 0x00640B78
		public void method_0(Transform source, Transform destination)
		{
			if (this.CopyMode == AnimationSnatcher.SnatcherPair.ECopyMode.Local)
			{
				destination.localPosition = this.SeparateLerp(destination.localPosition, source.localPosition, this.PositionXZWeight, this.PositionYWeight);
				destination.localRotation = Quaternion.Lerp(destination.localRotation, source.localRotation, this.RotationWeight);
				return;
			}
			if (this.CopyMode == AnimationSnatcher.SnatcherPair.ECopyMode.World)
			{
				destination.position = this.SeparateLerp(destination.position, source.position, this.PositionXZWeight, this.PositionYWeight);
				destination.rotation = Quaternion.Lerp(destination.rotation, source.rotation, this.RotationWeight);
			}
		}

		// Token: 0x06010CDF RID: 68831 RVA: 0x00642A1C File Offset: 0x00640C1C
		public Vector3 SeparateLerp(Vector3 v1, Vector3 v2, float weightXZ, float weightY)
		{
			float x = Mathf.Lerp(v1.x, v2.x, weightXZ);
			float y = Mathf.Lerp(v1.y, v2.y, weightY);
			float z = Mathf.Lerp(v1.z, v2.z, weightXZ);
			return new Vector3(x, y, z);
		}

		// Token: 0x0400CF5E RID: 53086
		public Transform Source;

		// Token: 0x0400CF5F RID: 53087
		public Transform Destination;

		// Token: 0x0400CF61 RID: 53089
		public AnimationSnatcher.SnatcherPair.ECopyMode CopyMode;

		// Token: 0x0400CF62 RID: 53090
		public EPointOfView PointOfView = EPointOfView.ThirdPerson;

		// Token: 0x0400CF63 RID: 53091
		public bool RespectPointOfView = true;

		// Token: 0x0400CF64 RID: 53092
		public float PositionXZWeight = 1f;

		// Token: 0x0400CF65 RID: 53093
		public float PositionYWeight = 1f;

		// Token: 0x0400CF66 RID: 53094
		public float RotationWeight = 1f;

		// Token: 0x0200392E RID: 14638
		public enum ECopyMode
		{
			// Token: 0x0401267F RID: 75391
			Local,
			// Token: 0x04012680 RID: 75392
			World
		}
	}

	// Token: 0x020021F7 RID: 8695
	[Serializable]
	public class HierarchySnatcherPair : AnimationSnatcher.SnatcherPair
	{
		// Token: 0x17002C9D RID: 11421
		// (get) Token: 0x06010CE0 RID: 68832 RVA: 0x0022EA78 File Offset: 0x0022CC78
		// (set) Token: 0x06010CE1 RID: 68833 RVA: 0x0022EA80 File Offset: 0x0022CC80
		public bool IsCopyHierarchy
		{
			get
			{
				return this._isCopyHierarchy;
			}
			set
			{
				if (value != this._isCopyHierarchy)
				{
					this._isCopyHierarchy = value;
					this.method_1(this._isCopyHierarchy);
				}
			}
		}

		// Token: 0x17002C9E RID: 11422
		// (get) Token: 0x06010CE2 RID: 68834 RVA: 0x0022EA9E File Offset: 0x0022CC9E
		// (set) Token: 0x06010CE3 RID: 68835 RVA: 0x00642A6C File Offset: 0x00640C6C
		public override bool IsDuplicating
		{
			get
			{
				return this.IsDuplicating_1;
			}
			set
			{
				if (this.IsDuplicating_1 != value)
				{
					this.IsDuplicating_1 = value;
					foreach (AnimationSnatcher.SnatcherPair snatcherPair in this.ChildrenPairs)
					{
						snatcherPair.IsDuplicating = this.IsDuplicating_1;
					}
				}
			}
		}

		// Token: 0x06010CE4 RID: 68836 RVA: 0x00642AD4 File Offset: 0x00640CD4
		public override void SetWeight(float xz, float y, float r)
		{
			this.PositionXZWeight = xz;
			this.PositionYWeight = y;
			this.RotationWeight = r;
			for (int i = 0; i < this.ChildrenPairs.Count; i++)
			{
				AnimationSnatcher.SnatcherPair snatcherPair = this.ChildrenPairs[i];
				snatcherPair.PositionXZWeight = xz;
				snatcherPair.PositionYWeight = y;
				snatcherPair.RotationWeight = r;
			}
		}

		// Token: 0x06010CE5 RID: 68837 RVA: 0x00642B2C File Offset: 0x00640D2C
		public override void Process(EPointOfView pointOfView)
		{
			if (this.RespectPointOfView && pointOfView != this.PointOfView)
			{
				return;
			}
			if (!this.ProcessOnlyChildren)
			{
				base.Process(pointOfView);
			}
			for (int i = 0; i < this.ChildrenPairs.Count; i++)
			{
				this.ChildrenPairs[i].Process(pointOfView);
			}
		}

		// Token: 0x06010CE6 RID: 68838 RVA: 0x0022EAA6 File Offset: 0x0022CCA6
		public HierarchySnatcherPair(Transform source, Transform destination) : base(source, destination)
		{
			this.ChildrenPairs = new List<AnimationSnatcher.SnatcherPair>();
		}

		// Token: 0x06010CE7 RID: 68839 RVA: 0x00642B84 File Offset: 0x00640D84
		public void method_1(bool enabled)
		{
			if (enabled)
			{
				this.ChildrenPairs = new List<AnimationSnatcher.SnatcherPair>();
				using (List<Transform>.Enumerator enumerator = this.method_2(this.Source).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Transform transform = enumerator.Current;
						Transform transform2 = TransformHelperClass.FindTransformRecursive(this.Destination, transform.name + this.SearchPrefix, false);
						if (null == transform2)
						{
							transform2 = TransformHelperClass.FindTransformRecursive(this.Destination, transform.name + this.SearchPrefix + " 1", false);
						}
						if (null == transform2)
						{
							Debug.LogWarning("there is no destination object for " + transform.name + this.SearchPrefix);
						}
						else
						{
							AnimationSnatcher.SnatcherPair snatcherPair = new AnimationSnatcher.SnatcherPair(transform, transform2);
							snatcherPair.IsDuplicating = this.IsDuplicating;
							snatcherPair.CopyMode = this.CopyMode;
							snatcherPair.PointOfView = this.PointOfView;
							this.ChildrenPairs.Add(snatcherPair);
						}
					}
					return;
				}
			}
			this.ChildrenPairs.Clear();
		}

		// Token: 0x06010CE8 RID: 68840 RVA: 0x00642CA4 File Offset: 0x00640EA4
		public List<Transform> method_2(Transform source)
		{
			Queue<Transform> queue = new Queue<Transform>();
			List<Transform> list = new List<Transform>();
			using (IEnumerator enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform item = (Transform)obj;
					queue.Enqueue(item);
				}
				goto IL_95;
			}
			IL_47:
			Transform transform = queue.Dequeue();
			list.Add(transform);
			foreach (object obj2 in transform)
			{
				Transform item2 = (Transform)obj2;
				queue.Enqueue(item2);
			}
			IL_95:
			if (queue.Count <= 0)
			{
				return list;
			}
			goto IL_47;
		}

		// Token: 0x0400CF67 RID: 53095
		public string Name;

		// Token: 0x0400CF68 RID: 53096
		public bool ProcessOnlyChildren;

		// Token: 0x0400CF69 RID: 53097
		public bool foldOut = true;

		// Token: 0x0400CF6A RID: 53098
		public bool _isCopyHierarchy;

		// Token: 0x0400CF6B RID: 53099
		public string SearchPrefix = "";

		// Token: 0x0400CF6C RID: 53100
		[NonSerialized]
		public bool IsDuplicating_1;

		// Token: 0x0400CF6D RID: 53101
		public List<AnimationSnatcher.SnatcherPair> ChildrenPairs;
	}
}
