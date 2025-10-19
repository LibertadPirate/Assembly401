using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000623 RID: 1571
public class TransformLinks : MonoBehaviour
{
	// Token: 0x06003475 RID: 13429 RVA: 0x00199A26 File Offset: 0x00197C26
	[CanBeNull]
	public Transform GetTransform(ECharacterWeaponBones bone)
	{
		return this.Transforms[(int)bone];
	}

	// Token: 0x06003476 RID: 13430 RVA: 0x00199A30 File Offset: 0x00197C30
	[CanBeNull]
	public Transform GetTransformOutOfRangeSafe(ECharacterWeaponBones bone)
	{
		if (bone >= (ECharacterWeaponBones)this.Transforms.Length)
		{
			return null;
		}
		return this.Transforms[(int)bone];
	}

	// Token: 0x06003477 RID: 13431 RVA: 0x00199A47 File Offset: 0x00197C47
	public Transform GetCachedTransform(int index)
	{
		return this._cachedTransforms[index].Transform;
	}

	// Token: 0x06003478 RID: 13432 RVA: 0x0033F4B8 File Offset: 0x0033D6B8
	public void GatherIK(Transform[] markers, Transform[] gripReferences, Transform[] elbowBends)
	{
		elbowBends[0] = this.GetTransform(ECharacterWeaponBones.Bend_Goal_Left);
		elbowBends[1] = this.GetTransform(ECharacterWeaponBones.Bend_Goal_Right);
		markers[0] = this.GetTransform(ECharacterWeaponBones.weapon_L_IK_marker);
		markers[1] = this.GetTransform(ECharacterWeaponBones.weapon_R_IK_marker);
		gripReferences[0] = this.GetTransform(ECharacterWeaponBones.weapon_L_hand_marker);
		gripReferences[1] = this.GetTransform(ECharacterWeaponBones.weapon_R_hand_marker);
	}

	// Token: 0x06003479 RID: 13433 RVA: 0x00199A5A File Offset: 0x00197C5A
	public void GatherUnderbarrelWeaponIK(Transform launcherRoot, Transform[] elbowBends)
	{
		elbowBends[0] = launcherRoot.FindTransform("Bend_Goal_Left");
	}

	// Token: 0x0600347A RID: 13434 RVA: 0x0033F504 File Offset: 0x0033D704
	public void CacheTransforms(Transform parent, IEnumerable<string> cachedBoneNames)
	{
		TransformLinks.Class433 @class = new TransformLinks.Class433();
		@class.parent = parent;
		this.Self = base.gameObject.transform;
		string[] names = Enum.GetNames(typeof(ECharacterWeaponBones));
		this.Transforms = new Transform[names.Length];
		foreach (string text in names)
		{
			int num = (int)Enum.Parse(typeof(ECharacterWeaponBones), text);
			string name = text.Contains("Human") ? ("Base " + text) : text;
			this.Transforms[num] = @class.parent.FindTransform(name);
		}
		this._cachedTransforms = cachedBoneNames.Select(new Func<string, Transform>(@class.method_0)).Where(new Func<Transform, bool>(TransformLinks.Class432.class432_0.method_0)).Select(new Func<Transform, TransformLinks.CachedTransform>(TransformLinks.Class432.class432_0.method_1)).ToArray<TransformLinks.CachedTransform>();
	}

	// Token: 0x0600347B RID: 13435 RVA: 0x0033F610 File Offset: 0x0033D810
	public void ResetPositions()
	{
		foreach (TransformLinks.CachedTransform cachedTransform in this._cachedTransforms)
		{
			cachedTransform.Reset();
		}
	}

	// Token: 0x040028C0 RID: 10432
	public Transform[] Transforms;

	// Token: 0x040028C1 RID: 10433
	public Transform Self;

	// Token: 0x040028C2 RID: 10434
	[SerializeField]
	private TransformLinks.CachedTransform[] _cachedTransforms;

	// Token: 0x020023D5 RID: 9173
	[Serializable]
	public struct CachedTransform
	{
		// Token: 0x06011265 RID: 70245 RVA: 0x002324D6 File Offset: 0x002306D6
		public void Reset()
		{
			this.Transform.localPosition = this.Position;
			this.Transform.localRotation = this.Rotation;
			this.Transform.gameObject.SetActive(true);
		}

		// Token: 0x0400D5A5 RID: 54693
		public Vector3 Position;

		// Token: 0x0400D5A6 RID: 54694
		public Quaternion Rotation;

		// Token: 0x0400D5A7 RID: 54695
		public Transform Transform;
	}

	// Token: 0x020023D6 RID: 9174
	[CompilerGenerated]
	[Serializable]
	public class Class432
	{
		// Token: 0x06011268 RID: 70248 RVA: 0x0023251F File Offset: 0x0023071F
		public bool method_0(Transform x)
		{
			return x != null;
		}

		// Token: 0x06011269 RID: 70249 RVA: 0x006518EC File Offset: 0x0064FAEC
		public TransformLinks.CachedTransform method_1(Transform t)
		{
			return new TransformLinks.CachedTransform
			{
				Position = t.localPosition,
				Rotation = t.localRotation,
				Transform = t
			};
		}

		// Token: 0x0400D5A8 RID: 54696
		public static readonly TransformLinks.Class432 class432_0 = new TransformLinks.Class432();

		// Token: 0x0400D5A9 RID: 54697
		public static Func<Transform, bool> func_0;

		// Token: 0x0400D5AA RID: 54698
		public static Func<Transform, TransformLinks.CachedTransform> func_1;
	}

	// Token: 0x020023D7 RID: 9175
	[CompilerGenerated]
	public class Class433
	{
		// Token: 0x0601126B RID: 70251 RVA: 0x00232530 File Offset: 0x00230730
		public Transform method_0(string x)
		{
			return this.parent.FindTransform(x);
		}

		// Token: 0x0400D5AB RID: 54699
		public Transform parent;
	}
}
